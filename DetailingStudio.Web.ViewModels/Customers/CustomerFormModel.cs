using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;
using DetailingStudio.Common;

namespace DetailingStudio.Web.ViewModels.Customers
{
    public class CustomerFormModel
    {
        public int Id { get; set; }

        [Required]
        [StringLength(
            ValidationConstants.CustomerFirstNameMaxLength,
            MinimumLength = ValidationConstants.CustomerFirstNameMinLength)]
        public string FirstName { get; set; } = null!;

        [Required]
        [StringLength(
            ValidationConstants.CustomerLastNameMaxLength,
            MinimumLength = ValidationConstants.CustomerLastNameMinLength)]
        public string LastName { get; set; } = null!;

        [Required]
        [Phone]
        [StringLength(
            ValidationConstants.CustomerPhoneNumberMaxLength,
            MinimumLength = ValidationConstants.CustomerPhoneNumberMinLength)]
        public string PhoneNumber { get; set; } = null!;

        [EmailAddress]
        [MaxLength(ValidationConstants.CustomerEmailMaxLength)]
        public string? Email { get; set; }
    }
}
