using AIProjectsFreelancingPlatform.Data;
using AIProjectsFreelancingPlatform.Models;
using AIProjectsFreelancingPlatform.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace AIProjectsFreelancingPlatform.Controllers
{
    [Authorize(Roles = "Freelancer")]
    public class FreelancerController : Controller
    {
        private readonly ApplicationDbContext _context;

        public FreelancerController(ApplicationDbContext context)
        {
            _context = context;
        }

        // =====================================
        // FREELANCER DASHBOARD
        // =====================================

        public IActionResult Index()
        {
            return View();
        }

        // =====================================
        // EDIT FREELANCER PROFILE - GET
        // =====================================

        public async Task<IActionResult> EditProfile()
        {
            var userIdValue = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(userIdValue, out int userId))
                return Challenge();

            var freelancer = await _context.Freelancers
                .Include(f => f.User)
                .Include(f => f.Skills)
                .FirstOrDefaultAsync(f => f.UserId == userId);

            if (freelancer == null)
                return NotFound();

            var portfolio = await _context.Portfolios
                .FirstOrDefaultAsync(p => p.UserId == userId);

            var model = new FreelancerProfileViewModel
            {
                FirstName = freelancer.User.FirstName,
                LastName = freelancer.User.LastName,
                Email = freelancer.User.Email,
                PhoneNumber = freelancer.User.PhoneNumber,
                ProfessionalTitle = freelancer.ProfessionalTitle,
                Biography = freelancer.Biography,
                ExperienceLevel = freelancer.ExperienceLevel,
                HourlyRate = freelancer.HourlyRate,
                Location = freelancer.Location,

                Skills = string.Join(", ", freelancer.Skills.Select(s => s.SkillName)),
                PortfolioUrl = portfolio?.FileUrl
            };

            return View(model);
        }

        // =====================================
        // EDIT FREELANCER PROFILE - POST
        // =====================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditProfile(FreelancerProfileViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var userIdValue = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(userIdValue, out int userId))
                return Challenge();

            var freelancer = await _context.Freelancers
                .Include(f => f.User)
                .Include(f => f.Skills)
                .FirstOrDefaultAsync(f => f.UserId == userId);

            if (freelancer == null)
                return NotFound();

            // Update User details
            freelancer.User.FirstName = model.FirstName;
            freelancer.User.LastName = model.LastName;
            freelancer.User.Email = model.Email;
            freelancer.User.PhoneNumber = model.PhoneNumber;

            // Update Freelancer details
            freelancer.ProfessionalTitle = model.ProfessionalTitle;
            freelancer.Biography = model.Biography;
            freelancer.ExperienceLevel = model.ExperienceLevel;
            freelancer.HourlyRate = model.HourlyRate;
            freelancer.Location = model.Location;

            // Update Skills
            freelancer.Skills.Clear();

            if (!string.IsNullOrWhiteSpace(model.Skills))
            {
                var skillNames = model.Skills
                    .Split(',', StringSplitOptions.RemoveEmptyEntries)
                    .Select(s => s.Trim())
                    .Where(s => !string.IsNullOrWhiteSpace(s))
                    .Distinct(StringComparer.OrdinalIgnoreCase);

                foreach (var skillName in skillNames)
                {
                    var skill = await _context.Skills
                        .FirstOrDefaultAsync(s => s.SkillName == skillName);

                    if (skill == null)
                    {
                        skill = new Skill
                        {
                            SkillName = skillName
                        };

                        _context.Skills.Add(skill);
                    }

                    freelancer.Skills.Add(skill);
                }
            }

            // Update Portfolio URL
            var portfolio = await _context.Portfolios
                .FirstOrDefaultAsync(p => p.UserId == userId);

            if (!string.IsNullOrWhiteSpace(model.PortfolioUrl))
            {
                if (portfolio == null)
                {
                    portfolio = new Portfolio
                    {
                        UserId = userId,
                        Title = "My Portfolio",
                        FileUrl = model.PortfolioUrl,
                        CreatedAt = DateTime.Now
                    };

                    _context.Portfolios.Add(portfolio);
                }
                else
                {
                    portfolio.FileUrl = model.PortfolioUrl;
                }
            }
            else if (portfolio != null)
            {
                _context.Portfolios.Remove(portfolio);
            }

            await _context.SaveChangesAsync();

            TempData["Success"] = "Profile updated successfully!";

            return RedirectToAction("EditProfile");
        }

        // =====================================
        // MY PROPOSALS
        // =====================================

        public async Task<IActionResult> MyProposals()
        {
            var userIdValue = User.FindFirst(
                ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(userIdValue, out int freelancerId))
            {
                return Challenge();
            }

            var proposals = await _context.Proposals

                .Include(p => p.Project)
                    .ThenInclude(p => p.Category)

                .Include(p => p.Contract)
                    .ThenInclude(c => c.Milestones)

                .Where(p => p.FreelancerId == freelancerId)

                .AsNoTracking()

                .OrderByDescending(p => p.SubmittedAt)

                .ToListAsync();

            return View(
                "~/Views/Freelancer/MyProposals.cshtml",
                proposals
            );
        }

        // =====================================
        // UPDATE MILESTONE STATUS
        // =====================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateMilestoneStatus(int milestoneId, string status)
        {
            var userIdValue = User.FindFirst(
                ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(userIdValue, out int freelancerId))
            {
                return Challenge();
            }

            var milestone = await _context.Milestones
                .Include(m => m.Contract)
                    .ThenInclude(c => c.Proposal)
                .FirstOrDefaultAsync(m => m.MilestoneId == milestoneId);

            if (milestone == null ||
                milestone.Contract.Proposal.FreelancerId != freelancerId)
            {
                return NotFound();
            }

            if (status != "Pending" &&
                status != "In Progress" &&
                status != "Completed")
            {
                return BadRequest();
            }

            milestone.Status = status;

            await _context.SaveChangesAsync();

            return RedirectToAction("MyProposals");
        }
    }
}