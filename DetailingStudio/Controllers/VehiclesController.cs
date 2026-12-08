using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using DetailingStudio.Services.Core;
using DetailingStudio.Services.Core.Interfaces;
using DetailingStudio.Web.ViewModels.Vehicles;
using Microsoft.AspNetCore.Authorization;
using DetailingStudio.GCommon;

namespace DetailingStudio.Controllers
{
    [Authorize]
    public class VehiclesController : Controller
    {
        private readonly IVehicleService vehicleService;
        private readonly ICustomerService customerService;

        public VehiclesController(
            IVehicleService vehicleService,
            ICustomerService customerService)
        {
            this.vehicleService = vehicleService;
            this.customerService = customerService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string? searchTerm, int currentPage = 1)
        {
            VehicleQueryModel model = await vehicleService.GetPagedAsync(searchTerm, currentPage);

            return View(model);
        }

        public async Task<IActionResult> Details(int id)
        {
            var vehicle = await vehicleService.GetByIdAsync(id);

            if (vehicle == null)
            {
                return NotFound();
            }

            return View(vehicle);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadVehicleFormData();

            return View(new VehicleFormModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(VehicleFormModel form)
        {
            if (!ModelState.IsValid)
            {
                await LoadVehicleFormData();

                return View(form);
            }

            var result = await vehicleService.CreateAsync(form);

            if (result == VehicleSaveResult.Success)
            {
                return RedirectToAction(nameof(Index));
            }

            AddSaveErrors(result);

            await LoadVehicleFormData();

            return View(form);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var vehicle = await vehicleService.GetForEditAsync(id);

            if (vehicle == null)
            {
                return NotFound();
            }

            await LoadVehicleFormData();

            return View(vehicle);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
    [FromRoute] int id,
    VehicleFormModel form)
        {
            if (id != form.Id)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                await LoadVehicleFormData();

                return View(form);
            }

            var result = await vehicleService.EditAsync(id, form);

            if (result == VehicleSaveResult.NotFound)
            {
                return NotFound();
            }

            if (result == VehicleSaveResult.Success)
            {
                return RedirectToAction(nameof(Index));
            }

            AddSaveErrors(result);

            await LoadVehicleFormData();

            return View(form);
        }

        [Authorize(Roles = RoleConstants.Administrator)]
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var vehicle = await vehicleService.GetByIdAsync(id);

            if (vehicle == null)
            {
                return NotFound();
            }

            return View(vehicle);
        }

        [Authorize(Roles = RoleConstants.Administrator)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var result = await vehicleService.DeleteAsync(id);

            if (result == VehicleDeleteResult.NotFound)
            {
                return NotFound();
            }

            if (result == VehicleDeleteResult.HasOrders)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "This vehicle cannot be deleted because it has detailing orders.");

                var vehicle = await vehicleService.GetByIdAsync(id);

                if (vehicle == null)
                {
                    return NotFound();
                }

                return View("Delete", vehicle);
            }

            return RedirectToAction(nameof(Index));
        }

        private async Task LoadVehicleFormData()
        {
            var customers = await customerService.GetAllAsync();

            ViewBag.Customers = customers;

            ViewBag.CustomerOptions = customers
                .Select(c => new SelectListItem
                {
                    Value = c.Id.ToString(),
                    Text = $"{c.FirstName} {c.LastName} - {c.PhoneNumber}"
                })
                .ToList();

            var categories = await vehicleService.GetCategoriesAsync();

            ViewBag.VehicleCategories = new SelectList(
                categories,
                "Id",
                "Name");
        }

        private void AddSaveErrors(VehicleSaveResult result)
        {
            switch (result)
            {
                case VehicleSaveResult.InvalidCustomer:
                    ModelState.AddModelError(
                        nameof(VehicleFormModel.CustomerId),
                        "The selected customer does not exist.");
                    break;

                case VehicleSaveResult.InvalidCategory:
                    ModelState.AddModelError(
                        nameof(VehicleFormModel.VehicleCategoryId),
                        "The selected category does not exist.");
                    break;

                case VehicleSaveResult.InvalidOwnerInput:
                    ModelState.AddModelError(
                        nameof(VehicleFormModel.OwnerInput),
                        "Enter the customer as: FirstName LastName PhoneNumber");
                    break;

                default:
                    ModelState.AddModelError(
                        string.Empty,
                        "An unexpected error occurred.");
                    break;
            }
        }
    }
}