using DetailingStudio.Data.Common.Interfaces;
using DetailingStudio.Data.Models;
using DetailingStudio.Models.ViewModels;
using DetailingStudio.Services.Core.Interfaces;
using DetailingStudio.Web.ViewModels.Services;
using Microsoft.EntityFrameworkCore;

namespace DetailingStudio.Services.Core
{
    public class ServiceService : IServiceService
    {
        private readonly IRepository<Service> serviceRepository;
        private readonly IRepository<ServicePrice> priceRepository;
        private readonly IRepository<VehicleCategory> categoryRepository;
        private readonly IRepository<DetailingOrderService> orderServiceRepository;

        public ServiceService(
            IRepository<Service> serviceRepository,
            IRepository<ServicePrice> priceRepository,
            IRepository<VehicleCategory> categoryRepository,
            IRepository<DetailingOrderService> orderServiceRepository)
        {
            this.serviceRepository = serviceRepository;
            this.priceRepository = priceRepository;
            this.categoryRepository = categoryRepository;
            this.orderServiceRepository = orderServiceRepository;
        }


        public async Task<IEnumerable<ServiceViewModel>> GetAllAsync(
            int? categoryId = null)
        {
            var query = serviceRepository.GetAllAsNoTracking();

            if (categoryId.HasValue)
            {
                query = query.Where(s => s.ServicePrices
                    .Any(p => p.VehicleCategoryId == categoryId.Value));
            }

            return await MapServices(query)
                .OrderBy(s => s.Name)
                .ToListAsync();
        }



