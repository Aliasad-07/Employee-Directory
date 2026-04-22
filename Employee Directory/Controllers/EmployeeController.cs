using EmployeeDirectory.Data;
using EmployeeDirectory.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace EmployeeDirectory.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly AppDbContext _context;

        public EmployeeController(AppDbContext context)
        {
            _context = context;
        }

        // LIST + FILTER
        public async Task<IActionResult> Index(string department)
        {
            var employees = _context.Employees.AsQueryable();

            if (!string.IsNullOrWhiteSpace(department))
            {
                employees = employees.Where(e =>
                    EF.Functions.Like(e.Department, department));
            }

            var result = await employees.ToListAsync();

            return View(result);
        }

        // DETAILS
        public async Task<IActionResult> Details(int id)
        {
            var employee = await _context.Employees
                .FirstOrDefaultAsync(e => e.Id == id);

            if (employee == null)
                return NotFound();

            return View(employee);
        }

        // CREATE (GET)
        public IActionResult Create()
        {
            return View();
        }

        // CREATE (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Employee emp)
        {
            if (ModelState.IsValid)
            {
                await _context.Employees.AddAsync(emp);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(emp);
        }
    }
}