using Microsoft.EntityFrameworkCore;

namespace Ticketer.Models
{
    public class TicketerContext : DbContext
    {
        public TicketerContext(DbContextOptions<TicketerContext> options)
            : base(options)
        {
        }

        public DbSet<Concert> Events { get; set; }
    }
}