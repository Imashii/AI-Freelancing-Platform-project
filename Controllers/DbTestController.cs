using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AIProjectsFreelancingPlatform.Data;

namespace AIProjectsFreelancingPlatform.Controllers
{
    public class DbTestController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DbTestController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var count = await _context.Categories
                    .AsNoTracking()
                    .CountAsync();

                return Content(
                    $"Database Connected Successfully! Categories: {count}"
                );
            }
            catch (Exception ex)
            {
                return Content($"Database Connection Failed: {ex.Message}");
            }
        }
    }
}
