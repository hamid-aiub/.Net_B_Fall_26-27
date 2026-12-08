using Microsoft.EntityFrameworkCore;
using Tier_B.DAL.Model;

namespace Tier_B.DAL.EF
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<User> Users { get; set; }
    }
}
