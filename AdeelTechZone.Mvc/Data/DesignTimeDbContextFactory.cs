using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace AdeelTechZone.Mvc.Data;

public sealed class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
{
    public ApplicationDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlServer("Server=localhost;Database=AdeelTechZoneDesignTime;User Id=sa;Password=Temporary_Only!123;TrustServerCertificate=True")
            .Options;
        return new ApplicationDbContext(options);
    }
}