using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Manara.Data;

public class ManaraDbContextFactory : IDesignTimeDbContextFactory<ManaraDbContext>
{
    public ManaraDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<ManaraDbContext>()
            .UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=ManaraDb;Trusted_Connection=True;")
            .Options;
        return new ManaraDbContext(options);
    }
}
