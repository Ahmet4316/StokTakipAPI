using Microsoft.EntityFrameworkCore;
using StokTakipAPI.Models;
namespace StokTakipAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<Product> Products
        {
            get; set;
        }
    }
}
