using DetailingStudio.Data;
using DetailingStudio.Data.Common.Interfaces;
using DetailingStudio.Data.Models;
using DetailingStudio.Data.Repositories;
using DetailingStudio.Services.Core;
using DetailingStudio.Services.Core.Interfaces;
using DetailingStudio.Services.Tests.Helpers;
using DetailingStudio.Web.ViewModels.Customers;
using Microsoft.EntityFrameworkCore;
using Moq;
using System;
using System.Collections.Generic;
using System.Text;

namespace DetailingStudio.Services.Tests
{
    [TestFixture]
    public class CustomerServiceTests
    {

        private DetailingStudioDbContext context = null!;
        private ICustomerService service = null!;

        [SetUp]
        public async Task SetUp()
        {
            context = TestDb.CreateContext();

            IRepository<Customer> repository = new Repository<Customer>(context);

            service = new CustomerService(repository);

            Customer firstCustomer = new Customer 
            { 
                Id = 1,
                FirstName = "Ivan",
                LastName = "Ivanov",
                PhoneNumber = "0888123456",
                Email = "ivan@example.com",
                CreatedOn = new DateTime(2026, 10, 2)
            };

            Customer secondCustomer = new Customer
            {
                Id = 2,
                FirstName = "Georgi",
                LastName = "Georgiev",
                PhoneNumber = "0899123456",
                Email = "georgi@example.com",
                CreatedOn = new DateTime(2026, 10, 2)
            };
            await context.Customers.AddRangeAsync(
               firstCustomer, secondCustomer);

            await context.SaveChangesAsync();
        }


        [TearDown]
        public void TearDown()
        {
            context.Database.EnsureDeleted();
            context.Dispose();
        }


        // Test for getting all customers
        [Test]
        public async Task GetAllAsync_ShouldReturnAllCustomers()
        {
            // Act
            IEnumerable<CustomerViewModel> customers =
                await service.GetAllAsync();

            // Assert
            Assert.That(customers.Count(), Is.EqualTo(2));
        }


        // Test for existing customer
        [Test]
        public async Task GetByIdAsync_WithExistingId_ShouldReturnCustomer()
        {
            // Act
            CustomerViewModel? customer =
                await service.GetByIdAsync(1);

            // Assert
            Assert.That(customer, Is.Not.Null);
            Assert.That(customer!.Id, Is.EqualTo(1));
            Assert.That(customer.FirstName, Is.EqualTo("Ivan"));
            Assert.That(customer.LastName, Is.EqualTo("Ivanov"));
            Assert.That(customer.PhoneNumber, Is.EqualTo("0888123456"));
            Assert.That(customer.Email, Is.EqualTo("ivan@example.com"));
        }

        // Test for non-existing customer
        [Test]
        public async Task GetByIdAsync_WithInvalidId_ShouldReturnNull()
        {
            // Act
            CustomerViewModel? customer =
                await service.GetByIdAsync(999);

            // Assert
            Assert.That(customer, Is.Null);
        }


        // Test for getting customer data for edit
        [Test]
        public async Task GetForEditAsync_ShouldReturnCorrectFormModel()
        {
            // Act
            CustomerFormModel? model =
                await service.GetForEditAsync(1);

            // Assert
            Assert.That(model, Is.Not.Null);
            Assert.That(model!.Id, Is.EqualTo(1));
            Assert.That(model.FirstName, Is.EqualTo("Ivan"));
            Assert.That(model.LastName, Is.EqualTo("Ivanov"));
            Assert.That(model.PhoneNumber, Is.EqualTo("0888123456"));
            Assert.That(model.Email, Is.EqualTo("ivan@example.com"));
        }


        //Test for getting non existing customer data for edit
        [Test]
        public async Task GetForEditAsync_WithInvalidId_ShouldReturnNull()
        {
            // Act
            CustomerFormModel? model =
                await service.GetForEditAsync(999);

            // Assert
            Assert.That(model, Is.Null);
        }


        // Test for create customer

        [Test]
        public async Task CreateAsync_ShouldAddCustomerToDatabase()
        {
            // Arrange
            CustomerFormModel model = new CustomerFormModel
            {
                FirstName = "Petar",
                LastName = "Petrov",
                PhoneNumber = "0877123456",
                Email = "petar@example.com"
            };

            // Act
            await service.CreateAsync(model);

            // Assert
            Customer? customer = await context.Customers
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Email == model.Email);

            Assert.That(customer, Is.Not.Null);
            Assert.That(customer!.FirstName, Is.EqualTo("Petar"));
            Assert.That(customer.LastName, Is.EqualTo("Petrov"));
            Assert.That(customer.PhoneNumber, Is.EqualTo("0877123456"));

            Assert.That(
                await context.Customers.CountAsync(),
                Is.EqualTo(3));
        }


        // Succesful edit test

        [Test]
        public async Task EditAsync_ShouldUpdateExistingCustomer()
        {
            // Arrange
            CustomerFormModel model = new CustomerFormModel
            {
                FirstName = "Boris",
                LastName = "Petrov",
                PhoneNumber = "0888111111",
                Email = "boris@example.com"
            };

            // Act
            bool result = await service.EditAsync(1, model);

            // Assert
            Customer customer = await context.Customers
                .AsNoTracking()
                .SingleAsync(c => c.Id == 1);

            Assert.That(result, Is.True);
            Assert.That(customer.FirstName, Is.EqualTo("Boris"));
            Assert.That(customer.LastName, Is.EqualTo("Petrov"));
            Assert.That(customer.PhoneNumber, Is.EqualTo("0888111111"));
            Assert.That(customer.Email, Is.EqualTo("boris@example.com"));
        }


