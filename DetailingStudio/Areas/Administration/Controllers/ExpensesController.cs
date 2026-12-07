using DetailingStudio.Services.Core;
using DetailingStudio.Services.Core.Interfaces;
using DetailingStudio.Web.ViewModels.Expenses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DetailingStudio.Areas.Administration.Controllers
{
    
    public class ExpensesController : AdminBaseController
    {
        private readonly IExpenseService expenseService;

        public ExpensesController(IExpenseService expenseService)
        {
            this.expenseService = expenseService;
        }

        public async Task<IActionResult> Index()
        {
            return View(await expenseService.GetAllAsync());
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadCategoriesAsync();

            return View(new ExpenseFormModel());
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ExpenseFormModel form)
        {
            if (!ModelState.IsValid)
            {
                await LoadCategoriesAsync();
                return View(form);
            }

            var result = await expenseService.CreateAsync(form);

            if (result == ExpenseSaveResult.Success)
            {
                return RedirectToAction(nameof(Index));
            }

            AddSaveErrors(result);

            await LoadCategoriesAsync();

            return View(form);
        }


        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var expense = await expenseService.GetByIdAsync(id);

            if (expense == null)
            {
                return NotFound();
            }

            return View(expense);
        }


        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var expense = await expenseService.GetForEditAsync(id);

            if (expense == null)
            {
                return NotFound();
            }

            await LoadCategoriesAsync();

            return View(expense);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            [FromRoute] int id, ExpenseFormModel form)
        {
            if (id != form.Id)
            {
                return BadRequest();
            }



            if (!ModelState.IsValid)
            {
                await LoadCategoriesAsync();
                return View(form);
            }


            var result = await expenseService.EditAsync(id, form);

            if (result == ExpenseSaveResult.NotFound)
            {
                return NotFound();
            }

            if (result == ExpenseSaveResult.Success)
            {
                return RedirectToAction(nameof(Index));
            }

            AddSaveErrors(result);

            await LoadCategoriesAsync();

            return View(form);
        }



        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var expense = await expenseService.GetByIdAsync(id);

            if (expense == null)
            {
                return NotFound();
            }

            return View(expense);
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            bool isDeleted = await expenseService.DeleteAsync(id);


            if (!isDeleted)
            {
                return NotFound();
            }

            return RedirectToAction(nameof(Index));
        }


        private async Task LoadCategoriesAsync()
        {
            ViewBag.ExpenseCategories =
                await expenseService.GetCategoriesAsync();

        }

        private void AddSaveErrors(ExpenseSaveResult result)
        {
            switch (result)
            {
                case ExpenseSaveResult.InvalidCategory:
                    ModelState.AddModelError(
                        nameof(ExpenseFormModel.ExpenseCategoryId),
                        "The selected category does not exist.");
                    break;


                case ExpenseSaveResult.InvalidAmount:
                    ModelState.AddModelError(
                        nameof(ExpenseFormModel.Amount),
                        "Enter a valid expense amount.");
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