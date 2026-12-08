using DetailingStudio.Data.Models.Enums;
using DetailingStudio.Models.ViewModels;

namespace DetailingStudio.Web.ViewModels.Services
{
    public class ServiceViewModel
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        public string? Description { get; set; }

        public bool IsActive { get; set; }

        public ServiceType ServiceType { get; set; }

        public List<ServicePriceInputModel> ServicePrices { get; set; }
            = new List<ServicePriceInputModel>();
    }
}