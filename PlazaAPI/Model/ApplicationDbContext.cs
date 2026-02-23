using Microsoft.EntityFrameworkCore;

namespace PlazaAPI.Model
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base( options)
        {

        }

        public DbSet<Shop> Shops { get; set; }
    }
}
