using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Kias_Kar_Kompany.Models
{
    public class Vehicle
    {
        [Key]
        public int VehicleId { get; set; }
        [Display(Name = "Vehicle Name")]
        public required string VehicleName { get; set; }
        [Display(Name = "Vehicle Model")]
        public required string VehicleModel { get; set; }
        [Display(Name = "Vehicle Price")]
        [DisplayFormat(DataFormatString = " R {0:N2}", ApplyFormatInEditMode = false)]
        public required int VehiclePrice { get; set; }
        [Display(Name = "Vehicle Type")]
        public required string VehicleType { get; set; } = "Sedan";
        [Url]
        [Display(Name = "Vehicle Image URL")]
        public string? VehicleImageUrl { get; set; }

        // Foreign key properties
        [Required]
        [Display(Name = "Manufacturer")]
        public int ManufacturerId { get; set; }
        // Show dealership name instead of id in the dropdown list
        [Required]
        [Display(Name = "Dealership")]
        public int DealershipId { get; set; }
        
        // Foreign key for Manufacturer
        [ForeignKey("ManufacturerId")] 
        public Manufacturer? Manufacturer { get; set; }

        // Foreign key for Dealership
        [ForeignKey("DealershipId")]
        public Dealership? Dealership { get; set; }
    }
}
