using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace TeknikServisSistemi.Persistence;

internal sealed class TeknikServisDbContextFactory
    : IDesignTimeDbContextFactory<TeknikServisDbContext>
{
    public TeknikServisDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<TeknikServisDbContext>();
        optionsBuilder.UseSqlite("Data Source=TeknikServisDb.db");
        return new TeknikServisDbContext(optionsBuilder.Options);
    }
}
