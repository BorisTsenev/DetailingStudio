using System.ComponentModel.DataAnnotations;
using DetailingStudio.Common;
using DetailingStudio.Data.Common.Interfaces;
using DetailingStudio.Data.Models;
using DetailingStudio.Models.ViewModels;
using DetailingStudio.Services.Core.Interfaces;
using DetailingStudio.Web.ViewModels.Orders;
using Microsoft.EntityFrameworkCore;

namespace DetailingStudio.Services.Core
{
    public class OrderService : IDetailingOrderService
    {
        private const int PageSize = 10;
        private readonly IRepository<DetailingOrder> orderRepository;
        private readonly IRepository<Vehicle> vehicleRepository;
        private readonly IRepository<Customer> customerRepository;
        private readonly IRepository<VehicleCategory> categoryRepository;
        private readonly IRepository<Service> serviceRepository;
        private readonly IRepository<ServicePrice> priceRepository;

        public OrderService(
            IRepository<DetailingOrder> orderRepository,
            IRepository<Vehicle> vehicleRepository,
            IRepository<Customer> customerRepository,
            IRepository<VehicleCategory> categoryRepository,
            IRepository<Service> serviceRepository,
            IRepository<ServicePrice> priceRepository)
        {
            this.orderRepository = orderRepository;
            this.vehicleRepository = vehicleRepository;
            this.customerRepository = customerRepository;
            this.categoryRepository = categoryRepository;
            this.serviceRepository = serviceRepository;
            this.priceRepository = priceRepository;
        }

        public async Task<List<DetailingOrder>> GetAllAsync()
        {
            return await GetOrderQuery()
                .OrderByDescending(o => o.CreatedOn)
                .ToListAsync();
        }


        public async Task<OrderQueryModel> GetPagedAsync(
    string? searchTerm,
    string? status,
    int currentPage)
        {
            IQueryable<DetailingOrder> query = GetOrderQuery();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                searchTerm = searchTerm.Trim();

                query = query.Where(o =>
                    o.Vehicle.Make.Contains(searchTerm) ||
                    o.Vehicle.Model.Contains(searchTerm) ||
                    (o.Vehicle.Make + " " +
                        o.Vehicle.Model).Contains(searchTerm) ||
                    o.Vehicle.RegistrationNumber.Contains(searchTerm) ||
                    o.Vehicle.Customer.FirstName.Contains(searchTerm) ||
                    o.Vehicle.Customer.LastName.Contains(searchTerm) ||
                    (o.Vehicle.Customer.FirstName + " " +
                        o.Vehicle.Customer.LastName).Contains(searchTerm) ||
                    o.Vehicle.Customer.PhoneNumber.Contains(searchTerm));
            }

            if (!string.IsNullOrWhiteSpace(status) &&
                IsStatusValid(status))
            {
                query = query.Where(o => o.Status == status);
            }
            else
            {
                status = null;
            }

            int totalOrders = await query.CountAsync();

            int totalPages = (int)Math.Ceiling(
                (double)totalOrders / PageSize);

            currentPage = Math.Clamp(
                currentPage, 1, Math.Max(1, totalPages));

            List<DetailingOrder> orders = await query
                .OrderByDescending(o => o.CreatedOn)
                .ThenByDescending(o => o.Id)
                .Skip((currentPage - 1) * PageSize)
                .Take(PageSize)
                .ToListAsync();

            OrderQueryModel model = new OrderQueryModel
            {
                SearchTerm = searchTerm,
                Status = status,
                CurrentPage = currentPage,
                PageSize = PageSize,
                TotalOrders = totalOrders,
                TotalPages = totalPages,
                Orders = orders
            };

            return model;
        }


        public async Task<DetailingOrder?> GetByIdAsync(int id)
        {
            return await GetOrderQuery()
                .FirstOrDefaultAsync(o => o.Id == id);
        }

        public async Task<OrderEditFormModel?> GetForEditAsync(int id)
        {
            return await orderRepository.GetAllAsNoTracking()
                .Where(o => o.Id == id)
                .Select(o => new OrderEditFormModel
                {
                    Id = o.Id,
                    AppointmentDate = o.AppointmentDate,
                    Status = o.Status,
                    Notes = o.Notes
                })
                .FirstOrDefaultAsync();
        }

