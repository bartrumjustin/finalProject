using System.ComponentModel.DataAnnotations;

namespace finalProject.Models
{
    public class Bird
    {   // default key
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        [Display(Name = "Species Name")]
        public string SpeciesName { get; set; } = string.Empty; //Name of species, 100 char max, required

        [Required]
        [StringLength(30)]
        public string Color { get; set; } = string.Empty; //color 30 char max and required

        [Display(Name = "Migratory Status")]
        public bool IsMigratory { get; set; } //migrates? can be null


        [Display(Name = "Climate Zone")]
        public int ClimateZoneId { get; set; } //climate zone 


        // Nav prop
        public ClimateZone? ClimateZone { get; set; }
    }
}
