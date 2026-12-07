using DetailingStudio.Data.Common.Interfaces;
using DetailingStudio.Data.Models;
using DetailingStudio.Services.Core.Interfaces;
using DetailingStudio.Web.ViewModels.Vehicles;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;


namespace DetailingStudio.Services.Core
{
    public class VehicleService : IVehicleService
    {
        private const int PageSize = 10;
        private readonly IRepository<Vehicle> vehicleRepository;
        private readonly IRepository<Customer> customerRepository;
        private readonly IRepository<VehicleCategory> categoryRepository;

        public VehicleService(IRepository<Vehicle> vehicleRepository, IRepository<Customer> customerRepository, IRepository<VehicleCategory> categoryRepository)
        {
            this.vehicleRepository = vehicleRepository;
            this.customerRepository = customerRepository;
            this.categoryRepository = categoryRepository;
        }


        public async Task<VehicleQueryModel> GetPagedAsync(
    string? searchTerm, int currentPage)
        {
            IQueryable<VehicleViewModel> query = GetVehicleQuery();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                searchTerm = searchTerm.Trim();

                query = query.Where(v =>
                    v.Make.Contains(searchTerm) ||
                    v.Model.Contains(searchTerm) ||
                    (v.Make + " " + v.Model).Contains(searchTerm) ||
                    v.RegistrationNumber.Contains(searchTerm) ||
                    v.CustomerName.Contains(searchTerm) ||
                    v.CustomerPhoneNumber.Contains(searchTerm) ||
                    v.VehicleCategoryName.Contains(searchTerm) ||
                    (v.VinNumber != null &&
                        v.VinNumber.Contains(searchTerm)));
            }

            int totalVehicles = await query.CountAsync();

            int totalPages = (int)Math.Ceiling(
                (double)totalVehicles / PageSize);

            currentPage = Math.Clamp(
                currentPage, 1, Math.Max(1, totalPages));

            List<VehicleViewModel> vehicles = await query
                .OrderBy(v => v.Make)
                .ThenBy(v => v.Model)
                .ThenBy(v => v.Id)
                .Skip((currentPage - 1) * PageSize)
                .Take(PageSize)
                .ToListAsync();

            VehicleQueryModel model = new VehicleQueryModel
            {
                SearchTerm = searchTerm,
                CurrentPage = currentPage,
                PageSize = PageSize,
                TotalVehicles = totalVehicles,
                TotalPages = totalPages,
                Vehicles = vehicles
            };

            return model;
        }

        public async Task<IEnumerable<VehicleViewModel>> GetAllAsync()
        {
            return await GetVehicleQuery()
                .OrderBy(v => v.Make)
                .ThenBy(v => v.Model)
                .ToListAsync();
        }

        public async Task<VehicleViewModel?> GetByIdAsync(int id)
        {
            return await GetVehicleQuery()
                .FirstOrDefaultAsync(v => v.Id == id);
        }

        public async Task<VehicleFormModel?> GetForEditAsync(int id)
        {
            return await vehicleRepository.GetAllAsNoTracking()
                .Where(v => v.Id == id)
                .Select(v => new VehicleFormModel
                {
                    Id = v.Id,
                    Make = v.Make,
                    Model = v.Model,
                    RegistrationNumber = v.RegistrationNumber,
                    VinNumber = v.VinNumber,
                    Year = v.Year,
                    Color = v.Color,
                    CustomerId = v.CustomerId,
                    VehicleCategoryId = v.VehicleCategoryId
                })
                .FirstOrDefaultAsync();
        }

