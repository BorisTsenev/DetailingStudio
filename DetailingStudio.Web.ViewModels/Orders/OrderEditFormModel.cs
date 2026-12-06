using System.ComponentModel.DataAnnotations;
using DetailingStudio.Common;

namespace DetailingStudio.Web.ViewModels.Orders
{
    public class OrderEditFormModel
    {
        public int Id { get; set; }

        [Required]
        public DateTime AppointmentDate { get; set; }

        [Required]
        [StringLength(
            ValidationConstants.DetailingOrderStatusMaxLength)]
        public string Status { get; set; } = null!;

        [MaxLength(
            ValidationConstants.DetailingOrderNotesMaxLength)]
        public string? Notes { get; set; }
    }
}
