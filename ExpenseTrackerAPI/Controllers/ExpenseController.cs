using ExpenseTrackerAPI.DATA;
using ExpenseTrackerAPI.DTOs;
using ExpenseTrackerAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace ExpenseTrackerAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ExpenseController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ExpenseController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> CreateExpense(ExpenseCreateDto dto)
        {
            var userId = int.Parse(
                User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            // Use userId here

            var expense = new Expense
            {
                Amount = dto.Amount,
                Category = dto.Category,
                Notes = dto.Notes,
                Date = dto.Date,
                UserId = userId
            };

            _context.Expenses.Add(expense);
            await _context.SaveChangesAsync();

            return Ok(expense);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetExpense(int id)
        {
            var userId = int.Parse(
                User.FindFirst(
                    System.Security.Claims.ClaimTypes.NameIdentifier)!
                    .Value);

            var expense = await _context.Expenses
                .FirstOrDefaultAsync(x =>
                    x.Id == id &&
                    x.UserId == userId);

            if (expense == null)
                return NotFound();

            return Ok(expense);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateExpense(
    int id,
    ExpenseUpdateDto dto)
        {
            var userId = int.Parse(
                User.FindFirst(
                    System.Security.Claims.ClaimTypes.NameIdentifier)!
                    .Value);

            var expense = await _context.Expenses
                .FirstOrDefaultAsync(x =>
                    x.Id == id &&
                    x.UserId == userId);

            if (expense == null)
                return NotFound();

            expense.Amount = dto.Amount;
            expense.Category = dto.Category;
            expense.Notes = dto.Notes;
            expense.Date = dto.Date;

            await _context.SaveChangesAsync();

            return Ok(expense);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteExpense(int id)
        {
            var userId = int.Parse(
                User.FindFirst(
                    System.Security.Claims.ClaimTypes.NameIdentifier)!
                    .Value);

            var expense = await _context.Expenses
                .FirstOrDefaultAsync(x =>
                    x.Id == id &&
                    x.UserId == userId);

            if (expense == null)
                return NotFound();

            _context.Expenses.Remove(expense);

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpGet("summary")]
        public async Task<IActionResult> GetSummary(int month, int year)
        {
            var userId = int.Parse(
                User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            var summary = await _context.Expenses
                .Where(x =>
                    x.UserId == userId &&
                    x.Date.Month == month &&
                    x.Date.Year == year)
                .GroupBy(x => x.Category)
                .Select(g => new
                {
                    Category = g.Key,
                    Total = g.Sum(x => x.Amount)
                })
                .ToListAsync();

            return Ok(summary);
        }

        [HttpGet]
        public async Task<IActionResult> GetMyExpenses(
    int page = 1,
    int pageSize = 10)
        {
            var userId = int.Parse(
                User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            var expenses = await _context.Expenses
                .Where(x => x.UserId == userId)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return Ok(expenses);
        }

        [HttpGet("search")]
        public async Task<IActionResult> Search(string category)
        {
            var userId = int.Parse(
                User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            var expenses = await _context.Expenses
                .Where(x =>
                    x.UserId == userId &&
                    x.Category == category)
                .ToListAsync();

            return Ok(expenses);
        }
    }
}
