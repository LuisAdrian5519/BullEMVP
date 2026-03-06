using Microsoft.EntityFrameworkCore;

namespace BulleMVP.Models
{
    public class BulleContext : DbContext
    {
        public BulleContext(DbContextOptions<BulleContext> options) : base(options) { }

        public DbSet<Reporte> Report { get; set; }
    }
}