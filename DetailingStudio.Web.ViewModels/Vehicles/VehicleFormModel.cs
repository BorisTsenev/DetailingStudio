using DetailingStudio.Common;
using DetailingStudio.Data.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace DetailingStudio.Web.ViewModels.Vehicles
{
    public class VehicleFormModel
    {
        
        public int Id { get; set; }

        [Required]
        [StringLength(ValidationConstants.VehicleMakeMaxLength)]
        public string Make { get; set; } = null!;

        [Required]
        [StringLength(ValidationConstants.VehicleModelMaxLength)]
        public string Model { get; set; } = null!;

        [Required]
        [StringLength(ValidationConstants.VehicleRegistrationNumberMaxLength, MinimumLength = ValidationConstants.VehicleRegistrationNumberMinLength)]
        public string RegistrationNumber { get; set; } = null!;

        // As of now the vin numbers are 17 chars long by standard, but some classical/vintige cars have 9, 11, 13 and so on long vin numbers
        [StringLength(ValidationConstants.VehicleVinNumberMaxLength, MinimumLength = ValidationConstants.VehicleVinNumberMinLength)]
        public string? VinNumber { get; set; }

        public int? Year { get; set; }

        [StringLength(ValidationConstants.VehicleColorMaxLength, MinimumLength = ValidationConstants.VehicleColorMinLength)]
        public string? Color { get; set; }

        
        public int? CustomerId { get; set; }

        

        [Required]
        public int VehicleCategoryId { get; set; }

       
        public string? OwnerInput { get; set; }
    }
}
