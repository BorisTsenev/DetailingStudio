using DetailingStudio.Data;
using DetailingStudio.Data.Models;
using DetailingStudio.Data.Models.Enums;
using DetailingStudio.Data.Repositories;
using DetailingStudio.Models.ViewModels;
using DetailingStudio.Services.Core;
using DetailingStudio.Services.Core.Interfaces;
using DetailingStudio.Services.Tests.Helpers;
using DetailingStudio.Web.ViewModels.Services;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace DetailingStudio.Services.Tests
{
    [TestFixture]
    public class ServiceServiceTests
    {
        private DetailingStudioDbContext context = null!;
        private IServiceService service = null!;

        [SetUp]
        public async Task SetUp()
        {
            context = TestDb.CreateContext();

            service = new ServiceService(
                new Repository<Service>(context),
                new Repository<ServicePrice>(context),
                new Repository<VehicleCategory>(context),
                new Repository<DetailingOrderService>(context));

            Service polishing = new Service
            {
                Id = 1,
                Name = "Polishing",
                Description = "Exterior polishing",
                IsActive = true,
                ServiceType = ServiceType.Main
            };

            for (int i = 1; i <= 5; i++)
            {
                polishing.ServicePrices.Add(new ServicePrice
                {
                    VehicleCategoryId = i,
                    Price = i * 100m
                });
            }

            Service ceramic = new Service
            {
                Id = 2,
                Name = "Ceramic coating",
                IsActive = true,
                ServiceType = ServiceType.Additional
            };

            ceramic.ServicePrices.Add(new ServicePrice
            {
                VehicleCategoryId = 1,
                Price = 300m
            });

            await context.Services.AddRangeAsync(
                polishing, ceramic);

            await context.SaveChangesAsync();
        }

        [TearDown]
        public void TearDown()
        {
            context.Database.EnsureDeleted();
            context.Dispose();
        }


        private ServiceCreateViewModel GetValidFormModel()
        {
            ServiceCreateViewModel model =
                new ServiceCreateViewModel
                {
                    Name = "Interior cleaning",
                    Description = "Full interior cleaning",
                    IsActive = true,
                    ServiceType = ServiceType.Main
                };

            for (int i = 1; i <= 5; i++)
            {
                model.ServicePrices.Add(new ServicePriceInputModel
                {
                    VehicleCategoryId = i,
                    Price = i * 50m
                });
            }

            return model;
        }


        // Get all services test
        [Test]
        public async Task GetAllAsync_ShouldReturnOrderedServices()
        {
            IEnumerable<ServiceViewModel> services =
                await service.GetAllAsync();

            Assert.That(services.Count(), Is.EqualTo(2));

            Assert.That(services.First().Name,
                Is.EqualTo("Ceramic coating"));

            Assert.That(services.Last().Name,
                Is.EqualTo("Polishing"));
        }

        // Category filter test

        [Test]
        public async Task GetAllAsync_ShouldFilterByCategory()
        {
            IEnumerable<ServiceViewModel> services =
                await service.GetAllAsync(4);

            Assert.That(services.Count(), Is.EqualTo(1));

            Assert.That(services.First().Name,
                Is.EqualTo("Polishing"));
        }

        // Filter by non existing category test
        [Test]
        public async Task GetAllAsync_WithInvalidCategory_ShouldReturnEmpty()
        {
            IEnumerable<ServiceViewModel> services =
                await service.GetAllAsync(999);

            Assert.That(services, Is.Empty);
        }

        // Get by id test
        [Test]
        public async Task GetByIdAsync_ShouldReturnCorrectService()
        {
            ServiceViewModel? model =
                await service.GetByIdAsync(1);

            Assert.That(model, Is.Not.Null);
            Assert.That(model!.Name, Is.EqualTo("Polishing"));
            Assert.That(model.Description, Is.EqualTo("Exterior polishing"));
            Assert.That(model.IsActive, Is.True);
            Assert.That(model.ServiceType, Is.EqualTo(ServiceType.Main));
            Assert.That(model.ServicePrices.Count, Is.EqualTo(5));

            Assert.That(
                model.ServicePrices.First().Price,
                Is.EqualTo(100m));

            Assert.That(
                model.ServicePrices.Last().Price,
                Is.EqualTo(500m));
        }

        // Get by id non existing service

        [Test]
        public async Task GetByIdAsync_WithInvalidId_ShouldReturnNull()
        {
            ServiceViewModel? model =
                await service.GetByIdAsync(999);

            Assert.That(model, Is.Null);
        }

        // Get create form test
        [Test]
        public async Task GetCreateModelAsync_ShouldReturnAllCategories()
        {
            ServiceCreateViewModel model =
                await service.GetCreateModelAsync();

            Assert.That(model.ServicePrices.Count, Is.EqualTo(5));

            int[] expectedIds = { 1, 2, 3, 4, 5 };

            Assert.That(
                model.ServicePrices.Select(p => p.VehicleCategoryId),
                Is.EqualTo(expectedIds));

            Assert.That(
                model.ServicePrices.All(p => p.Price == 0m),
                Is.True);
        }

        // Get edit form
        [Test]
        public async Task GetForEditAsync_ShouldReturnCorrectModel()
        {
            ServiceCreateViewModel? model =
                await service.GetForEditAsync(1);

            Assert.That(model, Is.Not.Null);
            Assert.That(model!.Name, Is.EqualTo("Polishing"));
            Assert.That(model.IsActive, Is.True);
            Assert.That(model.ServiceType, Is.EqualTo(ServiceType.Main));
            Assert.That(model.ServicePrices.Count, Is.EqualTo(5));

            Assert.That(
                model.ServicePrices.First().VehicleCategoryName,
                Is.EqualTo("Small"));
        }

        // Edit non existing service test

        [Test]
        public async Task GetForEditAsync_WithInvalidId_ShouldReturnNull()
        {
            ServiceCreateViewModel? model =
                await service.GetForEditAsync(999);

            Assert.That(model, Is.Null);
        }

        // Successful create service test
        [Test]
        public async Task CreateAsync_ShouldCreateServiceWithPrices()
        {
            // Arrange
            ServiceCreateViewModel model = GetValidFormModel();

            // Act
            ServiceSaveResult result =
                await service.CreateAsync(model);

            // Assert
            Assert.That(result,
                Is.EqualTo(ServiceSaveResult.Success));

            Service? createdService = await context.Services
                .AsNoTracking()
                .Include(s => s.ServicePrices)
                .FirstOrDefaultAsync(s => s.Name == model.Name);

            Assert.That(createdService, Is.Not.Null);
            Assert.That(createdService!.ServicePrices.Count, Is.EqualTo(5));
            Assert.That(createdService.Description, Is.EqualTo(model.Description));
            Assert.That(createdService.ServiceType, Is.EqualTo(model.ServiceType));

            ServicePrice suvPrice = createdService.ServicePrices
                .Single(p => p.VehicleCategoryId == 4);

            Assert.That(suvPrice.Price, Is.EqualTo(200m));

            Assert.That(await context.Services.CountAsync(),
                Is.EqualTo(3));
        }

        // Create service with invalid service type
        [Test]
        public async Task CreateAsync_WithInvalidType_ShouldReturnInvalidServiceType()
        {
            ServiceCreateViewModel model = GetValidFormModel();

            model.ServiceType = (ServiceType)999;

            ServiceSaveResult result =
                await service.CreateAsync(model);

            Assert.That(result,
                Is.EqualTo(ServiceSaveResult.InvalidServiceType));

            Assert.That(await context.Services.CountAsync(),
                Is.EqualTo(2));
        }

        // Create with invalid price test
        [TestCase("-50")]
        [TestCase("0")]
        [TestCase("10000.01")]
        [TestCase("25.123")]
        public async Task CreateAsync_WithInvalidPrice_ShouldReturnInvalidPrices(
    string priceValue)
        {
            ServiceCreateViewModel model = GetValidFormModel();

            model.ServicePrices[0].Price =
                decimal.Parse(priceValue, CultureInfo.InvariantCulture);

            ServiceSaveResult result =
                await service.CreateAsync(model);

            Assert.That(result,
                Is.EqualTo(ServiceSaveResult.InvalidPrices));

            Assert.That(await context.Services.CountAsync(),
                Is.EqualTo(2));
        }

        // Create with missing price for category
        [Test]
        public async Task CreateAsync_WithMissingCategory_ShouldReturnInvalidPrices()
        {
            ServiceCreateViewModel model = GetValidFormModel();

            model.ServicePrices.RemoveAt(0);

            ServiceSaveResult result =
                await service.CreateAsync(model);

            Assert.That(result,
                Is.EqualTo(ServiceSaveResult.InvalidPrices));

            Assert.That(await context.Services.CountAsync(),
                Is.EqualTo(2));
        }

        // Create with duplicate category test

        [Test]
        public async Task CreateAsync_WithDuplicateCategory_ShouldReturnInvalidPrices()
        {
            ServiceCreateViewModel model = GetValidFormModel();

            model.ServicePrices[1].VehicleCategoryId = 1;

            ServiceSaveResult result =
                await service.CreateAsync(model);

            Assert.That(result,
                Is.EqualTo(ServiceSaveResult.InvalidPrices));

            Assert.That(await context.Services.CountAsync(),
                Is.EqualTo(2));
        }

        // Create with non existing category
        [Test]
        public async Task CreateAsync_WithInvalidCategory_ShouldReturnInvalidPrices()
        {
            ServiceCreateViewModel model = GetValidFormModel();

            model.ServicePrices[0].VehicleCategoryId = 999;

            ServiceSaveResult result =
                await service.CreateAsync(model);

            Assert.That(result,
                Is.EqualTo(ServiceSaveResult.InvalidPrices));
        }

        // Successful edit test
        [Test]
        public async Task EditAsync_ShouldUpdateServiceAndPrices()
        {
            ServiceCreateViewModel model = GetValidFormModel();

            model.Name = "Updated polishing";
            model.IsActive = false;
            model.ServiceType = ServiceType.Additional;

            ServiceSaveResult result =
                await service.EditAsync(1, model);

            Assert.That(result,
                Is.EqualTo(ServiceSaveResult.Success));

            Service updatedService = await context.Services
                .AsNoTracking()
                .Include(s => s.ServicePrices)
                .SingleAsync(s => s.Id == 1);

            Assert.That(updatedService.Name,
                Is.EqualTo("Updated polishing"));

            Assert.That(updatedService.IsActive, Is.False);

            Assert.That(updatedService.ServiceType,
                Is.EqualTo(ServiceType.Additional));

            Assert.That(updatedService.ServicePrices.Count,
                Is.EqualTo(5));

            Assert.That(
                updatedService.ServicePrices
                    .Single(p => p.VehicleCategoryId == 4).Price,
                Is.EqualTo(200m));
        }

        // Add missing price edit test

        [Test]
        public async Task EditAsync_ShouldAddMissingPrices()
        {
            ServiceCreateViewModel model = GetValidFormModel();

            ServiceSaveResult result =
                await service.EditAsync(2, model);

            Assert.That(result,
                Is.EqualTo(ServiceSaveResult.Success));

            Service updatedService = await context.Services
                .AsNoTracking()
                .Include(s => s.ServicePrices)
                .SingleAsync(s => s.Id == 2);

            Assert.That(updatedService.ServicePrices.Count,
                Is.EqualTo(5));

            Assert.That(
                updatedService.ServicePrices
                    .Single(p => p.VehicleCategoryId == 5).Price,
                Is.EqualTo(250m));
        }

        // Edit non existing service test
        [Test]
        public async Task EditAsync_WithInvalidId_ShouldReturnNotFound()
        {
            ServiceCreateViewModel model = GetValidFormModel();

            ServiceSaveResult result =
                await service.EditAsync(999, model);

            Assert.That(result,
                Is.EqualTo(ServiceSaveResult.NotFound));
        }

        // Invalid type edit test
        [Test]
        public async Task EditAsync_WithInvalidType_ShouldReturnInvalidServiceType()
        {
            ServiceCreateViewModel model = GetValidFormModel();

            model.ServiceType = (ServiceType)999;

            ServiceSaveResult result =
                await service.EditAsync(1, model);

            Assert.That(result,
                Is.EqualTo(ServiceSaveResult.InvalidServiceType));
        }

        // invalid price edit test
        [Test]
        public async Task EditAsync_WithInvalidPrice_ShouldReturnInvalidPrices()
        {
            ServiceCreateViewModel model = GetValidFormModel();

            model.ServicePrices[0].Price = -100m;

            ServiceSaveResult result =
                await service.EditAsync(1, model);

            Assert.That(result,
                Is.EqualTo(ServiceSaveResult.InvalidPrices));

            Service originalService = await context.Services
                .AsNoTracking()
                .Include(s => s.ServicePrices)
                .SingleAsync(s => s.Id == 1);

            Assert.That(originalService.Name,
                Is.EqualTo("Polishing"));

            Assert.That(
                originalService.ServicePrices
                    .Single(p => p.VehicleCategoryId == 1).Price,
                Is.EqualTo(100m));
        }

        // Deletion of non used service 
        [Test]
        public async Task DeleteAsync_UnusedService_ShouldDeleteServiceAndPrices()
        {
            ServiceDeleteResult result =
                await service.DeleteAsync(1);

            Assert.That(result,
                Is.EqualTo(ServiceDeleteResult.Success));

            Assert.That(
                await context.Services.AnyAsync(s => s.Id == 1),
                Is.False);

            Assert.That(
                await context.ServicePrices.AnyAsync(p => p.ServiceId == 1),
                Is.False);
        }

        // Deletion of non existing service
        [Test]
        public async Task DeleteAsync_WithInvalidId_ShouldReturnNotFound()
        {
            ServiceDeleteResult result =
                await service.DeleteAsync(999);

            Assert.That(result,
                Is.EqualTo(ServiceDeleteResult.NotFound));

            Assert.That(await context.Services.CountAsync(),
                Is.EqualTo(2));
        }

        // Deletion of used service
        [Test]
        public async Task DeleteAsync_UsedService_ShouldDeactivateService()
        {
            // Arrange
            Customer customer = new Customer
            {
                FirstName = "Ivan",
                LastName = "Ivanov",
                PhoneNumber = "0888123456"
            };

            Vehicle vehicle = new Vehicle
            {
                Make = "Toyota",
                Model = "RAV4",
                RegistrationNumber = "CB1234AB",
                VehicleCategoryId = 4,
                Customer = customer
            };

            DetailingOrder order = new DetailingOrder
            {
                Vehicle = vehicle,
                AppointmentDate = DateTime.Today,
                CreatedOn = DateTime.Now,
                Status = "Completed"
            };

            order.DetailingOrderServices.Add(
                new DetailingOrderService
                {
                    ServiceId = 1,
                    Price = 400m
                });

            await context.DetailingOrders.AddAsync(order);
            await context.SaveChangesAsync();

            // Act
            ServiceDeleteResult result =
                await service.DeleteAsync(1);

            // Assert
            Assert.That(result,
                Is.EqualTo(ServiceDeleteResult.Deactivated));

            Service existingService = await context.Services
                .AsNoTracking()
                .SingleAsync(s => s.Id == 1);

            Assert.That(existingService.IsActive, Is.False);

            Assert.That(
                await context.ServicePrices.CountAsync(p => p.ServiceId == 1),
                Is.EqualTo(5));

            Assert.That(
                await context.DetailingOrderServices
                    .AnyAsync(os => os.ServiceId == 1 && os.Price == 400m),
                Is.True);
        }

        // Form test with valid categories
        [Test]
        public async Task PrepareFormAsync_WithValidCategories_ShouldReturnTrue()
        {
            ServiceCreateViewModel model = GetValidFormModel();

            bool result = await service.PrepareFormAsync(model);

            Assert.That(result, Is.True);

            Assert.That(model.ServicePrices.Count, Is.EqualTo(5));

            Assert.That(
                model.ServicePrices.First().VehicleCategoryName,
                Is.EqualTo("Small"));

            Assert.That(
                model.ServicePrices.Last().VehicleCategoryName,
                Is.EqualTo("Van"));
        }

        // form with missing category test

        [Test]
        public async Task PrepareFormAsync_WithMissingCategory_ShouldRestoreCategories()
        {
            ServiceCreateViewModel model = GetValidFormModel();

            model.ServicePrices.RemoveAt(0);

            bool result = await service.PrepareFormAsync(model);

            Assert.That(result, Is.False);

            Assert.That(model.ServicePrices.Count,
                Is.EqualTo(5));

            Assert.That(
                model.ServicePrices
                    .Single(p => p.VehicleCategoryId == 1).Price,
                Is.Zero);

            Assert.That(
                model.ServicePrices
                    .Single(p => p.VehicleCategoryId == 2).Price,
                Is.EqualTo(100m));
        }

    }


}