        public async Task<VehicleSaveResult> CreateAsync(VehicleFormModel model)
        {
            bool categoryExists = await categoryRepository
                .GetAllAsNoTracking()
                .AnyAsync(c => c.Id == model.VehicleCategoryId);

            if (!categoryExists)
            {
                return VehicleSaveResult.InvalidCategory;
            }

            Customer? customer;

            if (model.CustomerId.HasValue)
            {
                customer = await customerRepository
                    .GetByIdAsync(model.CustomerId.Value);

                if (customer == null)
                {
                    return VehicleSaveResult.InvalidCustomer;
                }
            }
            else
            {
                if (string.IsNullOrWhiteSpace(model.OwnerInput))
                {
                    return VehicleSaveResult.InvalidOwnerInput;
                }

                string[] customerData = model.OwnerInput.Split(
                    ' ',
                    StringSplitOptions.RemoveEmptyEntries);

                if (customerData.Length != 3)
                {
                    return VehicleSaveResult.InvalidOwnerInput;
                }

                Customer newCustomer = new Customer
                {
                    FirstName = customerData[0],
                    LastName = customerData[1],
                    PhoneNumber = customerData[2],
                    CreatedOn = DateTime.Now
                };

                bool isValidCustomer = Validator.TryValidateObject(
                    newCustomer,
                    new ValidationContext(newCustomer),
                    new List<ValidationResult>(),
                    validateAllProperties: true);

                if (!isValidCustomer)
                {
                    return VehicleSaveResult.InvalidOwnerInput;
                }

                customer = await customerRepository
                    .GetAll()
                    .FirstOrDefaultAsync(c =>
                        c.PhoneNumber == newCustomer.PhoneNumber);

                if (customer == null)
                {
                    customer = newCustomer;
                }
            }

            Vehicle vehicle = new Vehicle
            {
                Make = model.Make,
                Model = model.Model,
                RegistrationNumber = model.RegistrationNumber,
                VinNumber = model.VinNumber,
                Year = model.Year,
                Color = model.Color,
                Customer = customer,
                VehicleCategoryId = model.VehicleCategoryId
            };

            await vehicleRepository.AddAsync(vehicle);
            await vehicleRepository.SaveChangesAsync();

            return VehicleSaveResult.Success;
        }

        public async Task<VehicleSaveResult> EditAsync(
    int id, VehicleFormModel model)
        {
            Vehicle? vehicle = await vehicleRepository.GetByIdAsync(id);

            if (vehicle == null)
            {
                return VehicleSaveResult.NotFound;
            }

            if (!model.CustomerId.HasValue)
            {
                return VehicleSaveResult.InvalidCustomer;
            }

            bool customerExists = await customerRepository
                .GetAllAsNoTracking()
                .AnyAsync(c => c.Id == model.CustomerId.Value);

            if (!customerExists)
            {
                return VehicleSaveResult.InvalidCustomer;
            }

            bool categoryExists = await categoryRepository
                .GetAllAsNoTracking()
                .AnyAsync(c => c.Id == model.VehicleCategoryId);

            if (!categoryExists)
            {
                return VehicleSaveResult.InvalidCategory;
            }

            vehicle.Make = model.Make;
            vehicle.Model = model.Model;
            vehicle.RegistrationNumber = model.RegistrationNumber;
            vehicle.VinNumber = model.VinNumber;
            vehicle.Year = model.Year;
            vehicle.Color = model.Color;
            vehicle.CustomerId = model.CustomerId.Value;
            vehicle.VehicleCategoryId = model.VehicleCategoryId;

            await vehicleRepository.SaveChangesAsync();

            return VehicleSaveResult.Success;
        }

        public async Task<VehicleDeleteResult> DeleteAsync(int id)
        {
            Vehicle? vehicle = await vehicleRepository.GetByIdAsync(id);

            if (vehicle == null)
            {
                return VehicleDeleteResult.NotFound;
            }

            bool hasOrders = await vehicleRepository
                .GetAllAsNoTracking()
                .AnyAsync(v => v.Id == id && v.DetailingOrders.Any());

            if (hasOrders)
            {
                return VehicleDeleteResult.HasOrders;
            }

            vehicleRepository.Delete(vehicle);

            await vehicleRepository.SaveChangesAsync();

            return VehicleDeleteResult.Success;
        }

        private IQueryable<VehicleViewModel> GetVehicleQuery()
        {
            return vehicleRepository.GetAllAsNoTracking()
                .Select(v => new VehicleViewModel
                {
                    Id = v.Id,
                    Make = v.Make,
                    Model = v.Model,
                    RegistrationNumber = v.RegistrationNumber,
                    VinNumber = v.VinNumber,
                    Year = v.Year,
                    Color = v.Color,
                    CustomerName = v.Customer.FirstName + " " + v.Customer.LastName,
                    CustomerPhoneNumber = v.Customer.PhoneNumber,
                    VehicleCategoryName = v.VehicleCategory.Name
                });
        }
        public async Task<IEnumerable<VehicleCategoryViewModel>> GetCategoriesAsync()
        {
            return await categoryRepository.GetAllAsNoTracking()
                .OrderBy(c => c.Name)
                .Select(c => new VehicleCategoryViewModel
                {
                    Id = c.Id,
                    Name = c.Name
                })
                .ToListAsync();
        }
    }
}
