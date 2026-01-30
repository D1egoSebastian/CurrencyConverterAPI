using CurrencyConverter.Api.Models;
using Microsoft.EntityFrameworkCore;
namespace CurrencyConverter.Api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<Currency> Currency { get; set; }
        public DbSet<Exchangerate> Exchangerate { get; set; }
    }
}
