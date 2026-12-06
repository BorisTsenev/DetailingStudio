
using DetailingStudio.Data.Common.Interfaces;
using DetailingStudio.Data.Models;
using DetailingStudio.Services.Core.Interfaces;
using DetailingStudio.Web.ViewModels.Expenses;
using Microsoft.EntityFrameworkCore;

namespace DetailingStudio.Services.Core
{
    public class ExpenseService : IExpenseService
    {
        private readonly IRepository<Expense> expenseRepository;
        private readonly IRepository<ExpenseCategory> categoryRepository;

        public ExpenseService(
            IRepository<Expense> expenseRepository,
            IRepository<ExpenseCategory> categoryRepository)
        {
            this.expenseRepository = expenseRepository;
            this.categoryRepository = categoryRepository;
        }


        public async Task<IEnumerable<ExpenseViewModel>> GetAllAsync()
        {
            return await GetExpenseQuery()
                .OrderByDescending(e
                => e.ExpenseDate)
                .ToListAsync();
        }

        public async Task<ExpenseViewModel?> GetByIdAsync(int id)
        {
            return await GetExpenseQuery()
                .FirstOrDefaultAsync(e => e.Id == id);
        }



        public async Task<ExpenseFormModel?> GetForEditAsync(int id)
        {
            return await expenseRepository.GetAllAsNoTracking()
                .Where(e => e.Id == id)
                .Select(e => new ExpenseFormModel
                {
                    Id = e.Id,
                    Description = e.Description,
                    Amount = e.Amount,
                    ExpenseDate = e.ExpenseDate,
                    ExpenseCategoryId = e.ExpenseCategoryId,
                    Notes = e.Notes
                })
                .FirstOrDefaultAsync();

        }

        public async Task<ExpenseSaveResult> CreateAsync(
            ExpenseFormModel form)
        {
            if (!IsAmountValid(form.Amount))
            {
                return ExpenseSaveResult.InvalidAmount;
            }



            if (!await CategoryExistsAsync(form.ExpenseCategoryId))
            {
                return ExpenseSaveResult.InvalidCategory;
            }

            Expense expense = new Expense
            {
                Description = form.Description,
                Amount = form.Amount,
                ExpenseDate = form.ExpenseDate,
                ExpenseCategoryId = form.ExpenseCategoryId,
                Notes = form.Notes,
                CreatedOn = DateTime.Now
            };

            await expenseRepository.AddAsync(expense);
            await expenseRepository.SaveChangesAsync();


            return ExpenseSaveResult.Success;
        }

        public async Task<ExpenseSaveResult> EditAsync(
            int id, ExpenseFormModel form)
        {
            Expense? expense =
                await expenseRepository.GetByIdAsync(id);

            if (expense == null)
            {
                return ExpenseSaveResult.NotFound;
            }

            if (!IsAmountValid(form.Amount))
            {
                return ExpenseSaveResult.InvalidAmount;
            }

            if (!await CategoryExistsAsync(form.ExpenseCategoryId))
            {
                return ExpenseSaveResult.InvalidCategory;
            }


            expense.Description = form.Description;
            expense.Amount = form.Amount;
            expense.ExpenseDate = form.ExpenseDate;
            expense.ExpenseCategoryId = form.ExpenseCategoryId;
            expense.Notes = form.Notes;

            await expenseRepository.SaveChangesAsync();

            return ExpenseSaveResult.Success;
        }


        public async Task<bool> DeleteAsync(int id)
        {
            Expense? expense =
                await expenseRepository.GetByIdAsync(id);

            if (expense == null)
            {
                return false;
            }

            expenseRepository.Delete(expense);

            await expenseRepository.SaveChangesAsync();

            return true;
        }




        public async Task<IEnumerable<ExpenseCategoryViewModel>>
            GetCategoriesAsync()
        {
            return await categoryRepository.GetAllAsNoTracking()
                .OrderBy(c => c.Name)
                .Select(c => new ExpenseCategoryViewModel
                {
                    Id = c.Id,
                    Name = c.Name
                })
                .ToListAsync();
        }


        private IQueryable<ExpenseViewModel> GetExpenseQuery()
        {
            return expenseRepository.GetAllAsNoTracking()
                .Select(e => new ExpenseViewModel
                {
                    Id = e.Id,
                    Description = e.Description,
                    Amount = e.Amount,
                    ExpenseDate = e.ExpenseDate,
                    ExpenseCategoryName = e.ExpenseCategory.Name,
                    Notes = e.Notes,
                    CreatedOn = e.CreatedOn
                });
        }



        private async Task<bool> CategoryExistsAsync(int id)
        {
            return await categoryRepository.GetAllAsNoTracking()
                .AnyAsync(c => c.Id == id);
        }


        private static bool IsAmountValid(decimal amount)
        {
            return amount >= 0.01m
                && amount <= 99999999.99m
                && decimal.Round(amount, 2) == amount;
        }



    }
}