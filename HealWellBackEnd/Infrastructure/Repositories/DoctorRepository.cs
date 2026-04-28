// DoctorRepository.cs

using Application.Interfaces;
using Domain.Models;
using Microsoft.EntityFrameworkCore;
using System;

namespace Infrastructure.Repositories
{
    public class DoctorRepository : IDoctorRepository
    {
        private readonly HealWellDbContext _context;

        public DoctorRepository(HealWellDbContext context)
        {
            _context = context;
        }

        public async Task<List<Doctor>> GetAllAsync()
        {
            var doctors = await _context.Doctors.Include(d => d.Department).ToListAsync();
            foreach (var doctor in doctors)
            {
                EnsureDoctorCollections(doctor);
            }

            return doctors;
        }
        public IEnumerable<Doctor> GetAll()
        {
            var doctors = _context.Doctors.Include(d => d.Department).ToList();
            foreach (var doctor in doctors)
            {
                EnsureDoctorCollections(doctor);
            }

            return doctors;
        }
        public async Task<List<string>>getEducation(int docId)
        {
            return await _context.Doctors.Where(d => d.Id == docId).Select(d => d.Education).FirstOrDefaultAsync() ?? new List<string>();
        }
        public async Task<List<DateTime>> getAvailableDates(int docId)
        {
            return await _context.Doctors.Where(d => d.Id == docId).Select(d => d.AvailableDateTimes).FirstOrDefaultAsync() ?? new List<DateTime>();
        }
        public async Task<List<string>> getAvailableDays(int docId)
        {
            return await _context.Doctors.Where(d => d.Id == docId).Select(d => d.AvailableDays).FirstOrDefaultAsync() ?? new List<string>();
        }
        public async Task<Doctor?> GetByIdAsync(int id)
        {
            var doctor = await _context.Doctors.FindAsync(id);
            if (doctor == null) return null;

            EnsureDoctorCollections(doctor);
            return doctor;
        }

        public async Task<Doctor> AddAsync(Doctor doctor)
        {
            _context.Doctors.Add(doctor);
            await _context.SaveChangesAsync();
            return doctor;
        }

        public async Task<bool> UpdateAsync(Doctor doctor)
        {
            var existing = await _context.Doctors.FindAsync(doctor.Id);
            if (existing == null) return false;

            _context.Entry(existing).CurrentValues.SetValues(doctor);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var doctor = await _context.Doctors.FindAsync(id);
            if (doctor == null) return false;

            _context.Doctors.Remove(doctor);
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task AddPrescription(Prescription prescription)
        {
            await _context.Prescriptions.AddAsync(prescription);
            await _context.SaveChangesAsync();
        }
        public async Task AddHealthRecord(HealthRecord healthrecord)
        {
            await _context.HealthRecords.AddAsync(healthrecord);
            await _context.SaveChangesAsync();
        }
       
        public async Task<int> GetDoctorId(string email)
        {
            var doctor = await _context.Doctors.Where(s=>s.Email == email).FirstOrDefaultAsync();
            return doctor?.Id ?? 0;
        }
        public async Task<bool> CheckLoginAsync(string name, string email)
        {
            return await _context.Doctors.AnyAsync(p => p.Name == name && p.Email == email);
        }
        public async Task<int> GetTotalNoOfDoctors()
        {
            return _context.Doctors.Count();
        }
        public async Task<List<Service>> GetAllServices()
        {
            return await _context.Services.ToListAsync();
        }
        public async Task<Service> GetService(int id)
        {
            return await _context.Services.Where(s => s.Id == id).FirstOrDefaultAsync()
                ?? throw new InvalidOperationException($"Service with id {id} was not found.");
        }

        private static void EnsureDoctorCollections(Doctor doctor)
        {
            doctor.Education ??= new List<string>();
            doctor.AvailableDateTimes ??= new List<DateTime>();
            doctor.AvailableDays ??= new List<string>();
        }

    }
}