        public async Task<(
            List<Vehicle> Vehicles,
            List<VehicleCategory> Categories,
            List<Service> ServicesList,
            List<Customer> Customers
        )> GetCreateDataAsync()
        {
            var vehicles = await vehicleRepository
                .GetAllAsNoTracking()
                .Include(v => v.Customer)
                .Include(v => v.VehicleCategory)
                .ToListAsync();

            var categories = await categoryRepository
                .GetAllAsNoTracking()
                .ToListAsync();

            var services = await serviceRepository
                .GetAllAsNoTracking()
                .Where(s => s.IsActive)
                .Include(s => s.ServicePrices)
                .ThenInclude(p => p.VehicleCategory)
                .ToListAsync();

            var customers = await customerRepository
                .GetAllAsNoTracking()
                .OrderBy(c => c.FirstName)
                .ThenBy(c => c.LastName)
                .ToListAsync();

            return (vehicles, categories, services, customers);
        }

        public async Task<OrderSaveResult> CreateAsync(
            DetailingOrderCreateViewModel form)
        {
            if (form.SelectedServiceIds.Count == 0)
            {
                return OrderSaveResult.Invalid(
                    nameof(form.SelectedServiceIds),
                    "Select at least one service.");
            }

            if (form.AppointmentDate == default)
            {
                return OrderSaveResult.Invalid(
                    nameof(form.AppointmentDate),
                    "Appointment date is required.");
            }

            if (form.Notes?.Length >
                ValidationConstants.DetailingOrderNotesMaxLength)
            {
                return OrderSaveResult.Invalid(
                    nameof(form.Notes),
                    "Notes are too long.");
            }

            Vehicle? vehicle;

            if (form.VehicleMode == "existing")
            {
                if (!form.ExistingVehicleId.HasValue)
                {
                    return OrderSaveResult.Invalid(
                        nameof(form.ExistingVehicleId),
                        "Select a vehicle.");
                }

                vehicle = await vehicleRepository
                    .GetByIdAsync(form.ExistingVehicleId.Value);

                if (vehicle == null)
                {
                    return OrderSaveResult.Invalid(
                        nameof(form.ExistingVehicleId),
                        "The selected vehicle does not exist.");
                }
            }
            else if (form.VehicleMode == "new")
            {
                if (!form.VehicleCategoryId.HasValue ||
                    !await categoryRepository.GetAllAsNoTracking()
                        .AnyAsync(c => c.Id ==
                            form.VehicleCategoryId.Value))
                {
                    return OrderSaveResult.Invalid(
                        nameof(form.VehicleCategoryId),
                        "Select a valid vehicle category.");
                }

                Customer? customer;

                if (form.CustomerMode == "existing")
                {
                    if (!form.ExistingCustomerId.HasValue)
                    {
                        return OrderSaveResult.Invalid(
                            nameof(form.ExistingCustomerId),
                            "Select a customer.");
                    }

                    customer = await customerRepository
                        .GetByIdAsync(form.ExistingCustomerId.Value);

                    if (customer == null)
                    {
                        return OrderSaveResult.Invalid(
                            nameof(form.ExistingCustomerId),
                            "The selected customer does not exist.");
                    }
                }
                else if (form.CustomerMode == "new")
                {
                    Customer newCustomer = new Customer
                    {
                        FirstName = form.FirstName?.Trim() ?? "",
                        LastName = form.LastName?.Trim() ?? "",
                        PhoneNumber = form.PhoneNumber?.Trim() ?? "",
                        Email = form.Email,
                        CreatedOn = DateTime.Now
                    };

                    var customerError = ValidateEntity(newCustomer);

                    if (customerError != null)
                    {
                        return customerError;
                    }

                    customer = await customerRepository.GetAll()
                        .FirstOrDefaultAsync(c =>
                            c.PhoneNumber == newCustomer.PhoneNumber);

                    customer ??= newCustomer;
                }
                else
                {
                    return OrderSaveResult.Invalid(
                        nameof(form.CustomerMode),
                        "Invalid customer mode.");
                }

                vehicle = new Vehicle
                {
                    Make = form.Make?.Trim() ?? "",
                    Model = form.Model?.Trim() ?? "",
                    RegistrationNumber =
                        form.RegistrationNumber?.Trim() ?? "",
                    VinNumber = form.VinNumber,
                    Year = form.Year,
                    Color = form.Color,
                    VehicleCategoryId = form.VehicleCategoryId.Value,
                    Customer = customer
                };

                var vehicleError = ValidateEntity(vehicle);

                if (vehicleError != null)
                {
                    return vehicleError;
                }
            }
            else
            {
                return OrderSaveResult.Invalid(
                    nameof(form.VehicleMode),
                    "Invalid vehicle mode.");
            }

            var selectedServiceIds = form.SelectedServiceIds
                .Distinct()
                .ToList();

            var servicePrices = await priceRepository
                .GetAllAsNoTracking()
                .Where(p =>
                    selectedServiceIds.Contains(p.ServiceId) &&
                    p.VehicleCategoryId == vehicle.VehicleCategoryId &&
                    p.Service.IsActive)
                .ToListAsync();

            if (servicePrices.Count != selectedServiceIds.Count)
            {
                return OrderSaveResult.Invalid(
                    nameof(form.SelectedServiceIds),
                    "One or more selected services are unavailable " +
                    "for this vehicle category.");
            }

            DetailingOrder order = new DetailingOrder
            {
                Vehicle = vehicle,
                CreatedOn = DateTime.Now,
                AppointmentDate = form.AppointmentDate,
                Status = "Pending",
                Notes = form.Notes
            };

            foreach (var price in servicePrices)
            {
                order.DetailingOrderServices.Add(
                    new DetailingOrderService
                    {
                        ServiceId = price.ServiceId,
                        Price = price.Price
                    });
            }

            await orderRepository.AddAsync(order);

            await orderRepository.SaveChangesAsync();

            return OrderSaveResult.Success();
        }

