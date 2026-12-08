using DetailingStudio.Data;
using DetailingStudio.Data.Models;
using DetailingStudio.Data.Models.Enums;
using DetailingStudio.Data.Repositories;
using DetailingStudio.Models.ViewModels;
using DetailingStudio.Services.Core;
using DetailingStudio.Services.Core.Interfaces;
using DetailingStudio.Services.Tests.Helpers;
using DetailingStudio.Web.ViewModels.Orders;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace DetailingStudio.Services.Tests
{
    [TestFixture]
    public class OrderServiceTests
    {
        private DetailingStudioDbContext context = null!;
        private IDetailingOrderService service = null!;

        [SetUp]
        public async Task SetUp()
        {
            context = TestDb.CreateContext();

            service = new OrderService(
                new Repository<DetailingOrder>(context),
                new Repository<Vehicle>(context),
                new Repository<Customer>(context),
                new Repository<VehicleCategory>(context),
                new Repository<Service>(context),
                new Repository<ServicePrice>(context));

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
                IsActive = true,
                ServiceType = ServiceType.Main
            };

            Service ceramic = new Service
            {
                Id = 2,
                Name = "Ceramic coating",
                IsActive = true,
                ServiceType = ServiceType.Additional
            };

            Service inactiveService = new Service
            {
                Id = 3,
                Name = "Inactive service",
                IsActive = false
            };

            Service serviceWithoutPrice = new Service
            {
                Id = 4,
                Name = "Interior cleaning",
                IsActive = true
            };

            await context.Customers.AddAsync(customer);
            await context.Vehicles.AddAsync(vehicle);

            await context.Services.AddRangeAsync(
                polishing,
                ceramic,
                inactiveService,
                serviceWithoutPrice);

            await context.ServicePrices.AddRangeAsync(
                new ServicePrice
                {
                    ServiceId = 1,
                    VehicleCategoryId = 4,
                    Price = 400m
                },
                new ServicePrice
                {
                    ServiceId = 2,
                    VehicleCategoryId = 4,
                    Price = 250m
                },
                new ServicePrice
                {
                    ServiceId = 3,
                    VehicleCategoryId = 4,
                    Price = 100m
                },
                new ServicePrice
                {
                    ServiceId = 4,
                    VehicleCategoryId = 1,
                    Price = 150m
                });

            DetailingOrder order = new DetailingOrder
            {
                Id = 1,
                VehicleId = 1,
                AppointmentDate = DateTime.Today,
                CreatedOn = DateTime.Today,
                Status = "Pending",
                Notes = "Test order"
            };

            order.DetailingOrderServices.Add(
                new DetailingOrderService
                {
                    ServiceId = 1,
                    Price = 350m
                });

            await context.DetailingOrders.AddAsync(order);

            await context.SaveChangesAsync();
        }

        [TearDown]
        public void TearDown()
        {
            context.Database.EnsureDeleted();
            context.Dispose();
        }

        private DetailingOrderCreateViewModel GetValidCreateModel()
        {
            return new DetailingOrderCreateViewModel
            {
                VehicleMode = "existing",
                ExistingVehicleId = 1,
                AppointmentDate = DateTime.Today.AddDays(1),
                Notes = "New order",
                SelectedServiceIds = new List<int> { 1, 2 }
            };
        }

        private DetailingOrderCreateViewModel GetNewVehicleModel()
        {
            DetailingOrderCreateViewModel model =
                GetValidCreateModel();

            model.VehicleMode = "new";
            model.ExistingVehicleId = null;

            model.CustomerMode = "existing";
            model.ExistingCustomerId = 1;

            model.Make = "Audi";
            model.Model = "Q7";
            model.RegistrationNumber = "CB9999AB";
            model.VehicleCategoryId = 4;
            model.Year = 2020;

            return model;
        }

        private OrderEditFormModel GetValidEditModel()
        {
            return new OrderEditFormModel
            {
                Id = 1,
                AppointmentDate = DateTime.Today.AddDays(2),
                Status = "Completed",
                Notes = "Completed order"
            };
        }

        // Get all orders test
        [Test]
        public async Task GetAllAsync_ShouldReturnOrders()
        {
            List<DetailingOrder> orders =
                await service.GetAllAsync();

            Assert.That(orders.Count, Is.EqualTo(1));
            Assert.That(orders.First().Id, Is.EqualTo(1));

            Assert.That(
                orders.First().Vehicle.Make,
                Is.EqualTo("Toyota"));
        }

        // Get existing order by id
        [Test]
        public async Task GetByIdAsync_ShouldReturnCorrectOrder()
        {
            DetailingOrder? order =
                await service.GetByIdAsync(1);

            Assert.That(order, Is.Not.Null);
            Assert.That(order!.Status, Is.EqualTo("Pending"));
            Assert.That(order.Vehicle.Make, Is.EqualTo("Toyota"));

            Assert.That(
                order.Vehicle.Customer.FirstName,
                Is.EqualTo("Ivan"));

            Assert.That(
                order.DetailingOrderServices.Sum(s => s.Price),
                Is.EqualTo(350m));
        }

        // Get non existing order by id

        [Test]
        public async Task GetByIdAsync_WithInvalidId_ShouldReturnNull()
        {
            DetailingOrder? order =
                await service.GetByIdAsync(999);

            Assert.That(order, Is.Null);
        }

        // Get edit form
        [Test]
        public async Task GetForEditAsync_ShouldReturnCorrectModel()
        {
            OrderEditFormModel? model =
                await service.GetForEditAsync(1);

            Assert.That(model, Is.Not.Null);
            Assert.That(model!.Id, Is.EqualTo(1));
            Assert.That(model.Status, Is.EqualTo("Pending"));
            Assert.That(model.Notes, Is.EqualTo("Test order"));
            Assert.That(model.AppointmentDate, Is.EqualTo(DateTime.Today));
        }

        // Non existing order edit form
        [Test]
        public async Task GetForEditAsync_WithInvalidId_ShouldReturnNull()
        {
            OrderEditFormModel? model =
                await service.GetForEditAsync(999);

            Assert.That(model, Is.Null);
        }

        // Get data for create order
        [Test]
        public async Task GetCreateDataAsync_ShouldReturnRequiredData()
        {
            (
                List<Vehicle> Vehicles,
                List<VehicleCategory> Categories,
                List<Service> ServicesList,
                List<Customer> Customers
            ) data = await service.GetCreateDataAsync();

            Assert.That(data.Vehicles.Count, Is.EqualTo(1));
            Assert.That(data.Categories.Count, Is.EqualTo(5));
            Assert.That(data.Customers.Count, Is.EqualTo(1));

            Assert.That(data.ServicesList.Count, Is.EqualTo(3));

            Assert.That(
                data.ServicesList.All(s => s.IsActive),
                Is.True);
        }

        // Successful create order and calculate the total price
        [Test]
        public async Task CreateAsync_ShouldCreateOrderWithCorrectPrices()
        {
            // Arrange
            DetailingOrderCreateViewModel model =
                GetValidCreateModel();

            // Act
            OrderSaveResult result =
                await service.CreateAsync(model);

            // Assert
            Assert.That(result.Succeeded, Is.True);

            DetailingOrder order = await context.DetailingOrders
                .AsNoTracking()
                .Include(o => o.DetailingOrderServices)
                .SingleAsync(o => o.Id != 1);

            Assert.That(order.VehicleId, Is.EqualTo(1));
            Assert.That(order.Status, Is.EqualTo("Pending"));
            Assert.That(order.Notes, Is.EqualTo(model.Notes));

            Assert.That(
                order.AppointmentDate,
                Is.EqualTo(model.AppointmentDate));

            Assert.That(
                order.DetailingOrderServices.Count,
                Is.EqualTo(2));

            Assert.That(
                order.DetailingOrderServices.Sum(s => s.Price),
                Is.EqualTo(650m));
        }

        // Create with duplicate services 
        [Test]
        public async Task CreateAsync_WithDuplicateServices_ShouldNotDuplicatePrices()
        {
            DetailingOrderCreateViewModel model =
                GetValidCreateModel();

            model.SelectedServiceIds =
                new List<int> { 1, 1, 2, 2 };

            OrderSaveResult result =
                await service.CreateAsync(model);

            Assert.That(result.Succeeded, Is.True);

            DetailingOrder order = await context.DetailingOrders
                .AsNoTracking()
                .Include(o => o.DetailingOrderServices)
                .SingleAsync(o => o.Id != 1);

            Assert.That(
                order.DetailingOrderServices.Count,
                Is.EqualTo(2));

            Assert.That(
                order.DetailingOrderServices.Sum(s => s.Price),
                Is.EqualTo(650m));
        }

        // Order with no service
        [Test]
        public async Task CreateAsync_WithoutServices_ShouldFail()
        {
            DetailingOrderCreateViewModel model =
                GetValidCreateModel();

            model.SelectedServiceIds.Clear();

            OrderSaveResult result =
                await service.CreateAsync(model);

            Assert.That(result.Succeeded, Is.False);
            Assert.That(result.Field, Is.EqualTo("SelectedServiceIds"));

            Assert.That(
                await context.DetailingOrders.CountAsync(),
                Is.EqualTo(1));
        }

        // Invalid date order create
        [Test]
        public async Task CreateAsync_WithoutAppointmentDate_ShouldFail()
        {
            DetailingOrderCreateViewModel model =
                GetValidCreateModel();

            model.AppointmentDate = default;

            OrderSaveResult result =
                await service.CreateAsync(model);

            Assert.That(result.Succeeded, Is.False);
            Assert.That(result.Field, Is.EqualTo("AppointmentDate"));
        }

        // Invalid notes length
        [Test]
        public async Task CreateAsync_WithLongNotes_ShouldFail()
        {
            DetailingOrderCreateViewModel model =
                GetValidCreateModel();

            model.Notes = new string('A', 1001);

            OrderSaveResult result =
                await service.CreateAsync(model);

            Assert.That(result.Succeeded, Is.False);
            Assert.That(result.Field, Is.EqualTo("Notes"));
        }

        // Invalid existing vehicle
        [TestCase(null)]
        [TestCase(999)]
        public async Task CreateAsync_WithInvalidVehicle_ShouldFail(
    int? vehicleId)
        {
            DetailingOrderCreateViewModel model =
                GetValidCreateModel();

            model.ExistingVehicleId = vehicleId;

            OrderSaveResult result =
                await service.CreateAsync(model);

            Assert.That(result.Succeeded, Is.False);
            Assert.That(result.Field, Is.EqualTo("ExistingVehicleId"));

            Assert.That(
                await context.DetailingOrders.CountAsync(),
                Is.EqualTo(1));
        }


        // Create with unavailable services
        [TestCase(3)]
        [TestCase(4)]
        [TestCase(999)]
        public async Task CreateAsync_WithUnavailableService_ShouldFail(
    int serviceId)
        {
            DetailingOrderCreateViewModel model =
                GetValidCreateModel();

            model.SelectedServiceIds =
                new List<int> { serviceId };

            OrderSaveResult result =
                await service.CreateAsync(model);

            Assert.That(result.Succeeded, Is.False);
            Assert.That(result.Field, Is.EqualTo("SelectedServiceIds"));

            Assert.That(
                await context.DetailingOrders.CountAsync(),
                Is.EqualTo(1));
        }

        // Order with new vehicle with existing customer
        [Test]
        public async Task CreateAsync_WithNewVehicle_ShouldCreateVehicle()
        {
            DetailingOrderCreateViewModel model =
                GetNewVehicleModel();

            OrderSaveResult result =
                await service.CreateAsync(model);

            Assert.That(result.Succeeded, Is.True);

            Vehicle vehicle = await context.Vehicles
                .AsNoTracking()
                .SingleAsync(v => v.RegistrationNumber == "CB9999AB");

            Assert.That(vehicle.Make, Is.EqualTo("Audi"));
            Assert.That(vehicle.CustomerId, Is.EqualTo(1));

            Assert.That(await context.Vehicles.CountAsync(),
                Is.EqualTo(2));

            Assert.That(await context.Customers.CountAsync(),
                Is.EqualTo(1));

            Assert.That(
                await context.DetailingOrders.AnyAsync(
                    o => o.VehicleId == vehicle.Id),
                Is.True);
        }

        // Create order with new vehicle with new customer
        [Test]
        public async Task CreateAsync_WithNewCustomer_ShouldCreateCustomer()
        {
            DetailingOrderCreateViewModel model =
                GetNewVehicleModel();

            model.CustomerMode = "new";
            model.ExistingCustomerId = null;
            model.FirstName = "Petar";
            model.LastName = "Petrov";
            model.PhoneNumber = "0877123456";
            model.Email = "petar@example.com";

            OrderSaveResult result =
                await service.CreateAsync(model);

            Assert.That(result.Succeeded, Is.True);

            Customer customer = await context.Customers
                .AsNoTracking()
                .SingleAsync(c => c.PhoneNumber == "0877123456");

            Vehicle vehicle = await context.Vehicles
                .AsNoTracking()
                .SingleAsync(v => v.RegistrationNumber == "CB9999AB");

            Assert.That(customer.FirstName, Is.EqualTo("Petar"));
            Assert.That(vehicle.CustomerId, Is.EqualTo(customer.Id));

            Assert.That(await context.Customers.CountAsync(),
                Is.EqualTo(2));
        }

        // Find customer by phone create order test
        [Test]
        public async Task CreateAsync_WithExistingPhone_ShouldReuseCustomer()
        {
            DetailingOrderCreateViewModel model =
                GetNewVehicleModel();

            model.CustomerMode = "new";
            model.ExistingCustomerId = null;
            model.FirstName = "Ivan";
            model.LastName = "Ivanov";
            model.PhoneNumber = "0888123456";

            OrderSaveResult result =
                await service.CreateAsync(model);

            Assert.That(result.Succeeded, Is.True);

            Vehicle vehicle = await context.Vehicles
                .AsNoTracking()
                .SingleAsync(v => v.RegistrationNumber == "CB9999AB");

            Assert.That(vehicle.CustomerId, Is.EqualTo(1));

            Assert.That(await context.Customers.CountAsync(),
                Is.EqualTo(1));
        }

        // Create order with invalid category
        [TestCase(null)]
        [TestCase(999)]
        public async Task CreateAsync_WithInvalidCategory_ShouldFail(
            int? categoryId)
        {
            DetailingOrderCreateViewModel model =
                GetNewVehicleModel();

            model.VehicleCategoryId = categoryId;

            OrderSaveResult result =
                await service.CreateAsync(model);

            Assert.That(result.Succeeded, Is.False);
            Assert.That(result.Field, Is.EqualTo("VehicleCategoryId"));

            Assert.That(await context.Vehicles.CountAsync(),
                Is.EqualTo(1));
        }

        // Create order with non existing customer
        [TestCase(null)]
        [TestCase(999)]
        public async Task CreateAsync_WithInvalidCustomer_ShouldFail(
    int? customerId)
        {
            DetailingOrderCreateViewModel model =
                GetNewVehicleModel();

            model.ExistingCustomerId = customerId;

            OrderSaveResult result =
                await service.CreateAsync(model);

            Assert.That(result.Succeeded, Is.False);
            Assert.That(result.Field, Is.EqualTo("ExistingCustomerId"));
        }

        // Create order with invalid data for new customer 
        [Test]
        public async Task CreateAsync_WithInvalidNewCustomer_ShouldFail()
        {
            DetailingOrderCreateViewModel model =
                GetNewVehicleModel();

            model.CustomerMode = "new";
            model.FirstName = "";
            model.LastName = "Petrov";
            model.PhoneNumber = "0877123456";

            OrderSaveResult result =
                await service.CreateAsync(model);

            Assert.That(result.Succeeded, Is.False);

            Assert.That(await context.Customers.CountAsync(),
                Is.EqualTo(1));

            Assert.That(await context.Vehicles.CountAsync(),
                Is.EqualTo(1));
        }

        // Create order with invalid data for new vehicle
        [Test]
        public async Task CreateAsync_WithInvalidNewVehicle_ShouldFail()
        {
            DetailingOrderCreateViewModel model =
                GetNewVehicleModel();

            model.Make = "";

            OrderSaveResult result =
                await service.CreateAsync(model);

            Assert.That(result.Succeeded, Is.False);
            Assert.That(result.Field, Is.EqualTo("Make"));

            Assert.That(await context.Vehicles.CountAsync(),
                Is.EqualTo(1));
        }

        // Create order with invalid VehicleMode
        [Test]
        public async Task CreateAsync_WithInvalidVehicleMode_ShouldFail()
        {
            DetailingOrderCreateViewModel model =
                GetValidCreateModel();

            model.VehicleMode = "invalid";

            OrderSaveResult result =
                await service.CreateAsync(model);

            Assert.That(result.Succeeded, Is.False);
            Assert.That(result.Field, Is.EqualTo("VehicleMode"));
        }

        // Create order with invalid CustomerMode

        [Test]
        public async Task CreateAsync_WithInvalidCustomerMode_ShouldFail()
        {
            DetailingOrderCreateViewModel model =
                GetNewVehicleModel();

            model.CustomerMode = "invalid";

            OrderSaveResult result =
                await service.CreateAsync(model);

            Assert.That(result.Succeeded, Is.False);
            Assert.That(result.Field, Is.EqualTo("CustomerMode"));
        }

        // Edit with valid status
        [TestCase("Pending")]
        [TestCase("In Progress")]
        [TestCase("Completed")]
        [TestCase("Cancelled")]
        public async Task EditAsync_WithValidStatus_ShouldUpdateOrder(
    string status)
        {
            OrderEditFormModel model = GetValidEditModel();

            model.Status = status;

            OrderSaveResult result =
                await service.EditAsync(1, model);

            Assert.That(result.Succeeded, Is.True);

            DetailingOrder order = await context.DetailingOrders
                .AsNoTracking()
                .SingleAsync(o => o.Id == 1);

            Assert.That(order.Status, Is.EqualTo(status));
            Assert.That(order.Notes, Is.EqualTo(model.Notes));

            Assert.That(
                order.AppointmentDate,
                Is.EqualTo(model.AppointmentDate));
        }

        // Edit non existing order
        [Test]
        public async Task EditAsync_WithInvalidId_ShouldReturnNotFound()
        {
            OrderEditFormModel model = GetValidEditModel();

            OrderSaveResult result =
                await service.EditAsync(999, model);

            Assert.That(result.Succeeded, Is.False);
            Assert.That(result.NotFound, Is.True);
        }

        // Edit order with invalid status
        [Test]
        public async Task EditAsync_WithInvalidStatus_ShouldFail()
        {
            OrderEditFormModel model = GetValidEditModel();

            model.Status = "Invalid status";

            OrderSaveResult result =
                await service.EditAsync(1, model);

            Assert.That(result.Succeeded, Is.False);
            Assert.That(result.Field, Is.EqualTo("Status"));

            DetailingOrder order = await context.DetailingOrders
                .AsNoTracking()
                .SingleAsync(o => o.Id == 1);

            Assert.That(order.Status, Is.EqualTo("Pending"));
        }

        // Edit order with invalid date
        [Test]
        public async Task EditAsync_WithInvalidDate_ShouldFail()
        {
            OrderEditFormModel model = GetValidEditModel();

            model.AppointmentDate = default;

            OrderSaveResult result =
                await service.EditAsync(1, model);

            Assert.That(result.Succeeded, Is.False);
            Assert.That(result.Field, Is.EqualTo("AppointmentDate"));
        }

        // Edit with invalid notes length
        [Test]
        public async Task EditAsync_WithLongNotes_ShouldFail()
        {
            OrderEditFormModel model = GetValidEditModel();

            model.Notes = new string('A', 1001);

            OrderSaveResult result =
                await service.EditAsync(1, model);

            Assert.That(result.Succeeded, Is.False);
            Assert.That(result.Field, Is.EqualTo("Notes"));
        }

        // Preserving original price edit
        [Test]
        public async Task EditAsync_ShouldPreserveOriginalPrices()
        {
            OrderEditFormModel model = GetValidEditModel();

            OrderSaveResult result =
                await service.EditAsync(1, model);

            Assert.That(result.Succeeded, Is.True);

            DetailingOrder order = await context.DetailingOrders
                .AsNoTracking()
                .Include(o => o.DetailingOrderServices)
                .SingleAsync(o => o.Id == 1);

            Assert.That(
                order.DetailingOrderServices.Sum(s => s.Price),
                Is.EqualTo(350m));
        }


        // Order search test
        [TestCase("Toyota")]
        [TestCase("Toyota RAV4")]
        [TestCase("RAV4")]
        [TestCase("CB1234AB")]
        [TestCase("Ivan Ivanov")]
        [TestCase("0888123456")]
        [TestCase("  Toyota  ")]
        public async Task GetPagedAsync_ShouldFilterOrders(
    string searchTerm)
        {
            OrderQueryModel model =
                await service.GetPagedAsync(searchTerm, null, 1);

            Assert.That(model.TotalOrders, Is.EqualTo(1));
            Assert.That(model.Orders.First().Id, Is.EqualTo(1));
        }

        // Filter by status test
        [TestCase("Pending", 1)]
        [TestCase("Completed", 0)]
        [TestCase("Cancelled", 0)]
        [TestCase("In Progress", 0)]
        public async Task GetPagedAsync_ShouldFilterByStatus(
    string status, int expectedCount)
        {
            OrderQueryModel model =
                await service.GetPagedAsync(null, status, 1);

            Assert.That(model.TotalOrders, Is.EqualTo(expectedCount));
            Assert.That(model.Orders.Count(), Is.EqualTo(expectedCount));
        }

        //Invalid filter status
        [Test]
        public async Task GetPagedAsync_WithInvalidStatus_ShouldIgnoreFilter()
        {
            OrderQueryModel model =
                await service.GetPagedAsync(null, "Invalid", 1);

            Assert.That(model.TotalOrders, Is.EqualTo(1));
            Assert.That(model.Status, Is.Null);
        }


        // Invalid page test

        [TestCase(-100)]
        [TestCase(0)]
        [TestCase(999)]
        public async Task GetPagedAsync_WithInvalidPage_ShouldCorrectPage(
    int currentPage)
        {
            OrderQueryModel model =
                await service.GetPagedAsync(null, null, currentPage);

            Assert.That(model.CurrentPage, Is.EqualTo(1));
            Assert.That(model.Orders.Count(), Is.EqualTo(1));
        }


        // Pagination test
        [Test]
        public async Task GetPagedAsync_ShouldReturnCorrectPage()
        {
            for (int i = 0; i < 14; i++)
            {
                DetailingOrder order = new DetailingOrder
                {
                    VehicleId = 1,
                    AppointmentDate = DateTime.Today,
                    CreatedOn = DateTime.Today.AddMinutes(i + 1),
                    Status = "Pending"
                };

                await context.DetailingOrders.AddAsync(order);
            }

            await context.SaveChangesAsync();

            OrderQueryModel firstPage =
                await service.GetPagedAsync(null, null, 1);

            OrderQueryModel secondPage =
                await service.GetPagedAsync(null, null, 2);

            Assert.That(firstPage.TotalOrders, Is.EqualTo(15));
            Assert.That(firstPage.TotalPages, Is.EqualTo(2));

            Assert.That(firstPage.Orders.Count(), Is.EqualTo(10));
            Assert.That(secondPage.Orders.Count(), Is.EqualTo(5));

            Assert.That(
                firstPage.Orders.Select(o => o.Id)
                    .Intersect(secondPage.Orders.Select(o => o.Id)),
                Is.Empty);
        }






    }
}
