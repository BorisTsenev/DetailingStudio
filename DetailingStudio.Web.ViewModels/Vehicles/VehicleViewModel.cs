using System;
using System.Collections.Generic;
using System.Text;

namespace DetailingStudio.Web.ViewModels.Vehicles
{
    public class VehicleViewModel
    {
        public int Id { get; set; }

        public string Make { get; set; } = null!;

        public string Model { get; set; } = null!;

        public string RegistrationNumber { get; set; } = null!;

        public string? VinNumber { get; set; }

        public int? Year { get; set; }

        public string? Color { get; set; }

        public string CustomerName { get; set; } = null!;

        public string CustomerPhoneNumber { get; set; } = null!;

        public string VehicleCategoryName { get; set; } = null!;
    }

}

