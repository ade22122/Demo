using Microsoft.EntityFrameworkCore;
using Demo3.Models;

namespace Demo3.Data
{
    public class ApplicationContext : DbContext
    {
        public DbSet<User> Users { get; set; } = null!;
        public DbSet<Tovars> Tovar { get; set; } = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseNpgsql(
                "Host=localhost;Port=5433;Database=DEMO;Username=postgres;Password=9999");
        }
    }
}