        public async Task<OrderSaveResult> EditAsync(
            int id, OrderEditFormModel form)
        {
            var order = await orderRepository.GetByIdAsync(id);

            if (order == null)
            {
                return OrderSaveResult.Missing();
            }

            if (form.AppointmentDate == default)
            {
                return OrderSaveResult.Invalid(
                    nameof(form.AppointmentDate),
                    "Appointment date is required.");
            }

            if (!IsStatusValid(form.Status))
            {
                return OrderSaveResult.Invalid(
                    nameof(form.Status),
                    "Invalid order status.");
            }

            if (form.Notes?.Length >
                ValidationConstants.DetailingOrderNotesMaxLength)
            {
                return OrderSaveResult.Invalid(
                    nameof(form.Notes),
                    "Notes are too long.");
            }

            order.AppointmentDate = form.AppointmentDate;
            order.Status = form.Status;
            order.Notes = form.Notes;

            await orderRepository.SaveChangesAsync();

            return OrderSaveResult.Success();
        }

        private IQueryable<DetailingOrder> GetOrderQuery()
        {
            return orderRepository.GetAllAsNoTracking()
                .Include(o => o.Vehicle)
                    .ThenInclude(v => v.Customer)
                .Include(o => o.Vehicle)
                    .ThenInclude(v => v.VehicleCategory)
                .Include(o => o.DetailingOrderServices)
                    .ThenInclude(os => os.Service);
        }

        private static bool IsStatusValid(string status)
        {
            return status is "Pending"
                or "In Progress"
                or "Completed"
                or "Cancelled";
        }

        private static OrderSaveResult? ValidateEntity(object entity)
        {
            var errors = new List<ValidationResult>();

            bool isValid = Validator.TryValidateObject(
                entity,
                new ValidationContext(entity),
                errors,
                validateAllProperties: true);

            if (isValid)
            {
                return null;
            }

            var error = errors.First();

            return OrderSaveResult.Invalid(
                error.MemberNames.FirstOrDefault() ?? string.Empty,
                error.ErrorMessage ?? "Invalid data.");
        }
    }
}