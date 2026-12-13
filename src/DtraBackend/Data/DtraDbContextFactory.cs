using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace DtraBackend.Data;

/// <summary>
/// Used by <c>dotnet ef</c> so migrations can be generated without starting the web host
/// or needing the application credentials.
/// </summary>
public sealed class DtraDbContextFactory : IDesignTimeDbContextFactory<DtraDbContext>
{
    public DtraDbContext CreateDbContext(string[] args)
    {
        var connectionString =
            Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection")
            ?? "Host=localhost;Port=5432;Database=dtra;Username=dtra;Password=dtra";

        var options = new DbContextOptionsBuilder<DtraDbContext>()
            .UseNpgsql(connectionString)
            .Options;

        return new DtraDbContext(options);
    }
}
