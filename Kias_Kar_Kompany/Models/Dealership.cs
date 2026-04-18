using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace Kias_Kar_Kompany.Models
{
    public class Dealership
    {
        [Key]
        public int DealershipId { get; set; }

        [Required]
        [Display(Name = "Dealership Name")]
        public required string DealershipName { get; set; }

        [Display(Name = "Dealership Location")]
        public required string DealershipLocation { get; set; }

        [RegularExpression(@"^\d{10}$", ErrorMessage = "Phone number must be exactly 10 digits.")]
        [DisplayFormat(DataFormatString = "{0:(###) ###-####}", ApplyFormatInEditMode = false)]
        [Display(Name = "Dealership Contact Number")]
        public required string DealershipContactNumber { get; set; }

        public List<Vehicle>? Vehicles { get; set; }
    }
}
