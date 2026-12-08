using AIProjectsFreelancingPlatform.Data;
using AIProjectsFreelancingPlatform.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AIProjectsFreelancingPlatform.Controllers
{
    public class ReviewController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReviewController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var reviews = await _context.Reviews
                .Include(r => r.Contract)
                .ToListAsync();

            return View(reviews);
        }
    }
}
