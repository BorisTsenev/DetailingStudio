using DetailingStudio.Web.ViewModels.Vehicles;

namespace DetailingStudio.Services.Core.Interfaces
{
    public interface IVehicleService
    {
        Task<IEnumerable<VehicleViewModel>> GetAllAsync();

        Task<VehicleViewModel?> GetByIdAsync(int id);

        Task<VehicleFormModel?> GetForEditAsync(int id);

        Task<VehicleSaveResult> CreateAsync(VehicleFormModel model);

        Task<VehicleSaveResult> EditAsync(int id, VehicleFormModel model);

        Task<VehicleDeleteResult> DeleteAsync(int id);

        Task<IEnumerable<VehicleCategoryViewModel>> GetCategoriesAsync();

        Task<VehicleQueryModel> GetPagedAsync(string? searchTerm, int currentPage);
    }
}
