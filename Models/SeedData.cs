using finalProject.Data;

using Microsoft.EntityFrameworkCore;
namespace finalProject.Models
{
    public class SeedData
    {
        public static void Initialize(IServiceProvider serviceProvider)
        {
            using (var context = new finalProjectContext(
                serviceProvider.GetRequiredService<DbContextOptions<finalProjectContext>>()))
            {
                // Are there any already exsisting?
                if (context.ClimateZones.Any())
                {
                    return;   // no further action needed, already seeded
                }

                //Add Climate Zones 
                var tropical = new ClimateZone { Name = "Tropical" };
                var arctic = new ClimateZone { Name = "Arctic" };

                context.ClimateZones.AddRange(tropical, arctic);
                context.SaveChanges(); // save so the foreign key can be generated

                // add birds
                context.Birds.AddRange(
                    new Bird
                    {
                        SpeciesName = "Parrot",
                        Color = "Green",
                        IsMigratory = false,
                        ClimateZoneId = tropical.Id // Links to Tropical
                    },
                    new Bird
                    {
                        SpeciesName = "Snowy Owl",
                        Color = "White",
                        IsMigratory = true,
                        ClimateZoneId = arctic.Id // Links to Arctic
                    }
                );
                context.SaveChanges();
            }
        }
    }
}
