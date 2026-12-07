using DetailingStudio.GCommon;
using DetailingStudio.Models.ViewModels;
using DetailingStudio.Services.Core;
using DetailingStudio.Services.Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace DetailingStudio.Controllers
{
    [Authorize]
    public class ServicesController : Controller
    {
        private readonly IServiceService serviceService;
        private readonly IVehicleService vehicleService;

        public ServicesController(
            IServiceService serviceService,
            IVehicleService vehicleService)
        {
            this.serviceService = serviceService;
            this.vehicleService = vehicleService;
        }

        public async Task<IActionResult> Index(int? categoryId)
        {
            var categories = await vehicleService.GetCategoriesAsync();

            ViewBag.Categories = new SelectList(
                categories,
                "Id",
                "Name",
                categoryId);

            ViewBag.SelectedCategoryId = categoryId;

            return View(await serviceService.GetAllAsync(categoryId));
        }

        [Authorize(Roles = RoleConstants.Administrator)]
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            return View(await serviceService.GetCreateModelAsync());
        }

        [Authorize(Roles = RoleConstants.Administrator)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            ServiceCreateViewModel form)
        {
            if (!ModelState.IsValid)
            {
                await PrepareInvalidFormAsync(form);

                return View(form);
            }

            var result = await serviceService.CreateAsync(form);

            if (result == ServiceSaveResult.Success)
            {
                return RedirectToAction(nameof(Index));
            }

            AddSaveErrors(result);

            await PrepareInvalidFormAsync(form);

            return View(form);
        }

        [Authorize(Roles = RoleConstants.Administrator)]
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var service = await serviceService.GetByIdAsync(id);

            if (service == null)
            {
                return NotFound();
            }

            return View(service);
        }

        [Authorize(Roles = RoleConstants.Administrator)]
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var form = await serviceService.GetForEditAsync(id);

            if (form == null)
            {
                return NotFound();
            }

            ViewBag.ServiceId = id;

            return View(form);
        }

        [Authorize(Roles = RoleConstants.Administrator)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            [FromRoute] int id,
            ServiceCreateViewModel form)
        {
            ViewBag.ServiceId = id;

            if (!ModelState.IsValid)
            {
                await PrepareInvalidFormAsync(form);

                return View(form);
            }

            var result = await serviceService.EditAsync(id, form);

            if (result == ServiceSaveResult.NotFound)
            {
                return NotFound();
            }

            if (result == ServiceSaveResult.Success)
            {
                return RedirectToAction(nameof(Index));
            }

            AddSaveErrors(result);

            await PrepareInvalidFormAsync(form);

            return View(form);
        }

        [Authorize(Roles = RoleConstants.Administrator)]
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var service = await serviceService.GetByIdAsync(id);

            if (service == null)
            {
                return NotFound();
            }

            return View(service);
        }

        [Authorize(Roles = RoleConstants.Administrator)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var result = await serviceService.DeleteAsync(id);

            if (result == ServiceDeleteResult.NotFound)
            {
                return NotFound();
            }

            if (result == ServiceDeleteResult.Deactivated)
            {
                TempData["Message"] =
                    "The service is used in existing orders and was deactivated.";
            }

            return RedirectToAction(nameof(Index));
        }

        private void AddSaveErrors(ServiceSaveResult result)
        {
            switch (result)
            {
                case ServiceSaveResult.InvalidPrices:

                    ModelState.AddModelError(
                        string.Empty,
                        "Enter one valid price for every vehicle category.");
                    break;

                case ServiceSaveResult.InvalidServiceType:

                    ModelState.AddModelError(
                        nameof(ServiceCreateViewModel.ServiceType),
                        "Invalid service type.");
                    break;

                default:

                    ModelState.AddModelError(
                        string.Empty,
                        "An unexpected error occurred.");
                    break;
            }
        }

        private async Task PrepareInvalidFormAsync(
            ServiceCreateViewModel form)
        {
            bool sameCategories =
                await serviceService.PrepareFormAsync(form);

            if (!sameCategories)
            {
                var keys = ModelState.Keys
                    .Where(k => k.StartsWith(
                        nameof(ServiceCreateViewModel.ServicePrices),
                        StringComparison.OrdinalIgnoreCase))
                    .ToList();

                foreach (var key in keys)
                {
                    ModelState.Remove(key);
                }

                ModelState.AddModelError(
                    string.Empty,
                    "Check the prices for all vehicle categories.");
            }
        }
    }
}