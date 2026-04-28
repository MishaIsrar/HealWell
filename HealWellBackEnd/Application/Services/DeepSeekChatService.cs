using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;

namespace Application.Services
{
    public class DeepSeekChatService
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;
        private readonly string _model;

        public DeepSeekChatService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _apiKey = configuration["DeepSeek:ApiKey"] ?? string.Empty;
            if (string.IsNullOrWhiteSpace(_apiKey))
            {
                throw new InvalidOperationException("DeepSeek:ApiKey is not configured.");
            }

            _model = configuration["DeepSeek:Model"] ?? "deepseek-v4-flash";
        }

        public async Task<string> GetAIResponseAsync(string message)
        {
            var requestBody = new
            {
                model = _model,
                messages = new[]
                {
                    new { role = "user", content = message }
                },
                thinking = new { type = "disabled" },
                max_tokens = 500,
                temperature = 0.3
            };

            var request = new HttpRequestMessage(HttpMethod.Post, "https://api.deepseek.com/chat/completions");
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _apiKey);
            request.Content = new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json");

            try
            {
                var response = await _httpClient.SendAsync(request);
                var content = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"Status Code: {response.StatusCode}, Content: {content}");

                if (!response.IsSuccessStatusCode)
                {
                    return $"Error: {response.StatusCode} - {content}";
                }

                try
                {
                    using var doc = JsonDocument.Parse(content);

                    if (doc.RootElement.TryGetProperty("choices", out JsonElement choices) &&
                        choices.GetArrayLength() > 0 &&
                        choices[0].TryGetProperty("message", out JsonElement messageElem) &&
                        messageElem.TryGetProperty("content", out JsonElement contentElem))
                    {
                        return contentElem.GetString() ?? "No response content.";
                    }
                    else if (doc.RootElement.TryGetProperty("error", out JsonElement error))
                    {
                        return $"AI Error: {error.GetString()}";
                    }
                    else
                    {
                        return "Unexpected response format.";
                    }
                }
                catch (JsonException ex)
                {
                    Console.WriteLine($"JSON Parsing Error: {ex.Message}");
                    return "Failed to parse AI response.";
                }
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"Network Error: {ex.Message}");
                return $"Network error: {ex.Message}";
            }
        }

    }
}
