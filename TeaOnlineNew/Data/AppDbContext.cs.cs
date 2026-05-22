using Microsoft.EntityFrameworkCore;
using TeaOnlineNew.Models;

namespace TeaOnlineNew.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {

        }

        public DbSet<Product> Products { get; set; }
    }
}