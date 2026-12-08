using DetailingStudio.Data.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace DetailingStudio.Web.ViewModels.Orders
{
    public class OrderQueryModel
    {
        public string? SearchTerm { get; set; }

        public string? Status { get; set; }

        public int CurrentPage { get; set; } = 1;

        public int PageSize { get; set; } = 10;

        public int TotalOrders { get; set; }

        public int TotalPages { get; set; }

        public IEnumerable<DetailingOrder> Orders { get; set; } = new List<DetailingOrder>();
    }
}
