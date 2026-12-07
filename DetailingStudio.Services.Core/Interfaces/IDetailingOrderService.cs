using DetailingStudio.Data.Models;
using DetailingStudio.Models.ViewModels;
using DetailingStudio.Web.ViewModels.Orders;
using System;
using System.Collections.Generic;
using System.Text;

namespace DetailingStudio.Services.Core.Interfaces
{
    public interface IDetailingOrderService
    {
        Task<List<DetailingOrder>> GetAllAsync();

        Task<DetailingOrder?> GetByIdAsync(int id);

        Task<OrderEditFormModel?> GetForEditAsync(int id);


        Task<OrderSaveResult> CreateAsync(DetailingOrderCreateViewModel form);


        Task<OrderSaveResult> EditAsync(int id, OrderEditFormModel form);

        Task<(
            List<Vehicle> Vehicles,
            List<VehicleCategory> Categories,
            List<Service> ServicesList,
            List<Customer> Customers
        )> GetCreateDataAsync();

        Task<OrderQueryModel> GetPagedAsync(string? searchTerm, string? status, int currentPage);)
    }
}
