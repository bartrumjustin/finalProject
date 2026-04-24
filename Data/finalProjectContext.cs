using Microsoft.EntityFrameworkCore;

namespace finalProject.Data
{
    public class finalProjectContext : DbContext
    {
        public finalProjectContext(DbContextOptions<finalProjectContext> options)
            : base(options)
        {
        }

        public DbSet<finalProject.Models.ClimateZone> ClimateZones { get; set; } = default!;
        public DbSet<finalProject.Models.Bird> Birds { get; set; } = default!;
    }
}
