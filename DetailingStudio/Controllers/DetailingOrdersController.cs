using DetailingStudio.Models.ViewModels;
using DetailingStudio.Services.Core.Interfaces;
using DetailingStudio.Web.ViewModels.Orders;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DetailingStudio.Controllers
{

    [Authorize]
    public class DetailingOrdersController : Controller
    {
        private readonly IDetailingOrderService orderService;

        public DetailingOrdersController(
            IDetailingOrderService orderService)
        {
            this.orderService = orderService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string? searchTerm, string? status, int currentPage = 1)
        {
            OrderQueryModel model = await orderService.GetPagedAsync(searchTerm, status, currentPage);

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadCreateFormData();

            return View(new DetailingOrderCreateViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            DetailingOrderCreateViewModel form)
        {
            if (!ModelState.IsValid)
            {
                await LoadCreateFormData();

                return View(form);
            }

            var result = await orderService.CreateAsync(form);

            if (result.Succeeded)
            {
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError(
                result.Field ?? string.Empty,
                result.Message ?? "An unexpected error occurred.");

            await LoadCreateFormData();

            return View(form);
        }

        public async Task<IActionResult> Details(int id)
        {
            var order = await orderService.GetByIdAsync(id);

            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var form = await orderService.GetForEditAsync(id);

            if (form == null)
            {
                return NotFound();
            }

            return View(form);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            [FromRoute] int id,
            OrderEditFormModel form)
        {
            if (id != form.Id)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return View(form);
            }

            var result = await orderService.EditAsync(id, form);

            if (result.NotFound)
            {
                return NotFound();
            }

            if (result.Succeeded)
            {
                return RedirectToAction(
                    nameof(Details), new { id });
            }

            ModelState.AddModelError(
                result.Field ?? string.Empty,
                result.Message ?? "An unexpected error occurred.");

            return View(form);
        }

        private async Task LoadCreateFormData()
        {
            var data = await orderService.GetCreateDataAsync();

            ViewBag.Vehicles = data.Vehicles;
            ViewBag.VehicleCategories = data.Categories;
            ViewBag.Services = data.ServicesList;
            ViewBag.Customers = data.Customers;
        }
    }
}