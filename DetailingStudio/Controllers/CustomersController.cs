using Microsoft.AspNetCore.Mvc;
using DetailingStudio.Web.ViewModels.Customers;
using DetailingStudio.Services.Core;
using DetailingStudio.Services.Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using DetailingStudio.GCommon;

namespace DetailingStudio.Controllers
{
    [Authorize]
    public class CustomersController : Controller
    {
        private readonly ICustomerService customerService;
        public CustomersController(ICustomerService customerService)
        {
            this.customerService = customerService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string? searchTerm, int currentPage = 1)
        {
            CustomerQueryModel model = await customerService.GetPagedAsync(searchTerm, currentPage);
            return View(model);
        }

        public async Task<IActionResult> Details(int id)
        {
            CustomerViewModel? customer = await customerService.GetByIdAsync(id);

            if (customer == null)
            {
                return NotFound();
            }

            return View(customer);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CustomerFormModel customer)
        {
            if (!ModelState.IsValid)
            {
                return View(customer);
            }

            await customerService.CreateAsync(customer);

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            CustomerFormModel? customer = await customerService.GetForEditAsync(id);

            if (customer == null)
            {
                return NotFound();
            }

            return View(customer);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute] int id, CustomerFormModel customer)
        {
            if (id != customer.Id)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(customer);
            }

            bool isEdited = await customerService.EditAsync(id, customer);

            if (!isEdited)
            {
                return NotFound();
            }


            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = RoleConstants.Administrator)]
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            CustomerViewModel? customer = await customerService.GetByIdAsync(id);

            if (customer == null)
            {
                return NotFound();
            }

            return View(customer);
        }

        [Authorize(Roles = RoleConstants.Administrator)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            CustomerDeleteResult result = await customerService.DeleteAsync(id);

            if (result == CustomerDeleteResult.NotFound)
            {
                return NotFound();
            }
            if (result == CustomerDeleteResult.HasVehicles)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "This customer cannot be deleted because they have registered vehicles.");

                var customer =
                    await customerService.GetByIdAsync(id);

                if (customer == null)
                {
                    return NotFound();
                }

                return View("Delete", customer);
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
