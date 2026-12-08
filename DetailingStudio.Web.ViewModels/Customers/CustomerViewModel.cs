using System;
using System.Collections.Generic;
using System.Text;

namespace DetailingStudio.Web.ViewModels.Customers
{
    public class CustomerViewModel
    {
        public int Id { get; set; }
        

        public string FirstName { get; set; } = null!;

        public string LastName { get; set; } = null!;

        public string PhoneNumber { get; set; } = null!;

        public string? Email { get; set; }

        public DateTime CreatedOn { get; set; }
    }
}
