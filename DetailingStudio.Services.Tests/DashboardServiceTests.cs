using DetailingStudio.Data;
using DetailingStudio.Data.Models;
using DetailingStudio.Data.Models.Enums;
using DetailingStudio.Data.Repositories;
using DetailingStudio.Models.ViewModels;
using DetailingStudio.Services.Core;
using DetailingStudio.Services.Core.Interfaces;
using DetailingStudio.Services.Tests.Helpers;
using System;
using System.Collections.Generic;
using System.Text;

namespace DetailingStudio.Services.Tests
{
    [TestFixture]
    public class DashboardServiceTests
    {
        private DetailingStudioDbContext context = null!;
        private IDashboardService service = null!;
        private DateTime startOfMonth;

        [SetUp]
        public void SetUp()
        {
            context = TestDb.CreateContext();

            service = new DashboardService(
                new Repository<DetailingOrder>(context),
                new Repository<Expense>(context),
                new Repository<Customer>(context));

            DateTime now = DateTime.Now;

            startOfMonth = new DateTime(
                now.Year, now.Month, 1);
        }

        [TearDown]
        public void TearDown()
        {
            context.Database.EnsureDeleted();
            context.Dispose();
        }

        private async Task SeedTestDataAsync()
        {
            Customer customer = new Customer
            {
                Id = 1,
                FirstName = "Ivan",
                LastName = "Ivanov",
                PhoneNumber = "0888123456"
            };

            Vehicle vehicle = new Vehicle
            {
                Id = 1,
                Make = "Toyota",
                Model = "RAV4",
                RegistrationNumber = "CB1234AB",
                CustomerId = 1,
                VehicleCategoryId = 4
            };

            Service polishing = new Service
            {
                Id = 1,
                Name = "Polishing",
                ServiceType = ServiceType.Main,
                IsActive = true
            };

            Service ceramic = new Service
            {
                Id = 2,
                Name = "Ceramic coating",
                ServiceType = ServiceType.Main,
                IsActive = true
            };

            await context.Customers.AddAsync(customer);
            await context.Vehicles.AddAsync(vehicle);

            await context.Services.AddRangeAsync(
                polishing, ceramic);

            await context.SaveChangesAsync();

            await AddOrderAsync(
                1, "Completed",
                startOfMonth, 1, 500m);

            await AddOrderAsync(
                2, "Completed",
                startOfMonth.AddDays(1), 1, 300m);

            await AddOrderAsync(
                3, "Pending",
                startOfMonth, 2, 200m);

            await AddOrderAsync(
                4, "Completed",
                startOfMonth.AddMonths(-1), 2, 900m);

            await AddOrderAsync(
                5, "Cancelled",
                startOfMonth, 2, 400m);

            await AddOrderAsync(
                6, "Completed",
                startOfMonth.AddMonths(1), 2, 600m);

            Expense firstExpense = new Expense
            {
                Description = "Consumables",
                Amount = 100m,
                ExpenseDate = startOfMonth,
                ExpenseCategoryId = 1
            };

            Expense secondExpense = new Expense
            {
                Description = "Equipment",
                Amount = 50m,
                ExpenseDate = startOfMonth.AddDays(1),
                ExpenseCategoryId = 4
            };

            Expense previousMonthExpense = new Expense
            {
                Description = "Previous month expense",
                Amount = 500m,
                ExpenseDate = startOfMonth.AddMonths(-1),
                ExpenseCategoryId = 1
            };

            await context.Expenses.AddRangeAsync(
                firstExpense,
                secondExpense,
                previousMonthExpense);

            await context.SaveChangesAsync();
        }
        private async Task AddOrderAsync(        
            int id,
            string status,
            DateTime appointmentDate,
            int serviceId,
            decimal price)
    
        {
            DetailingOrder order = new DetailingOrder
            {
                Id = id,
                VehicleId = 1,
                Status = status,
                AppointmentDate = appointmentDate,
                CreatedOn = startOfMonth.AddMinutes(id)
            };

            DetailingOrderService orderService = new DetailingOrderService
            {
                DetailingOrderId = id,
                ServiceId = serviceId,
                Price = price
            };

            await context.DetailingOrders.AddAsync(order);

            await context.DetailingOrderServices.AddAsync(orderService);

            await context.SaveChangesAsync();
        }

