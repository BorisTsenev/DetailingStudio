using System.ComponentModel.DataAnnotations;

namespace DetailingStudio.Models.ViewModels
{
    public class ServicePriceInputModel
    {

        [Range(1, int.MaxValue)]
        public int VehicleCategoryId { get; set; }

        public string? VehicleCategoryName { get; set; }

        [Range(typeof(decimal), "0.01", "10000.00")]
        public decimal Price { get; set; }


    }
}
