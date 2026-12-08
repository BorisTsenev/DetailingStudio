using System;
using System.Collections.Generic;
using System.Text;

namespace DetailingStudio.Web.ViewModels.Customers
{
    public class CustomerQueryModel
    {
        public string? SearchTerm { get; set; }

        public int CurrentPage { get; set; } = 1;

        public int PageSize { get; set; } = 10;

        public int TotalCustomers { get; set; }

        public int TotalPages { get; set; }

        public IEnumerable<CustomerViewModel> Customers { get; set; } = new List<CustomerViewModel>();
    }
}
