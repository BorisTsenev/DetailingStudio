using DetailingStudio.Data;
using DetailingStudio.Data.Common.Interfaces;
using DetailingStudio.Data.Models;
using DetailingStudio.Data.Repositories;
using DetailingStudio.Services.Core;
using DetailingStudio.Services.Core.Interfaces;
using DetailingStudio.Services.Tests.Helpers;
using DetailingStudio.Web.ViewModels.Expenses;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace DetailingStudio.Services.Tests
{
    [TestFixture]
    public class ExpenseServiceTests
    {

        private DetailingStudioDbContext context = null!;
        private IExpenseService service = null!;


        [SetUp]
        public async Task SetUp()
        {
            context = TestDb.CreateContext();

            IRepository<Expense> expenseRepository = new Repository<Expense>(context);

            IRepository<ExpenseCategory> categoryRepository = new Repository<ExpenseCategory>(context);

            service = new ExpenseService(expenseRepository, categoryRepository);

            Expense firstExpense = new Expense
            {
                Id = 1,
                Description = "Polishing compounds",
                Amount = 100.00m,
                ExpenseDate = new DateTime(2026, 12, 1),
                ExpenseCategoryId = 1,
                Notes = "Consumables"
            };

            Expense secondExpense = new Expense
            {
                Id = 2,
                Description = "Garage rent",
                Amount = 180m,
                ExpenseDate = new DateTime(2026, 12, 5),
                ExpenseCategoryId = 2
            };

            await context.Expenses.AddRangeAsync(firstExpense, secondExpense);
            await context.SaveChangesAsync();
        }

        [TearDown]
        public void TearDown()
        {
            context.Database.EnsureDeleted();
            context.Dispose();
        }

        // Test for getting expenses
        [Test]
        public async Task GetAllAsync_ShouldReturnExpensesOrderedByDate()
        {
            IEnumerable<ExpenseViewModel> expenses = await service.GetAllAsync();

            Assert.That(expenses.Count(), Is.EqualTo(2));

            Assert.That(expenses.First().Id, Is.EqualTo(2));

            Assert.That(expenses.Last().Id, Is.EqualTo(1));

        }

        // Test for getting existing expense by ID

        [Test]
        public async Task GetByIdAsync_WithExistingId_ShouldReturnExpense()
        {
            ExpenseViewModel? expense =
                await service.GetByIdAsync(1);

            Assert.That(expense, Is.Not.Null);
            Assert.That(expense!.Id, Is.EqualTo(1));

            Assert.That(expense.Description,
                Is.EqualTo("Polishing compounds"));

            Assert.That(expense.Amount, Is.EqualTo(100m));

            Assert.That(expense.ExpenseCategoryName,
                Is.EqualTo("Consumables"));

            Assert.That(expense.Notes, Is.EqualTo("Consumables"));
        }

        // Test for getting non-existing expense by ID
        [Test]
        public async Task GetByIdAsync_WithInvalidId_ShouldReturnNull()
        {
            ExpenseViewModel? expense =
                await service.GetByIdAsync(999);

            Assert.That(expense, Is.Null);
        }

        // Test for getting the expenes for edit

        [Test]
        public async Task GetForEditAsync_ShouldReturnCorrectModel()
        {
            ExpenseFormModel? model =
                await service.GetForEditAsync(1);

            Assert.That(model, Is.Not.Null);
            Assert.That(model!.Id, Is.EqualTo(1));

            Assert.That(model.Description,
                Is.EqualTo("Polishing compounds"));

            Assert.That(model.Amount, Is.EqualTo(100m));
            Assert.That(model.ExpenseCategoryId, Is.EqualTo(1));

            Assert.That(model.ExpenseDate,
                Is.EqualTo(new DateTime(2026, 12, 1)));

            Assert.That(model.Notes, Is.EqualTo("Consumables"));
        }

        // Test for editing a non existing expense

        [Test]
        public async Task GetForEditAsync_WithInvalidId_ShouldReturnNull()
        {
            ExpenseFormModel? model =
                await service.GetForEditAsync(999);

            Assert.That(model, Is.Null);
        }

        // Creating successful test

        [TestCase("0.01")]
        [TestCase("250.50")]
        [TestCase("99999999.99")]
        public async Task CreateAsync_WithValidAmount_ShouldCreateExpense(
    string amountValue)
        {
            // Arrange
            decimal amount = decimal.Parse(
                amountValue, CultureInfo.InvariantCulture);

            ExpenseFormModel model = new ExpenseFormModel
            {
                Description = "New equipment",
                Amount = amount,
                ExpenseDate = new DateTime(2026, 12, 6),
                ExpenseCategoryId = 4,
                Notes = "Test expense"
            };

            // Act
            ExpenseSaveResult result =
                await service.CreateAsync(model);

            // Assert
            Assert.That(result,
                Is.EqualTo(ExpenseSaveResult.Success));

            Expense? expense = await context.Expenses
                .AsNoTracking()
                .FirstOrDefaultAsync(e =>
                    e.Description == "New equipment");

            Assert.That(expense, Is.Not.Null);
            Assert.That(expense!.Amount, Is.EqualTo(amount));
            Assert.That(expense.ExpenseCategoryId, Is.EqualTo(4));
            Assert.That(expense.ExpenseDate, Is.EqualTo(model.ExpenseDate));
            Assert.That(expense.Notes, Is.EqualTo("Test expense"));

            Assert.That(await context.Expenses.CountAsync(),
                Is.EqualTo(3));
        }

        // Test for creating an expense with invalid amount
        [TestCase("-100")]
        [TestCase("0")]
        [TestCase("12.345")]
        [TestCase("100000000")]
        public async Task CreateAsync_WithInvalidAmount_ShouldReturnInvalidAmount(
    string amountValue)
        {
            // Arrange
            decimal amount = decimal.Parse(
                amountValue, CultureInfo.InvariantCulture);

            ExpenseFormModel model = new ExpenseFormModel
            {
                Description = "Invalid expense",
                Amount = amount,
                ExpenseCategoryId = 1,
                ExpenseDate = DateTime.Today
            };

            // Act
            ExpenseSaveResult result =
                await service.CreateAsync(model);

            // Assert
            Assert.That(result,
                Is.EqualTo(ExpenseSaveResult.InvalidAmount));

            Assert.That(await context.Expenses.CountAsync(),
                Is.EqualTo(2));
        }

        // Test for creating an expense with invalid category
        [Test]
        public async Task CreateAsync_WithInvalidCategory_ShouldReturnInvalidCategory()
        {
            ExpenseFormModel model = new ExpenseFormModel
            {
                Description = "Test expense",
                Amount = 100m,
                ExpenseCategoryId = 999,
                ExpenseDate = DateTime.Today
            };

            ExpenseSaveResult result =
                await service.CreateAsync(model);

            Assert.That(result,
                Is.EqualTo(ExpenseSaveResult.InvalidCategory));

            Assert.That(await context.Expenses.CountAsync(),
                Is.EqualTo(2));
        }

        // Test for successful edit
        [Test]
        public async Task EditAsync_ShouldUpdateExpense()
        {
            ExpenseFormModel model = new ExpenseFormModel
            {
                Description = "Updated equipment",
                Amount = 350m,
                ExpenseCategoryId = 4,
                ExpenseDate = new DateTime(2026, 12, 7),
                Notes = "Updated notes"
            };

            ExpenseSaveResult result =
                await service.EditAsync(1, model);

            Expense expense = await context.Expenses
                .AsNoTracking()
                .SingleAsync(e => e.Id == 1);

            Assert.That(result,
                Is.EqualTo(ExpenseSaveResult.Success));

            Assert.That(expense.Description,
                Is.EqualTo("Updated equipment"));

            Assert.That(expense.Amount, Is.EqualTo(350m));
            Assert.That(expense.ExpenseCategoryId, Is.EqualTo(4));
            Assert.That(expense.ExpenseDate, Is.EqualTo(model.ExpenseDate));
            Assert.That(expense.Notes, Is.EqualTo("Updated notes"));
        }

        //Test for unsuccessful edit with invalid ID
        [Test]
        public async Task EditAsync_WithInvalidId_ShouldReturnNotFound()
        {
            ExpenseFormModel model = new ExpenseFormModel
            {
                Description = "Test expense",
                Amount = 100m,
                ExpenseCategoryId = 1
            };

            ExpenseSaveResult result =
                await service.EditAsync(999, model);

            Assert.That(result,
                Is.EqualTo(ExpenseSaveResult.NotFound));
        }

        // Invalid ammount test
        [Test]
        public async Task EditAsync_WithInvalidAmount_ShouldReturnInvalidAmount()
        {
            ExpenseFormModel model = new ExpenseFormModel
            {
                Description = "Invalid expense",
                Amount = -50m,
                ExpenseCategoryId = 1
            };

            ExpenseSaveResult result =
                await service.EditAsync(1, model);

            Assert.That(result,
                Is.EqualTo(ExpenseSaveResult.InvalidAmount));

            Expense expense = await context.Expenses
                .AsNoTracking()
                .SingleAsync(e => e.Id == 1);

            Assert.That(expense.Amount, Is.EqualTo(100m));

            Assert.That(expense.Description,
                Is.EqualTo("Polishing compounds"));
        }

        //Invalid category test 
        [Test]
        public async Task EditAsync_WithInvalidCategory_ShouldReturnInvalidCategory()
        {
            ExpenseFormModel model = new ExpenseFormModel
            {
                Description = "Invalid category",
                Amount = 200m,
                ExpenseCategoryId = 999
            };

            ExpenseSaveResult result =
                await service.EditAsync(1, model);

            Assert.That(result,
                Is.EqualTo(ExpenseSaveResult.InvalidCategory));

            Expense expense = await context.Expenses
                .AsNoTracking()
                .SingleAsync(e => e.Id == 1);

            Assert.That(expense.ExpenseCategoryId, Is.EqualTo(1));
            Assert.That(expense.Amount, Is.EqualTo(100m));
        }

        // Test for successful deletion
        [Test]
        public async Task DeleteAsync_WithExistingId_ShouldDeleteExpense()
        {
            bool result = await service.DeleteAsync(1);

            Assert.That(result, Is.True);

            Assert.That(
                await context.Expenses.AnyAsync(e => e.Id == 1),
                Is.False);

            Assert.That(await context.Expenses.CountAsync(),
                Is.EqualTo(1));
        }

        // Test for unsuccessful deletion with invalid ID
        [Test]
        public async Task DeleteAsync_WithInvalidId_ShouldReturnFalse()
        {
            bool result = await service.DeleteAsync(999);

            Assert.That(result, Is.False);

            Assert.That(await context.Expenses.CountAsync(),
                Is.EqualTo(2));
        }

        // Getting categories test
        [Test]
        public async Task GetCategoriesAsync_ShouldReturnOrderedCategories()
        {
            IEnumerable<ExpenseCategoryViewModel> categories =
                await service.GetCategoriesAsync();

            Assert.That(categories.Count(), Is.EqualTo(6));

            IEnumerable<string> names =
                categories.Select(c => c.Name);

            string[] expectedNames =
            {
                "Consumables",
                "Equipment",
                "Marketing",
                "Other",
                "Rent",
                "Utilities"
            };

            Assert.That(names, Is.EqualTo(expectedNames));
        }
    }
}
