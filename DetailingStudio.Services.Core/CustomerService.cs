using DetailingStudio.Data.Common.Interfaces;
using DetailingStudio.Data.Models;
using DetailingStudio.Web.ViewModels.Customers;
using DetailingStudio.Services.Core.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DetailingStudio.Services.Core
{
    public class CustomerService : ICustomerService
    {
        private readonly IRepository<Customer> repository;

        public CustomerService(IRepository<Customer> repository)
        {
            this.repository = repository;
        }

        public async Task<IEnumerable<CustomerViewModel>> GetAllAsync()
        {
            return await GetCustomerQuery()
                .OrderBy(c => c.CreatedOn)
                .ThenBy(c => c.FirstName)
                .ToListAsync();
        }

        public async Task<CustomerViewModel?> GetByIdAsync(int id)
        {
            return await GetCustomerQuery()
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<CustomerFormModel?> GetForEditAsync(int id)
        {
            return await repository.GetAllAsNoTracking()
                .Where(c => c.Id == id)
                .Select(c => new CustomerFormModel
                {
                    Id = c.Id,
                    FirstName = c.FirstName,
                    LastName = c.LastName,
                    PhoneNumber = c.PhoneNumber,
                    Email = c.Email
                })
                .FirstOrDefaultAsync();
        }

        public async Task CreateAsync(CustomerFormModel model)
        {
            Customer customer = new Customer
            {
                FirstName = model.FirstName,
                LastName = model.LastName,
                PhoneNumber = model.PhoneNumber,
                Email = model.Email,
                CreatedOn = DateTime.Now
            };

            await repository.AddAsync(customer);

            await repository.SaveChangesAsync();
        }

        public async Task<bool> EditAsync(
            int id, CustomerFormModel model)
        {
            Customer? customer =
                await repository.GetByIdAsync(id);

            if (customer == null)
            {
                return false;
            }

            customer.FirstName = model.FirstName;
            customer.LastName = model.LastName;
            customer.PhoneNumber = model.PhoneNumber;
            customer.Email = model.Email;

            await repository.SaveChangesAsync();

            return true;
        }

        public async Task<CustomerDeleteResult> DeleteAsync(int id)
        {
            Customer? customer =
                await repository.GetByIdAsync(id);

            if (customer == null)
            {
                return CustomerDeleteResult.NotFound;
            }

            bool hasVehicles = await repository.GetAllAsNoTracking()
                .AnyAsync(c => c.Id == id && c.Vehicles.Any());

            if (hasVehicles)
            {
                return CustomerDeleteResult.HasVehicles;
            }

            repository.Delete(customer);

            await repository.SaveChangesAsync();

            return CustomerDeleteResult.Success;
        }

        private IQueryable<CustomerViewModel> GetCustomerQuery()
        {
            return repository.GetAllAsNoTracking()
                .Select(c => new CustomerViewModel
                {
                    Id = c.Id,
                    FirstName = c.FirstName,
                    LastName = c.LastName,
                    PhoneNumber = c.PhoneNumber,
                    Email = c.Email,
                    CreatedOn = c.CreatedOn
                });
        }
    }
}