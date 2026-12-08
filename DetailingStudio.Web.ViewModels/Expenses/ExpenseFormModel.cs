using System.ComponentModel.DataAnnotations;
using DetailingStudio.Common;

namespace DetailingStudio.Web.ViewModels.Expenses
{
    public class ExpenseFormModel
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(ValidationConstants.ExpenseDescriptionMaxLength)]
        public string Description { get; set; } = null!;

        [Required]
        [Range(typeof(decimal), "0.01", "99999999.99")]
        public decimal Amount { get; set; }

        [Required]
        public DateTime ExpenseDate { get; set; } = DateTime.Today;

        [Range(1, int.MaxValue)]
        public int ExpenseCategoryId { get; set; }

        [MaxLength(ValidationConstants.ExpenseNotesMaxLength)]
        public string? Notes { get; set; }
    }
}