        // Unsuccessful edit test
        [Test]
        public async Task EditAsync_WithInvalidId_ShouldReturnFalse()
        {
            // Arrange
            Mock<IRepository<Customer>> repositoryMock =
                new Mock<IRepository<Customer>>();

            repositoryMock
                .Setup(r => r.GetByIdAsync(999))
                .ReturnsAsync((Customer?)null);

            ICustomerService customerService =
                new CustomerService(repositoryMock.Object);

            CustomerFormModel model = new CustomerFormModel();

            // Act
            bool result = await customerService.EditAsync(999, model);

            // Assert
            Assert.That(result, Is.False);

            repositoryMock.Verify(
                r => r.SaveChangesAsync(),
                Times.Never());
        }


        // Successful delete test
        [Test]
        public async Task DeleteAsync_WithoutVehicles_ShouldDeleteCustomer()
        {
            // Act
            CustomerDeleteResult result =
                await service.DeleteAsync(1);

            // Assert
            Assert.That(
                result,
                Is.EqualTo(CustomerDeleteResult.Success));

            Assert.That(
                await context.Customers.AnyAsync(c => c.Id == 1),
                Is.False);
        }

        // Delete non existing customer test

        [Test]
        public async Task DeleteAsync_WithInvalidId_ShouldReturnNotFound()
        {
            // Act
            CustomerDeleteResult result =
                await service.DeleteAsync(999);

            // Assert
            Assert.That(
                result,
                Is.EqualTo(CustomerDeleteResult.NotFound));

            Assert.That(
                await context.Customers.CountAsync(),
                Is.EqualTo(2));
        }


        // Test for deleting customer with vehicles
        [Test]
        public async Task DeleteAsync_WithVehicles_ShouldReturnHasVehicles()
        {
            // Arrange
            Vehicle vehicle = new Vehicle
            {
                Make = "Toyota",
                Model = "RAV4",
                RegistrationNumber = "CB1234AB",
                Year = 2004,
                CustomerId = 1,
                VehicleCategoryId = 4
            };

            await context.Vehicles.AddAsync(vehicle);
            await context.SaveChangesAsync();

            // Act
            CustomerDeleteResult result =
                await service.DeleteAsync(1);

            // Assert
            Assert.That(
                result,
                Is.EqualTo(CustomerDeleteResult.HasVehicles));

            Assert.That(
                await context.Customers.AnyAsync(c => c.Id == 1),
                Is.True);

            Assert.That(
                await context.Vehicles.CountAsync(),
                Is.EqualTo(1));
        }

        // Search test 
        [TestCase("Ivan")]
        [TestCase("Ivan Ivanov")]
        [TestCase("0888123456")]
        [TestCase("ivan@example.com")]
        [TestCase("  Ivan  ")]
        public async Task GetPagedAsync_ShouldFilterCustomers(
    string searchTerm)
        {
            // Act
            CustomerQueryModel model =
                await service.GetPagedAsync(searchTerm, 1);

            // Assert
            Assert.That(model.TotalCustomers, Is.EqualTo(1));
            Assert.That(model.Customers.Count(), Is.EqualTo(1));
            Assert.That(model.Customers.First().Id, Is.EqualTo(1));
        }

        // Search with no result test 
        [Test]
        public async Task GetPagedAsync_WithoutMatches_ShouldReturnEmptyList()
        {
            // Act
            CustomerQueryModel model =
                await service.GetPagedAsync("NonExistingCustomer", 1);

            // Assert
            Assert.That(model.Customers, Is.Empty);
            Assert.That(model.TotalCustomers, Is.Zero);
            Assert.That(model.TotalPages, Is.Zero);
            Assert.That(model.CurrentPage, Is.EqualTo(1));
        }


        // Pagination test
        [Test]
        public async Task GetPagedAsync_ShouldReturnCorrectPage()
        {
            // Arrange
            for (int i = 0; i < 13; i++)
            {
                Customer customer = new Customer
                {
                    FirstName = $"Customer{i}",
                    LastName = "Test",
                    PhoneNumber = $"08880000{i:D2}"
                };

                await context.Customers.AddAsync(customer);
            }

            await context.SaveChangesAsync();

            // Act
            CustomerQueryModel firstPage =
                await service.GetPagedAsync(null, 1);

            CustomerQueryModel secondPage =
                await service.GetPagedAsync(null, 2);

            // Assert
            Assert.That(firstPage.TotalCustomers, Is.EqualTo(15));
            Assert.That(firstPage.TotalPages, Is.EqualTo(2));
            Assert.That(firstPage.Customers.Count(), Is.EqualTo(10));

            Assert.That(secondPage.CurrentPage, Is.EqualTo(2));
            Assert.That(secondPage.Customers.Count(), Is.EqualTo(5));

            IEnumerable<int> firstPageIds =
                firstPage.Customers.Select(c => c.Id);

            IEnumerable<int> secondPageIds =
                secondPage.Customers.Select(c => c.Id);

            Assert.That(
                firstPageIds.Intersect(secondPageIds),
                Is.Empty);
        }


        // Non exisying page test
        [TestCase(-100)]
        [TestCase(0)]
        [TestCase(9999)]
        public async Task GetPagedAsync_WithInvalidPage_ShouldCorrectPage(
    int currentPage)
        {
            // Act
            CustomerQueryModel model =
                await service.GetPagedAsync(null, currentPage);

            // Assert
            Assert.That(model.CurrentPage, Is.EqualTo(1));
            Assert.That(model.Customers.Count(), Is.EqualTo(2));
        }
    }
}
