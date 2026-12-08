using System;
using System.Collections.Generic;
using System.Text;

namespace DetailingStudio.Web.ViewModels.Vehicles
{
    public class VehicleQueryModel
    {
        public string? SearchTerm { get; set; }

        public int CurrentPage { get; set; } = 1;

        public int PageSize { get; set; } = 10;

        public int TotalVehicles { get; set; }

        public int TotalPages { get; set; }

        public IEnumerable<VehicleViewModel> Vehicles { get; set; } = new List<VehicleViewModel>();
    }
}
