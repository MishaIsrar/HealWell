using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Infrastructure;

public class HealWellDbContextFactory : IDesignTimeDbContextFactory<HealWellDbContext>
{
    public HealWellDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<HealWellDbContext>();

        optionsBuilder.UseSqlite("Data Source=Data/healwell-dev.db");

        return new HealWellDbContext(optionsBuilder.Options);
    }
}
