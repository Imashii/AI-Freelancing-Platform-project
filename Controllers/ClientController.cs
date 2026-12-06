
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using AIProjectsFreelancingPlatform.Data;
using AIProjectsFreelancingPlatform.Models;
using AIProjectsFreelancingPlatform.ViewModels;

namespace AIProjectsFreelancingPlatform.Controllers
{
    [Authorize(Roles = "Client")]
    public class ClientController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ClientController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        // =====================================
        // POST PROJECT
        // =====================================

        [HttpGet]
        public async Task<IActionResult> PostProject()
        {
            await LoadCategories();

            return View("~/Views/Client/PostProject.cshtml");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PostProject(PostProjectViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await LoadCategories();
                return View("~/Views/Client/PostProject.cshtml", model);
            }

            var userIdValue = User.FindFirst(
                ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(userIdValue, out int clientId))
            {
                return Challenge();
            }

            var categoryExists = await _context.Categories
                .AnyAsync(c => c.CategoryId == model.CategoryId);

            if (!categoryExists)
            {
                ModelState.AddModelError(
                    nameof(model.CategoryId),
                    "Please select a valid category."
                );

                await LoadCategories();

                return View("~/Views/Client/PostProject.cshtml", model);
            }

            var project = new Project
            {
                ClientId = clientId,
                CategoryId = model.CategoryId,
                Description = model.Description.Trim(),
                Budget = model.Budget,
                PaymentType = model.PaymentType,
                Deadline = model.Deadline,
                Status = "Open",
                CreatedAt = DateTime.Now
            };

            try
            {
                _context.Projects.Add(project);

                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] =
                    "Your project has been posted successfully!";

                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError(
                    "",
                    "Unable to post your project. Please try again."
                );

                await LoadCategories();

                return View("~/Views/Client/PostProject.cshtml", model);
            }
        }

        private async Task LoadCategories()
        {
            ViewBag.Categories = await _context.Categories
                .AsNoTracking()
                .OrderBy(c => c.CategoryName)
                .ToListAsync();
        }

        // =====================================
        // RECEIVED PROPOSALS
        // =====================================

        public async Task<IActionResult> Proposals()
        {
            var userIdValue = User.FindFirst(
                ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(userIdValue, out int clientId))
            {
                return Challenge();
            }

            var proposals = await _context.Proposals
                .Include(p => p.Project)
                    .ThenInclude(p => p.Category)
                .Include(p => p.Freelancer)
                    .ThenInclude(f => f.User)
                .Where(p => p.Project.ClientId == clientId)
                .AsNoTracking()
                .OrderByDescending(p => p.SubmittedAt)
                .ToListAsync();

            

            return View(
                "~/Views/Client/Proposals.cshtml",
                proposals
            );
        }

        // =====================================
        // MY CONTRACTS
        // =====================================

        public async Task<IActionResult> MyContracts()
        {
            var userIdValue = User.FindFirst(
                ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(userIdValue, out int clientId))
            {
                return Challenge();
            }

            var contracts = await _context.Contracts
                .Include(c => c.Milestones)
                .Include(c => c.Proposal)
                    .ThenInclude(p => p.Project)
                        .ThenInclude(p => p.Category)
                .Include(c => c.Proposal)
                    .ThenInclude(p => p.Freelancer)
                        .ThenInclude(f => f.User)
                .Where(c => c.Proposal.Project.ClientId == clientId)
                .AsNoTracking()
                .OrderByDescending(c => c.StartDate)
                .ToListAsync();

            return View(contracts);
        }

        // =====================================
        // CREATE MILESTONE
        // =====================================

        [HttpGet]
        public async Task<IActionResult> CreateMilestone(int contractId)
        {
            var userIdValue = User.FindFirst(
                ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(userIdValue, out int clientId))
            {
                return Challenge();
            }

            var contract = await _context.Contracts
                .Include(c => c.Proposal)
                    .ThenInclude(p => p.Project)
                .FirstOrDefaultAsync(c =>
                    c.ContractId == contractId &&
                    c.Proposal.Project.ClientId == clientId &&
                    c.Status == "Active");

            if (contract == null)
            {
                return NotFound();
            }

            var model = new Milestone
            {
                ContractId = contract.ContractId
            };

            return View("~/Views/Client/CreateMilestone.cshtml", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateMilestone(
            [Bind("ContractId,Description,Amount,DueDate")]
            Milestone model)
        {
            Console.WriteLine("CREATE MILESTONE POST METHOD CALLED!");

            var userIdValue = User.FindFirst(
                ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(userIdValue, out int clientId))
            {
                return Challenge();
            }

            var contract = await _context.Contracts
                .Include(c => c.Proposal)
                    .ThenInclude(p => p.Project)
                .FirstOrDefaultAsync(c =>
                    c.ContractId == model.ContractId &&
                    c.Proposal.Project.ClientId == clientId &&
                    c.Status == "Active");

            if (contract == null)
            {
                return NotFound();
            }

            if (string.IsNullOrWhiteSpace(model.Description))
            {
                ModelState.AddModelError(
                    nameof(model.Description),
                    "Please enter milestone description."
                );
            }
            else if (model.Description.Length > 500)
            {
                ModelState.AddModelError(
                    nameof(model.Description),
                    "Description cannot exceed 500 characters."
                );
            }

            if (!model.Amount.HasValue || model.Amount.Value <= 0)
            {
                ModelState.AddModelError(
                    nameof(model.Amount),
                    "Please enter a valid milestone amount."
                );
            }

            if (!model.DueDate.HasValue)
            {
                ModelState.AddModelError(
                    nameof(model.DueDate),
                    "Please select a due date."
                );
            }
            else
            {
                if (contract.StartDate.HasValue &&
                    model.DueDate.Value < contract.StartDate.Value)
                {
                    ModelState.AddModelError(
                        nameof(model.DueDate),
                        "Due date cannot be before the contract start date."
                    );
                }

                if (contract.EndDate.HasValue &&
                    model.DueDate.Value > contract.EndDate.Value)
                {
                    ModelState.AddModelError(
                        nameof(model.DueDate),
                        "Due date cannot be after the contract end date."
                    );
                }
            }

            var existingAmount = await _context.Milestones
                .Where(m => m.ContractId == contract.ContractId)
                .SumAsync(m => m.Amount ?? 0m);

            if (model.Amount.HasValue &&
                contract.AgreedAmount.HasValue &&
                existingAmount + model.Amount.Value > contract.AgreedAmount.Value)
            {
                ModelState.AddModelError(
                    nameof(model.Amount),
                    "Total milestone amounts cannot exceed the agreed contract amount."
                );
            }

            ModelState.Remove("Contract");

            if (!ModelState.IsValid)
            {
                return View("~/Views/Client/CreateMilestone.cshtml", model);
            }

            var milestone = new Milestone
            {
                ContractId = contract.ContractId,
                Description = model.Description.Trim(),
                Amount = model.Amount,
                DueDate = model.DueDate,
                Status = "Pending"
            };

            try
            {
                _context.Milestones.Add(milestone);

                await _context.SaveChangesAsync();

                TempData["MilestoneMessage"] =
                    "Milestone created successfully!";

                return RedirectToAction(nameof(MyContracts));
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine("MILESTONE DATABASE ERROR: " + ex);

                ModelState.AddModelError(
                    "",
                    "Unable to create milestone. Please try again."
                );

                return View("~/Views/Client/CreateMilestone.cshtml", model);
            }
        }

        // =====================================
        // ACCEPT PROPOSAL AND CREATE CONTRACT
        // =====================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AcceptProposal(int id)
        {
            var userIdValue = User.FindFirst(
                ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(userIdValue, out int clientId))
            {
                return Challenge();
            }

            var proposal = await _context.Proposals
                .Include(p => p.Project)
                .FirstOrDefaultAsync(p =>
                    p.ProposalId == id &&
                    p.Project.ClientId == clientId);

            if (proposal == null)
            {
                return NotFound();
            }

            if (!string.Equals(
                proposal.Status,
                "Pending",
                StringComparison.OrdinalIgnoreCase))
            {
                TempData["ProposalMessage"] =
                    "Only pending proposals can be accepted.";

                return RedirectToAction(nameof(Proposals));
            }

            var contractExists = await _context.Contracts
                .AnyAsync(c => c.ProposalId == proposal.ProposalId);

            if (contractExists)
            {
                TempData["ProposalMessage"] =
                    "A contract already exists for this proposal.";

                return RedirectToAction(nameof(Proposals));
            }

            if (!proposal.DeliveryTime.HasValue ||
                proposal.DeliveryTime.Value <= 0)
            {
                TempData["ProposalMessage"] =
                    "Invalid delivery time.";

                return RedirectToAction(nameof(Proposals));
            }

            var startDate = DateOnly.FromDateTime(DateTime.Today);
            var endDate = startDate.AddDays(proposal.DeliveryTime.Value);

            var contract = new Contract
            {
                ProposalId = proposal.ProposalId,
                StartDate = startDate,
                EndDate = endDate,
                AgreedAmount = proposal.ProposedBudget,
                Status = "Active"
            };

            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                proposal.Status = "Accepted";

                _context.Contracts.Add(contract);

                var notification = new Notification
                {
                    UserId = proposal.FreelancerId,
                    NotificationType = "Proposal Accepted",
                    Message = "Congratulations! Your proposal has been accepted and a contract has been created.",
                    CreatedAt = DateTime.Now,
                    IsRead = false
                };

                _context.Notifications.Add(notification);

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                TempData["ProposalMessage"] =
                    "Proposal accepted and contract created successfully!";

                return RedirectToAction(nameof(Proposals));
            }
            catch (DbUpdateException ex)
            {
                await transaction.RollbackAsync();

                TempData["ProposalMessage"] =
                    "Database Error: " +
                    (ex.InnerException?.Message ?? ex.Message);

                return RedirectToAction(nameof(Proposals));
            }
        }

        // =====================================
        // REJECT PROPOSAL
        // =====================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RejectProposal(int id)
        {
            var userIdValue = User.FindFirst(
                ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(userIdValue, out int clientId))
            {
                return Challenge();
            }

            var proposal = await _context.Proposals
                .Include(p => p.Project)
                .FirstOrDefaultAsync(p =>
                    p.ProposalId == id &&
                    p.Project.ClientId == clientId);

            if (proposal == null)
            {
                return NotFound();
            }

            if (!string.Equals(
                proposal.Status,
                "Pending",
                StringComparison.OrdinalIgnoreCase))
            {
                TempData["ProposalMessage"] =
                    "Only pending proposals can be rejected.";

                return RedirectToAction(nameof(Proposals));
            }

            proposal.Status = "Rejected";

            await _context.SaveChangesAsync();

            TempData["ProposalMessage"] =
                "Proposal rejected successfully!";

            return RedirectToAction(nameof(Proposals));
        }

        // =====================================
        // CLIENT PROFILE MANAGEMENT
        // =====================================

        [HttpGet]
        public async Task<IActionResult> EditProfile()
        {
            var userIdValue = User.FindFirst(
                ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(userIdValue, out int userId))
            {
                return Challenge();
            }

            var client = await _context.Clients
                .Include(c => c.User)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (client == null)
            {
                return NotFound();
            }

            var model = new ClientProfileViewModel
            {
                FirstName = client.User.FirstName,
                LastName = client.User.LastName,
                Email = client.User.Email,
                PhoneNumber = client.User.PhoneNumber,
                CompanyName = client.CompanyName,
                CompanyDescription = client.CompanyDescription,
                Location = client.Location
            };

            return View("EditProfile", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditProfile(
            ClientProfileViewModel model)
        {
            var userIdValue = User.FindFirst(
                ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(userIdValue, out int userId))
            {
                return Challenge();
            }

            if (!ModelState.IsValid)
            {
                return View("EditProfile", model);
            }

            var client = await _context.Clients
                .Include(c => c.User)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (client == null)
            {
                return NotFound();
            }

            var emailExists = await _context.Users
                .AnyAsync(u => u.Email == model.Email && u.UserId != userId);

            if (emailExists)
            {
                ModelState.AddModelError(
                    nameof(model.Email),
                    "This email address is already registered."
                );

                return View("~/Views/Client/EditProfile.cshtml", model);
            }

            client.User.FirstName = model.FirstName.Trim();
            client.User.LastName = model.LastName.Trim();
            client.User.Email = model.Email.Trim();
            client.User.PhoneNumber = model.PhoneNumber;

            client.CompanyName = model.CompanyName;
            client.CompanyDescription = model.CompanyDescription;
            client.Location = model.Location;

            await _context.SaveChangesAsync();

            TempData["Success"] = "Profile updated successfully!";

            return RedirectToAction(nameof(EditProfile));
        }
    }
}
   