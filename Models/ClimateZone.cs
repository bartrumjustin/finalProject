using System.ComponentModel.DataAnnotations;

namespace finalProject.Models
{
    public class ClimateZone
    {
        //default key
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        [Display(Name = "Climate Zone")]
        public string Name { get; set; } = string.Empty; //climate zone, 50 char max and required

        // Nav prop
        public ICollection<Bird> Birds { get; set; } = new List<Bird>();
    }
}
