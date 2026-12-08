using DetailingStudio.Web.ViewModels.Expenses;

namespace DetailingStudio.Services.Core.Interfaces
{
    public interface IExpenseService
    {
        Task<IEnumerable<ExpenseViewModel>> GetAllAsync();

        Task<ExpenseViewModel?> GetByIdAsync(int id);

        Task<ExpenseFormModel?> GetForEditAsync(int id);

        Task<ExpenseSaveResult> CreateAsync(ExpenseFormModel form);

        Task<ExpenseSaveResult> EditAsync(int id, ExpenseFormModel form);

        Task<bool> DeleteAsync(int id);

        Task<IEnumerable<ExpenseCategoryViewModel>> GetCategoriesAsync();
    }
}