        // Empty db test

        [Test]
        public async Task GetDashboardAsync_WithEmptyDatabase_ShouldReturnZero()
        {
            DashboardViewModel model =
                await service.GetDashboardAsync();

            Assert.That(model.OrdersThisMonth, Is.Zero);
            Assert.That(model.ServicesThisMonth, Is.Zero);
            Assert.That(model.RevenueThisMonth, Is.Zero);
            Assert.That(model.ExpensesThisMonth, Is.Zero);
            Assert.That(model.ProfitThisMonth, Is.Zero);
            Assert.That(model.TotalCustomers, Is.Zero);
            Assert.That(model.RecentOrders, Is.Empty);
            Assert.That(model.ServiceNames, Is.Empty);
            Assert.That(model.ServiceCounts, Is.Empty);
        }

        // Calculating monthly statistics test
        [Test]
        public async Task GetDashboardAsync_ShouldCalculateMonthlyStatistics()
        {
            // Arrange
            await SeedTestDataAsync();

            // Act
            DashboardViewModel model =
                await service.GetDashboardAsync();

            // Assert
            Assert.That(model.OrdersThisMonth, Is.EqualTo(2));
            Assert.That(model.ServicesThisMonth, Is.EqualTo(2));
            Assert.That(model.RevenueThisMonth, Is.EqualTo(800m));
            Assert.That(model.ExpensesThisMonth, Is.EqualTo(150m));
            Assert.That(model.ProfitThisMonth, Is.EqualTo(650m));
            Assert.That(model.TotalCustomers, Is.EqualTo(1));
        }

        // Daily expense and revenue statistics
        [Test]
        public async Task GetDashboardAsync_ShouldCalculateDailyStatistics()
        {
            await SeedTestDataAsync();

            DashboardViewModel model =
                await service.GetDashboardAsync();

            Assert.That(model.DailyRevenue[0], Is.EqualTo(500m));
            Assert.That(model.DailyRevenue[1], Is.EqualTo(300m));
            Assert.That(model.DailyRevenue[2], Is.Zero);

            Assert.That(model.DailyExpenses[0], Is.EqualTo(100m));
            Assert.That(model.DailyExpenses[1], Is.EqualTo(50m));
            Assert.That(model.DailyExpenses[2], Is.Zero);

            Assert.That(model.DailyRevenue.Sum(), Is.EqualTo(800m));
            Assert.That(model.DailyExpenses.Sum(), Is.EqualTo(150m));
        }

        // Graph days count test
        [Test]
        public async Task GetDashboardAsync_ShouldReturnAllDaysOfMonth()
        {
            int daysInMonth = DateTime.DaysInMonth(
                startOfMonth.Year,
                startOfMonth.Month);

            DashboardViewModel model =
                await service.GetDashboardAsync();

            Assert.That(model.Days.Count,
                Is.EqualTo(daysInMonth));

            Assert.That(model.DailyRevenue.Count,
                Is.EqualTo(daysInMonth));

            Assert.That(model.DailyExpenses.Count,
                Is.EqualTo(daysInMonth));

            Assert.That(model.Days.First(), Is.EqualTo("1"));

            Assert.That(model.Days.Last(),
                Is.EqualTo(daysInMonth.ToString()));
        }

        // Services statistics test
        [Test]
        public async Task GetDashboardAsync_ShouldCalculateServiceStatistics()
        {
            await SeedTestDataAsync();

            DashboardViewModel model =
                await service.GetDashboardAsync();

            Assert.That(model.ServiceNames.Count, Is.EqualTo(1));

            Assert.That(model.ServiceNames.First(),
                Is.EqualTo("Polishing"));

            Assert.That(model.ServiceCounts.First(),
                Is.EqualTo(2));
        }

        // 5 recent orders test
        [Test]
        public async Task GetDashboardAsync_ShouldReturnFiveRecentOrders()
        {
            await SeedTestDataAsync();

            DashboardViewModel model =
                await service.GetDashboardAsync();

            Assert.That(model.RecentOrders.Count, Is.EqualTo(5));

            int[] expectedIds = { 6, 5, 4, 3, 2 };

            Assert.That(
                model.RecentOrders.Select(o => o.Id),
                Is.EqualTo(expectedIds));
        }


    }
}
