

namespace DetailingStudio.Web.ViewModels.Expenses
{
    public class ExpenseViewModel
    {
        public int Id { get; set; }

        public string Description { get; set; } = null!;

        public decimal Amount { get; set; }

        public DateTime ExpenseDate { get; set; }

        public string ExpenseCategoryName { get; set; } = null!;

        public string? Notes { get; set; }

        public DateTime CreatedOn { get; set; }
    }
}