        public async Task<ServiceViewModel?> GetByIdAsync(int id)
        {
            return await MapServices(
                    serviceRepository.GetAllAsNoTracking())
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<ServiceCreateViewModel> GetCreateModelAsync()
        {
            return new ServiceCreateViewModel
            {
                ServicePrices = await categoryRepository
                    .GetAllAsNoTracking()
                    .OrderBy(c => c.Id)
                    .Select(c => new ServicePriceInputModel
                    {
                        VehicleCategoryId = c.Id,
                        VehicleCategoryName = c.Name
                    })
                    .ToListAsync()
            };
        }


        public async Task<ServiceCreateViewModel?> GetForEditAsync(int id)
        {
            var service = await GetByIdAsync(id);

            if (service == null)
            {
                return null;
            }


            var form = new ServiceCreateViewModel
            {
                Name = service.Name,
                Description = service.Description,
                IsActive = service.IsActive,
                ServiceType = service.ServiceType,
                ServicePrices = service.ServicePrices
            };

            await PrepareFormAsync(form);

            return form;
        }


        public async Task<ServiceSaveResult> CreateAsync(
            ServiceCreateViewModel form)
        {
            if (!Enum.IsDefined(form.ServiceType))
            {
                return ServiceSaveResult.InvalidServiceType;
            }


            if (!await ArePricesValidAsync(form))
            {
                return ServiceSaveResult.InvalidPrices;
            }

            Service service = new Service
            {
                Name = form.Name,
                Description = form.Description,
                IsActive = form.IsActive,
                ServiceType = form.ServiceType
            };

            foreach (var price in form.ServicePrices)
            {
                service.ServicePrices.Add(new ServicePrice
                {
                    VehicleCategoryId = price.VehicleCategoryId,
                    Price = price.Price
                });
            }

            await serviceRepository.AddAsync(service);

            await serviceRepository.SaveChangesAsync();

            return ServiceSaveResult.Success;
        }

        public async Task<ServiceSaveResult> EditAsync(
            int id, ServiceCreateViewModel form)
        {
            Service? service = await serviceRepository.GetAll()
                .Include(s => s.ServicePrices)
                .FirstOrDefaultAsync(s => s.Id == id);


            if (service == null)
            {
                return ServiceSaveResult.NotFound;
            }

            if (!Enum.IsDefined(form.ServiceType))
            {
                return ServiceSaveResult.InvalidServiceType;
            }


            if (!await ArePricesValidAsync(form))
            {
                return ServiceSaveResult.InvalidPrices;
            }



            service.Name = form.Name;
            service.Description = form.Description;
            service.IsActive = form.IsActive;
            service.ServiceType = form.ServiceType;

            foreach (var priceInput in form.ServicePrices)
            {

                var existingPrice = service.ServicePrices
                    .FirstOrDefault(p =>
                        p.VehicleCategoryId ==
                        priceInput.VehicleCategoryId);

                if (existingPrice != null)
                {
                    existingPrice.Price = priceInput.Price;
                }
                else
                {
                    service.ServicePrices.Add(new ServicePrice
                    {
                        VehicleCategoryId =
                            priceInput.VehicleCategoryId,

                        Price = priceInput.Price
                    });
                }

            }

            await serviceRepository.SaveChangesAsync();

            return ServiceSaveResult.Success;
        }

        public async Task<ServiceDeleteResult> DeleteAsync(int id)
        {
            Service? service = await serviceRepository.GetAll()
                .Include(s => s.ServicePrices)
                .FirstOrDefaultAsync(s => s.Id == id);


            if (service == null)
            {
                return ServiceDeleteResult.NotFound;
            }



            bool isUsedInOrder = await orderServiceRepository
                .GetAllAsNoTracking()
                .AnyAsync(os => os.ServiceId == id);


            if (isUsedInOrder)
            {
                service.IsActive = false;

                await serviceRepository.SaveChangesAsync();

                return ServiceDeleteResult.Deactivated;
            }


            foreach (var price in service.ServicePrices.ToList())
            {
                priceRepository.Delete(price);
            }



            serviceRepository.Delete(service);

            await serviceRepository.SaveChangesAsync();

            return ServiceDeleteResult.Success;
        }


        public async Task<bool> PrepareFormAsync(
            ServiceCreateViewModel form)
        {

            var categories = await categoryRepository
                .GetAllAsNoTracking()
                .OrderBy(c => c.Id)
                .ToListAsync();


            bool sameCategories =
                form.ServicePrices.Count == categories.Count &&
                form.ServicePrices
                    .Select(p => p.VehicleCategoryId)
                    .Distinct()
                    .Count() == categories.Count &&
                categories.All(c => form.ServicePrices
                    .Any(p => p.VehicleCategoryId == c.Id));


            if (sameCategories)
            {

                foreach (var price in form.ServicePrices)
                {
                    price.VehicleCategoryName = categories
                        .First(c => c.Id == price.VehicleCategoryId)
                        .Name;
                }

                return true;

            }

            form.ServicePrices = categories
                .Select(c => new ServicePriceInputModel
                {
                    VehicleCategoryId = c.Id,
                    VehicleCategoryName = c.Name,
                    Price = form.ServicePrices
                        .FirstOrDefault(p =>
                            p.VehicleCategoryId == c.Id)?.Price ?? 0
                })
                .ToList();



            return false;
        }

        private async Task<bool> ArePricesValidAsync(
            ServiceCreateViewModel form)
        {

            var categoryIds = await categoryRepository
                .GetAllAsNoTracking()
                .Select(c => c.Id)
                .ToListAsync();


            if (form.ServicePrices.Count != categoryIds.Count)
            {
                return false;
            }


            bool validCategories = categoryIds.All(id =>
                form.ServicePrices.Count(p =>
                    p.VehicleCategoryId == id) == 1);



            bool validPrices = form.ServicePrices.All(p =>
                p.Price >= 0.01m &&
                p.Price <= 10000m &&
                decimal.Round(p.Price, 2) == p.Price);

            return validCategories && validPrices;
        }



        private IQueryable<ServiceViewModel> MapServices(
            IQueryable<Service> query)
        {
            return query.Select(s => new ServiceViewModel
            {
                Id = s.Id,
                Name = s.Name,
                Description = s.Description,
                IsActive = s.IsActive,
                ServiceType = s.ServiceType,

                ServicePrices = s.ServicePrices
                    .OrderBy(p => p.VehicleCategoryId)
                    .Select(p => new ServicePriceInputModel
                    {
                        VehicleCategoryId = p.VehicleCategoryId,
                        VehicleCategoryName = p.VehicleCategory.Name,
                        Price = p.Price
                    })
                    .ToList()
            });



        }
    }
}