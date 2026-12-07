using DetailingStudio.Web.ViewModels.Customers;

namespace DetailingStudio.Services.Core.Interfaces
{
    public interface ICustomerService
    {
        Task<IEnumerable<CustomerViewModel>> GetAllAsync();
        
        Task<CustomerViewModel?> GetByIdAsync(int id);

        Task<CustomerFormModel?> GetForEditAsync(int id);

        Task CreateAsync(CustomerFormModel model);

        Task<bool> EditAsync(int id, CustomerFormModel model);

        Task<CustomerDeleteResult> DeleteAsync(int id);

        Task<CustomerQueryModel> GetPagedAsync(string? searchTerm, int currentPage);
    }
}
