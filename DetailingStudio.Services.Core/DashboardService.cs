using DetailingStudio.Data.Common.Interfaces;
using DetailingStudio.Data.Models;
using DetailingStudio.Models.ViewModels;
using DetailingStudio.Services.Core.Interfaces;
using Microsoft.EntityFrameworkCore;



namespace DetailingStudio.Services.Core
{
    public class DashboardService : IDashboardService
    {
        private readonly IRepository<DetailingOrder> orderRepository;
        private readonly IRepository<Expense> expenseRepository;
        private readonly IRepository<Customer> customerRepository;

        public DashboardService(
            IRepository<DetailingOrder> orderRepository,
            IRepository<Expense> expenseRepository,
            IRepository<Customer> customerRepository)
        {
            this.orderRepository = orderRepository;
            this.expenseRepository = expenseRepository;
            this.customerRepository = customerRepository;
        }



        public async Task<DashboardViewModel> GetDashboardAsync()
        {
            DateTime now = DateTime.Now;

            DateTime startOfMonth =
                new DateTime(now.Year, now.Month, 1);

            DateTime startOfNextMonth =
                startOfMonth.AddMonths(1);

            var completedOrders = await orderRepository
                .GetAllAsNoTracking()
                .Where(o =>
                    o.Status == "Completed" &&
                    o.AppointmentDate >= startOfMonth &&
                    o.AppointmentDate < startOfNextMonth)
                .Include(o => o.DetailingOrderServices)
                    .ThenInclude(os => os.Service)
                .ToListAsync();

            var expensesThisMonth = await expenseRepository
                .GetAllAsNoTracking()
                .Where(e =>
                    e.ExpenseDate >= startOfMonth &&
                    e.ExpenseDate < startOfNextMonth)
                .ToListAsync();

            DashboardViewModel viewModel = new DashboardViewModel();

            viewModel.OrdersThisMonth =
                completedOrders.Count;

            viewModel.ServicesThisMonth =
                completedOrders.Sum(o => o.DetailingOrderServices.Count);

            viewModel.RevenueThisMonth =
                completedOrders.Sum(o =>
                    o.DetailingOrderServices.Sum(os => os.Price));

            viewModel.ExpensesThisMonth =
                expensesThisMonth.Sum(e => e.Amount);

            viewModel.ProfitThisMonth =
                viewModel.RevenueThisMonth -
                viewModel.ExpensesThisMonth;

            viewModel.TotalCustomers =
                await customerRepository.GetAllAsNoTracking()
                    .CountAsync();

            var serviceStatistics = completedOrders
                .SelectMany(o => o.DetailingOrderServices)
                .GroupBy(os => os.Service.Name)
                .Select(g => new
                {
                    Name = g.Key,
                    Count = g.Count()
                })
                .OrderByDescending(x => x.Count)
                .ToList();

            viewModel.ServiceNames =
                serviceStatistics.Select(s => s.Name).ToList();

            viewModel.ServiceCounts =
                serviceStatistics.Select(s => s.Count).ToList();

            viewModel.RecentOrders = await orderRepository
                .GetAllAsNoTracking()
                .Include(o => o.Vehicle)
                    .ThenInclude(v => v.Customer)
                .Include(o => o.DetailingOrderServices)
                .OrderByDescending(o => o.CreatedOn)
                .Take(5)
                .ToListAsync();



            int daysInMonth =
                DateTime.DaysInMonth(now.Year, now.Month);

            for (int day = 1; day <= daysInMonth; day++)
            {
                DateTime currentDay =
                    new DateTime(now.Year, now.Month, day);

                decimal revenue = completedOrders
                    .Where(o => o.AppointmentDate.Date == currentDay.Date)
                    .Sum(o => o.DetailingOrderServices
                        .Sum(os => os.Price));

                decimal expenses = expensesThisMonth
                    .Where(e => e.ExpenseDate.Date == currentDay.Date)
                    .Sum(e => e.Amount);

                viewModel.Days.Add(day.ToString());
                viewModel.DailyRevenue.Add(revenue);
                viewModel.DailyExpenses.Add(expenses);
            }


            return viewModel;

        }
    }
}
