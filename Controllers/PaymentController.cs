using AIProjectsFreelancingPlatform.Data;
using AIProjectsFreelancingPlatform.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AIProjectsFreelancingPlatform.Controllers
{
    public class PaymentController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PaymentController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {

            var payments = await _context.Payments
                .Include(p => p.Milestone)
                .ToListAsync();

            return View(payments);
        }
        [HttpGet]
        public async Task<IActionResult> Create(int milestoneId)
        {
            var milestone = await _context.Milestones
                .FirstOrDefaultAsync(m => m.MilestoneId == milestoneId);

            if (milestone == null)
            {
                return NotFound();
            }

            var existingPayment = await _context.Payments
    .FirstOrDefaultAsync(p => p.MilestoneId == milestoneId);

            if (existingPayment != null)
            {
                return Content("A payment already exists for this milestone.");
            }

            var payment = new Payment
            {
                MilestoneId = milestone.MilestoneId,
                Amount = milestone.Amount,
                PaymentStatus = "Pending"
            };
            return View(payment);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Payment payment)
        {
            var milestone = await _context.Milestones
                .FirstOrDefaultAsync(m => m.MilestoneId == payment.MilestoneId);

            if (milestone == null)
            {
                return NotFound();
            }
            var existingPayment = await _context.Payments
    .AnyAsync(p => p.MilestoneId == payment.MilestoneId);

            if (existingPayment)
            {
                return Content("A payment already exists for this milestone.");
            }
            payment.Amount = milestone.Amount;
            payment.PaymentStatus = "Pending";
            payment.PaymentDate = DateTime.Now;

            _context.Payments.Add(payment);

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}