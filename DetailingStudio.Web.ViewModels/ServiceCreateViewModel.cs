using DetailingStudio.Common;
using DetailingStudio.Data.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace DetailingStudio.Models.ViewModels
{
    public class ServiceCreateViewModel
    {
        [Required]
        [StringLength(
            ValidationConstants.ServiceNameMaxLength,
            MinimumLength = ValidationConstants.ServiceNameMinLength)]
        public string Name { get; set; } = null!;

        [MaxLength(ValidationConstants.ServiceDescriptionMaxLength)]

        public string? Description { get; set; }


        [EnumDataType(typeof(ServiceType))]

        public ServiceType ServiceType { get; set; }

        public bool IsActive { get; set; } = true;

        public List<ServicePriceInputModel> ServicePrices { get; set; }
            = new List<ServicePriceInputModel>();
    }
}
