using DetailingStudio.Data;
using DetailingStudio.Data.Common.Interfaces;
using DetailingStudio.Data.Models;
using DetailingStudio.Data.Repositories;
using DetailingStudio.Services.Core;
using DetailingStudio.Services.Core.Interfaces;
using DetailingStudio.Services.Tests.Helpers;
using DetailingStudio.Web.ViewModels.Vehicles;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace DetailingStudio.Services.Tests
{
    [TestFixture]
    public class VehicleServiceTests
    {
        private DetailingStudioDbContext context = null!;
        private IVehicleService service = null!;

        [SetUp]
        public async Task SetUp()
        {
            context = TestDb.CreateContext();
            IRepository<Vehicle> vehicleRepository = new Repository<Vehicle>(context);
            IRepository<Customer> customerRepository = new Repository<Customer>(context);
            IRepository<VehicleCategory> categoryRepository = new Repository<VehicleCategory>(context);


            service = new VehicleService(vehicleRepository, customerRepository, categoryRepository);

            Customer firstCustomer = new Customer
            {
                Id = 1,
                FirstName = "Ivan",
                LastName = "Ivanov",
                PhoneNumber = "0888123456"
            };

            Customer secondCustomer = new Customer
            {
                Id = 2,
                FirstName = "Georgi",
                LastName = "Georgiev",
                PhoneNumber = "0899123456"
            };

            await context.Customers.AddRangeAsync(firstCustomer, secondCustomer);

            Vehicle firstVehicle = new Vehicle
            {
                Id = 1,
                Make = "Toyota",
                Model = "RAV4",
                RegistrationNumber = "CB1234AB",
                VinNumber = "JTEHH20V000123456",
                Year = 2004,
                Color = "Black",
                CustomerId = 1,
                VehicleCategoryId = 4
            };

            Vehicle secondVehicle = new Vehicle
            {
                Id = 2,
                Make = "BMW",
                Model = "320",
                RegistrationNumber = "CB5678AB",
                Year = 2015,
                Color = "White",
                CustomerId = 2,
                VehicleCategoryId = 2
            };

            await context.Vehicles.AddRangeAsync(firstVehicle, secondVehicle);

            await context.SaveChangesAsync();
        }

        [TearDown]
        public void TearDown()
        {
            context.Database.EnsureDeleted();
            context.Dispose();
        }

        private VehicleFormModel GetValidFormModel()
        {
            return new VehicleFormModel
            {
                Make = "Audi",
                Model = "A4",
                RegistrationNumber = "CB9999AB",
                Year = 2020,
                Color = "Silver",
                CustomerId = 1,
                VehicleCategoryId = 2
            };
        }

        //Test for gettin vehicles 

        [Test]
        public async Task GetAllAsync_ShouldReturnOrderedVehicles()
        {
            IEnumerable<VehicleViewModel> vehicles =
                await service.GetAllAsync();

            Assert.That(vehicles.Count(), Is.EqualTo(2));
            Assert.That(vehicles.First().Make, Is.EqualTo("BMW"));
            Assert.That(vehicles.Last().Make, Is.EqualTo("Toyota"));
        }

        // Test for getting vehicle by id
        [Test]
        public async Task GetByIdAsync_ShouldReturnCorrectVehicle()
        {
            VehicleViewModel? vehicle =
                await service.GetByIdAsync(1);

            Assert.That(vehicle, Is.Not.Null);
            Assert.That(vehicle!.Id, Is.EqualTo(1));
            Assert.That(vehicle.Make, Is.EqualTo("Toyota"));
            Assert.That(vehicle.Model, Is.EqualTo("RAV4"));

            Assert.That(vehicle.RegistrationNumber,
                Is.EqualTo("CB1234AB"));

            Assert.That(vehicle.CustomerName,
                Is.EqualTo("Ivan Ivanov"));

            Assert.That(vehicle.CustomerPhoneNumber,
                Is.EqualTo("0888123456"));

            Assert.That(vehicle.VehicleCategoryName,
                Is.EqualTo("SUV"));
        }

        // Test for getting non existing vehicle by id 
        [Test]
        public async Task GetByIdAsync_WithInvalidId_ShouldReturnNull()
        {
            VehicleViewModel? vehicle =
                await service.GetByIdAsync(999);

            Assert.That(vehicle, Is.Null);
        }

        //Test for edit form load
        [Test]
        public async Task GetForEditAsync_ShouldReturnCorrectModel()
        {
            VehicleFormModel? model =
                await service.GetForEditAsync(1);

            Assert.That(model, Is.Not.Null);
            Assert.That(model!.Id, Is.EqualTo(1));
            Assert.That(model.Make, Is.EqualTo("Toyota"));
            Assert.That(model.Model, Is.EqualTo("RAV4"));
            Assert.That(model.Year, Is.EqualTo(2004));
            Assert.That(model.Color, Is.EqualTo("Black"));
            Assert.That(model.CustomerId, Is.EqualTo(1));
            Assert.That(model.VehicleCategoryId, Is.EqualTo(4));

            Assert.That(model.VinNumber,
                Is.EqualTo("JTEHH20V000123456"));
        }


        //Test for editting non existing vehicle

        [Test]
        public async Task GetForEditAsync_WithInvalidId_ShouldReturnNull()
        {
            VehicleFormModel? model =
                await service.GetForEditAsync(999);

            Assert.That(model, Is.Null);
        }

        // Test for creating a new vehicle with existing customer
        [Test]
        public async Task CreateAsync_WithExistingCustomer_ShouldCreateVehicle()
        {
            // Arrange
            VehicleFormModel model = GetValidFormModel();

            // Act
            VehicleSaveResult result =
                await service.CreateAsync(model);

            // Assert
            Assert.That(result,
                Is.EqualTo(VehicleSaveResult.Success));

            Vehicle? vehicle = await context.Vehicles
                .AsNoTracking()
                .FirstOrDefaultAsync(v =>
                    v.RegistrationNumber == "CB9999AB");

            Assert.That(vehicle, Is.Not.Null);
            Assert.That(vehicle!.Make, Is.EqualTo("Audi"));
            Assert.That(vehicle.Model, Is.EqualTo("A4"));
            Assert.That(vehicle.CustomerId, Is.EqualTo(1));
            Assert.That(vehicle.VehicleCategoryId, Is.EqualTo(2));

            Assert.That(await context.Vehicles.CountAsync(),
                Is.EqualTo(3));

            Assert.That(await context.Customers.CountAsync(),
                Is.EqualTo(2));
        }

        // Test for creating a new vehicle with new customer
        [Test]
        public async Task CreateAsync_WithNewOwner_ShouldCreateCustomer()
        {
            VehicleFormModel model = GetValidFormModel();

            model.CustomerId = null;
            model.OwnerInput = "Petar Petrov 0877123456";

            VehicleSaveResult result =
                await service.CreateAsync(model);

            Assert.That(result,
                Is.EqualTo(VehicleSaveResult.Success));

            Customer? customer = await context.Customers
                .AsNoTracking()
                .FirstOrDefaultAsync(c =>
                    c.PhoneNumber == "0877123456");

            Assert.That(customer, Is.Not.Null);
            Assert.That(customer!.FirstName, Is.EqualTo("Petar"));
            Assert.That(customer.LastName, Is.EqualTo("Petrov"));

            Vehicle vehicle = await context.Vehicles
                .AsNoTracking()
                .SingleAsync(v =>
                    v.RegistrationNumber == "CB9999AB");

            Assert.That(vehicle.CustomerId,
                Is.EqualTo(customer.Id));

            Assert.That(await context.Customers.CountAsync(),
                Is.EqualTo(3));
        }

        // Test for creating a new vehicle with customer phone number that already exists

        [Test]
        public async Task CreateAsync_WithExistingPhone_ShouldReuseCustomer()
        {
            VehicleFormModel model = GetValidFormModel();

            model.CustomerId = null;
            model.OwnerInput = "Ivan Ivanov 0888123456";

            VehicleSaveResult result =
                await service.CreateAsync(model);

            Assert.That(result,
                Is.EqualTo(VehicleSaveResult.Success));

            Vehicle vehicle = await context.Vehicles
                .AsNoTracking()
                .SingleAsync(v =>
                    v.RegistrationNumber == "CB9999AB");

            Assert.That(vehicle.CustomerId, Is.EqualTo(1));

            Assert.That(await context.Customers.CountAsync(),
                Is.EqualTo(2));
        }


        // Test for creating a new vehicle with invalid customer input
        [TestCase(null)]
        [TestCase("")]
        [TestCase("   ")]
        [TestCase("Ivan")]
        [TestCase("Ivan Ivanov")]
        [TestCase("Ivan Ivanov abc")]
        public async Task CreateAsync_WithInvalidOwner_ShouldReturnInvalidOwnerInput(
    string? ownerInput)
        {
            VehicleFormModel model = GetValidFormModel();

            model.CustomerId = null;
            model.OwnerInput = ownerInput;

            VehicleSaveResult result =
                await service.CreateAsync(model);

            Assert.That(result,
                Is.EqualTo(VehicleSaveResult.InvalidOwnerInput));

            Assert.That(await context.Vehicles.CountAsync(),
                Is.EqualTo(2));

            Assert.That(await context.Customers.CountAsync(),
                Is.EqualTo(2));
        }

        // Test for creating a new vehicle with non existing customer id
        [Test]
        public async Task CreateAsync_WithInvalidCustomer_ShouldReturnInvalidCustomer()
        {
            VehicleFormModel model = GetValidFormModel();

            model.CustomerId = 999;

            VehicleSaveResult result =
                await service.CreateAsync(model);

            Assert.That(result,
                Is.EqualTo(VehicleSaveResult.InvalidCustomer));

            Assert.That(await context.Vehicles.CountAsync(),
                Is.EqualTo(2));
        }

        // Test for creating a new vehicle with non existing vehicle category id
        [Test]
        public async Task CreateAsync_WithInvalidCategory_ShouldReturnInvalidCategory()
        {
            VehicleFormModel model = GetValidFormModel();

            model.VehicleCategoryId = 999;

            VehicleSaveResult result =
                await service.CreateAsync(model);

            Assert.That(result,
                Is.EqualTo(VehicleSaveResult.InvalidCategory));

            Assert.That(await context.Vehicles.CountAsync(),
                Is.EqualTo(2));
        }

        //Successful edit test
        [Test]
        public async Task EditAsync_ShouldUpdateVehicle()
        {
            VehicleFormModel model = GetValidFormModel();

            model.CustomerId = 2;

            VehicleSaveResult result =
                await service.EditAsync(1, model);

            Assert.That(result,
                Is.EqualTo(VehicleSaveResult.Success));

            Vehicle vehicle = await context.Vehicles
                .AsNoTracking()
                .SingleAsync(v => v.Id == 1);

            Assert.That(vehicle.Make, Is.EqualTo("Audi"));
            Assert.That(vehicle.Model, Is.EqualTo("A4"));
            Assert.That(vehicle.Year, Is.EqualTo(2020));
            Assert.That(vehicle.Color, Is.EqualTo("Silver"));
            Assert.That(vehicle.CustomerId, Is.EqualTo(2));
            Assert.That(vehicle.VehicleCategoryId, Is.EqualTo(2));

            Assert.That(vehicle.RegistrationNumber,
                Is.EqualTo("CB9999AB"));
        }

        // Non existing vehicle edit test
        [Test]
        public async Task EditAsync_WithInvalidId_ShouldReturnNotFound()
        {
            VehicleFormModel model = GetValidFormModel();

            VehicleSaveResult result =
                await service.EditAsync(999, model);

            Assert.That(result,
                Is.EqualTo(VehicleSaveResult.NotFound));
        }


        // Invalid customer edit test 
        [TestCase(null)]
        [TestCase(999)]
        public async Task EditAsync_WithInvalidCustomer_ShouldReturnInvalidCustomer(
    int? customerId)
        {
            VehicleFormModel model = GetValidFormModel();

            model.CustomerId = customerId;

            VehicleSaveResult result =
                await service.EditAsync(1, model);

            Assert.That(result,
                Is.EqualTo(VehicleSaveResult.InvalidCustomer));

            Vehicle vehicle = await context.Vehicles
                .AsNoTracking()
                .SingleAsync(v => v.Id == 1);

            Assert.That(vehicle.CustomerId, Is.EqualTo(1));
            Assert.That(vehicle.Make, Is.EqualTo("Toyota"));
        }

        // Invalid category edit test
        [Test]
        public async Task EditAsync_WithInvalidCategory_ShouldReturnInvalidCategory()
        {
            VehicleFormModel model = GetValidFormModel();

            model.VehicleCategoryId = 999;

            VehicleSaveResult result =
                await service.EditAsync(1, model);

            Assert.That(result,
                Is.EqualTo(VehicleSaveResult.InvalidCategory));

            Vehicle vehicle = await context.Vehicles
                .AsNoTracking()
                .SingleAsync(v => v.Id == 1);

            Assert.That(vehicle.VehicleCategoryId, Is.EqualTo(4));
            Assert.That(vehicle.Make, Is.EqualTo("Toyota"));
        }

        // Successful deletion test
        [Test]
        public async Task DeleteAsync_WithoutOrders_ShouldDeleteVehicle()
        {
            VehicleDeleteResult result =
                await service.DeleteAsync(1);

            Assert.That(result,
                Is.EqualTo(VehicleDeleteResult.Success));

            Assert.That(
                await context.Vehicles.AnyAsync(v => v.Id == 1),
                Is.False);

            Assert.That(await context.Customers.CountAsync(),
                Is.EqualTo(2));
        }


        // Deleting invalid vehicle test 
        [Test]
        public async Task DeleteAsync_WithInvalidId_ShouldReturnNotFound()
        {
            VehicleDeleteResult result =
                await service.DeleteAsync(999);

            Assert.That(result,
                Is.EqualTo(VehicleDeleteResult.NotFound));

            Assert.That(await context.Vehicles.CountAsync(),
                Is.EqualTo(2));
        }

        // Vehicle with orders delete test

        [Test]
        public async Task DeleteAsync_WithOrders_ShouldReturnHasOrders()
        {
            // Arrange
            DetailingOrder order = new DetailingOrder
            {
                VehicleId = 1,
                CreatedOn = DateTime.Now,
                AppointmentDate = DateTime.Today,
                Status = "Pending"
            };

            await context.DetailingOrders.AddAsync(order);
            await context.SaveChangesAsync();

            // Act
            VehicleDeleteResult result =
                await service.DeleteAsync(1);

            // Assert
            Assert.That(result,
                Is.EqualTo(VehicleDeleteResult.HasOrders));

            Assert.That(
                await context.Vehicles.AnyAsync(v => v.Id == 1),
                Is.True);

            Assert.That(
                await context.DetailingOrders.CountAsync(),
                Is.EqualTo(1));
        }


        //Vehicle category test 
        [Test]
        public async Task GetCategoriesAsync_ShouldReturnOrderedCategories()
        {
            IEnumerable<VehicleCategoryViewModel> categories =
                await service.GetCategoriesAsync();

            string[] expectedNames =
            {
                "Large",
                "Medium",
                "Small",
                "SUV",
                "Van"
            };

            Assert.That(categories.Count(), Is.EqualTo(5));

            Assert.That(
                categories.Select(c => c.Name),
                Is.EqualTo(expectedNames));
        }


        // Search test
        [TestCase("Toyota")]
        [TestCase("RAV4")]
        [TestCase("Toyota RAV4")]
        [TestCase("CB1234AB")]
        [TestCase("Ivan Ivanov")]
        [TestCase("0888123456")]
        [TestCase("SUV")]
        [TestCase("JTEHH20V000123456")]
        [TestCase("  Toyota  ")]
        public async Task GetPagedAsync_ShouldFilterVehicles(
            string searchTerm)
        {
            VehicleQueryModel model =
                await service.GetPagedAsync(searchTerm, 1);

            Assert.That(model.TotalVehicles, Is.EqualTo(1));
            Assert.That(model.Vehicles.Count(), Is.EqualTo(1));
            Assert.That(model.Vehicles.First().Id, Is.EqualTo(1));
        }


        // Search with no result test

        [Test]
        public async Task GetPagedAsync_WithoutMatches_ShouldReturnEmptyList()
        {
            VehicleQueryModel model =
                await service.GetPagedAsync("Mercedes", 1);

            Assert.That(model.Vehicles, Is.Empty);
            Assert.That(model.TotalVehicles, Is.Zero);
            Assert.That(model.TotalPages, Is.Zero);
            Assert.That(model.CurrentPage, Is.EqualTo(1));
        }


        // pagination test

        [Test]
        public async Task GetPagedAsync_ShouldReturnCorrectPage()
        {
            // Arrange
            for (int i = 0; i < 13; i++)
            {
                Vehicle vehicle = new Vehicle
                {
                    Make = "Audi",
                    Model = "A4",
                    RegistrationNumber = $"TEST{i:D3}",
                    CustomerId = 1,
                    VehicleCategoryId = 2
                };

                await context.Vehicles.AddAsync(vehicle);
            }

            await context.SaveChangesAsync();

            // Act
            VehicleQueryModel firstPage =
                await service.GetPagedAsync(null, 1);

            VehicleQueryModel secondPage =
                await service.GetPagedAsync(null, 2);

            // Assert
            Assert.That(firstPage.TotalVehicles, Is.EqualTo(15));
            Assert.That(firstPage.TotalPages, Is.EqualTo(2));
            Assert.That(firstPage.Vehicles.Count(), Is.EqualTo(10));

            Assert.That(secondPage.CurrentPage, Is.EqualTo(2));
            Assert.That(secondPage.Vehicles.Count(), Is.EqualTo(5));

            IEnumerable<int> firstPageIds =
                firstPage.Vehicles.Select(v => v.Id);

            IEnumerable<int> secondPageIds =
                secondPage.Vehicles.Select(v => v.Id);

            Assert.That(
                firstPageIds.Intersect(secondPageIds),
                Is.Empty);
        }

        // Invalid page number test 
        [TestCase(-100)]
        [TestCase(0)]
        [TestCase(9999)]
        public async Task GetPagedAsync_WithInvalidPage_ShouldCorrectPage(
    int currentPage)
        {
            VehicleQueryModel model =
                await service.GetPagedAsync(null, currentPage);

            Assert.That(model.CurrentPage, Is.EqualTo(1));
            Assert.That(model.Vehicles.Count(), Is.EqualTo(2));
        }




    }
}
