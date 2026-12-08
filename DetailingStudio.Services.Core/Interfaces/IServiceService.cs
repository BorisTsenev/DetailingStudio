using DetailingStudio.Models.ViewModels;
using DetailingStudio.Web.ViewModels.Services;


namespace DetailingStudio.Services.Core.Interfaces
{
    public interface IServiceService
    {
        Task<IEnumerable<ServiceViewModel>> GetAllAsync(
            int? categoryId = null);

        Task<ServiceViewModel?> GetByIdAsync(int id);

        Task<ServiceCreateViewModel> GetCreateModelAsync();

        Task<ServiceCreateViewModel?> GetForEditAsync(int id);

        Task<ServiceSaveResult> CreateAsync(
            ServiceCreateViewModel form);

        Task<ServiceSaveResult> EditAsync(
            int id, ServiceCreateViewModel form);

        Task<ServiceDeleteResult> DeleteAsync(int id);

        Task<bool> PrepareFormAsync(ServiceCreateViewModel form);
    }
}