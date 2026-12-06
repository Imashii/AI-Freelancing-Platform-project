using AIProjectsFreelancingPlatform.Models;
using AIProjectsFreelancingPlatform.Data;
using AIProjectsFreelancingPlatform.ViewModels;

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;

using System.Diagnostics;
using System.Security.Claims;

namespace AIProjectsFreelancingPlatform.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        // HOME PAGE
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }


        // =====================================
        // PROJECTS
        // =====================================

        // Display Projects from Database
        public async Task<IActionResult> Projects()
        {
            var projects = await _context.Projects
                .Include(p => p.Category)
                .AsNoTracking()
                .ToListAsync();

            return View("~/Views/Projects/Index.cshtml", projects);
        }


        // Display Project Details from Database
        public async Task<IActionResult> ProjectDetails(int id)
        {
            var project = await _context.Projects
                .Include(p => p.Category)
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.ProjectId == id);

            if (project == null)
            {
                return NotFound();
            }

            return View("~/Views/Projects/Details.cshtml", project);
        }


        // =====================================
        // APPLY FOR PROJECT
        // =====================================

        // Display Apply Form
        [Authorize(Roles = "Freelancer")]
        [HttpGet]
        public async Task<IActionResult> ApplyForProject(int id)
        {
            var project = await _context.Projects
                .Include(p => p.Category)
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.ProjectId == id);

            if (project == null)
            {
                return NotFound();
            }

            // Get logged-in User ID
            var userIdValue = User.FindFirst(
                ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(userIdValue, out int userId))
            {
                return Challenge();
            }

            // Check Freelancer
            var freelancerExists = await _context.Freelancers
                .AnyAsync(f => f.UserId == userId);

            if (!freelancerExists)
            {
                return Forbid();
            }

            // Project Information
            ViewBag.ProjectCategory = project.Category?.CategoryName;
            ViewBag.ProjectDescription = project.Description;
            ViewBag.ProjectBudget = project.Budget;

            var model = new ProposalViewModel
            {
                ProjectId = project.ProjectId
            };

            return View("~/Views/Projects/Apply.cshtml", model);
        }


        // Submit Proposal to Database
        [Authorize(Roles = "Freelancer")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SubmitProposal(
            ProposalViewModel model)
        {
            // Find Project
            var project = await _context.Projects
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.ProjectId == model.ProjectId);

            if (project == null)
            {
                return NotFound();
            }

            // Project Information
            ViewBag.ProjectCategory = project.Category?.CategoryName;
            ViewBag.ProjectDescription = project.Description;
            ViewBag.ProjectBudget = project.Budget;

            // Validate Form
            if (!ModelState.IsValid)
            {
                return View("~/Views/Projects/Apply.cshtml", model);
            }

            // Get Logged-in Freelancer ID
            var userIdValue = User.FindFirst(
                ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(userIdValue, out int userId))
            {
                return Challenge();
            }

            // Find Freelancer
            var freelancer = await _context.Freelancers
                .FirstOrDefaultAsync(f => f.UserId == userId);

            if (freelancer == null)
            {
                return Forbid();
            }

            // Check Existing Proposal
            var alreadyApplied = await _context.Proposals
                .AnyAsync(p =>
                    p.ProjectId == model.ProjectId &&
                    p.FreelancerId == freelancer.UserId);

            if (alreadyApplied)
            {
                ModelState.AddModelError(
                    "",
                    "You have already applied for this project."
                );

                return View("~/Views/Projects/Apply.cshtml", model);
            }

            // Create New Proposal
            var proposal = new Proposal
            {
                ProjectId = project.ProjectId,
                FreelancerId = freelancer.UserId,
                CoverLetter = model.CoverLetter.Trim(),
                ProposedBudget = model.ProposedBudget,
                DeliveryTime = model.DeliveryTime,
                SubmittedAt = DateTime.Now,
                Status = "Pending"
            };

            try
            {
                // Save Proposal
                // Save Proposal
                _context.Proposals.Add(proposal);

                // Create Notification for Client
                var notification = new Notification
                {
                    UserId = project.ClientId,
                    NotificationType = "New Proposal",
                    Message = "A freelancer has submitted a proposal for your project. Please review it.",
                    CreatedAt = DateTime.Now,
                    IsRead = false
                };

                _context.Notifications.Add(notification);

                await _context.SaveChangesAsync();
                TempData["ProposalSuccess"] =
                    "Your proposal has been submitted successfully!";

                return RedirectToAction(
                    nameof(ProjectDetails),
                    new { id = project.ProjectId }
                );
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError(
                    "",
                    "Unable to submit your proposal. Please try again."
                );

                return View("~/Views/Projects/Apply.cshtml", model);
            }
        }


        // =====================================
        // FREELANCER PROFILE
        // =====================================

        public IActionResult FreelancerProfile(int id)
        {
            switch (id)
            {
                case 1:
                    ViewBag.Name = "Alex Johnson";
                    ViewBag.Role = "Machine Learning Developer";
                    ViewBag.About = "Experienced in developing machine learning applications.";
                    ViewBag.Skills = "Python, Machine Learning, Data Science";
                    ViewBag.Experience = "3 Years";
                    ViewBag.Rate = "$25 per hour";
                    break;

                case 2:
                    ViewBag.Name = "Sarah Williams";
                    ViewBag.Role = "AI Chatbot Developer";
                    ViewBag.About = "Specialized in chatbot development and NLP.";
                    ViewBag.Skills = "Python, NLP, Chatbot Development";
                    ViewBag.Experience = "2 Years";
                    ViewBag.Rate = "$20 per hour";
                    break;

                case 3:
                    ViewBag.Name = "David Brown";
                    ViewBag.Role = "Computer Vision Engineer";
                    ViewBag.About = "Develops computer vision and image recognition systems.";
                    ViewBag.Skills = "Python, OpenCV, Computer Vision";
                    ViewBag.Experience = "4 Years";
                    ViewBag.Rate = "$30 per hour";
                    break;

                case 4:
                    ViewBag.Name = "Emily Davis";
                    ViewBag.Role = "Data Scientist";
                    ViewBag.About = "Works with data analysis and predictive modelling.";
                    ViewBag.Skills = "Python, SQL, Data Analysis";
                    ViewBag.Experience = "3 Years";
                    ViewBag.Rate = "$25 per hour";
                    break;

                case 5:
                    ViewBag.Name = "Michael Wilson";
                    ViewBag.Role = "AI Developer";
                    ViewBag.About = "Develops intelligent AI applications.";
                    ViewBag.Skills = "C#, Python, Artificial Intelligence";
                    ViewBag.Experience = "5 Years";
                    ViewBag.Rate = "$35 per hour";
                    break;

                case 6:
                    ViewBag.Name = "Sophia Taylor";
                    ViewBag.Role = "Python Developer";
                    ViewBag.About = "Specialized in Python programming and automation.";
                    ViewBag.Skills = "Python, Django, Automation";
                    ViewBag.Experience = "2 Years";
                    ViewBag.Rate = "$20 per hour";
                    break;

                case 7:
                    ViewBag.Name = "James Anderson";
                    ViewBag.Role = "Deep Learning Engineer";
                    ViewBag.About = "Works with neural networks and deep learning.";
                    ViewBag.Skills = "Python, TensorFlow, Deep Learning";
                    ViewBag.Experience = "4 Years";
                    ViewBag.Rate = "$30 per hour";
                    break;

                case 8:
                    ViewBag.Name = "Olivia Martin";
                    ViewBag.Role = "Data Analyst";
                    ViewBag.About = "Experienced in data visualization and analytics.";
                    ViewBag.Skills = "Excel, SQL, Power BI";
                    ViewBag.Experience = "3 Years";
                    ViewBag.Rate = "$25 per hour";
                    break;

                case 9:
                    ViewBag.Name = "Daniel Thomas";
                    ViewBag.Role = "NLP Developer";
                    ViewBag.About = "Specialized in Natural Language Processing.";
                    ViewBag.Skills = "Python, NLP, Machine Learning";
                    ViewBag.Experience = "2 Years";
                    ViewBag.Rate = "$22 per hour";
                    break;

                case 10:
                    ViewBag.Name = "Emma Garcia";
                    ViewBag.Role = "AI Researcher";
                    ViewBag.About = "Interested in developing innovative AI solutions.";
                    ViewBag.Skills = "Python, AI Research, Deep Learning";
                    ViewBag.Experience = "5 Years";
                    ViewBag.Rate = "$35 per hour";
                    break;

                default:
                    return NotFound();
            }

            return View("~/Views/Freelancers/Profile.cshtml");
        }


        // =====================================
        // SERVICES
        // =====================================

        public IActionResult Services()
        {
            return View("~/Views/Services/Index.cshtml");
        }


        // Service Details
        public IActionResult ServiceDetails(int id)
        {
            var services = new[]
            {
                new { Id = 1, Name = "AI Chatbot Development", Description = "Create intelligent chatbots for websites and businesses with smart AI-powered conversations.", Skills = "Python • NLP • Chatbot Development • AI", Price = "$100" },

                new { Id = 2, Name = "Machine Learning", Description = "Develop machine learning models to help businesses make intelligent predictions and decisions.", Skills = "Python • Machine Learning • Data Science • Algorithms", Price = "$200" },

                new { Id = 3, Name = "Data Analysis", Description = "Analyze complex data and generate meaningful business insights using modern analytical techniques.", Skills = "SQL • Python • Power BI • Data Visualization", Price = "$150" },

                new { Id = 4, Name = "AI Image Generation", Description = "Create unique digital artwork, illustrations and creative images using advanced AI tools.", Skills = "Python • Generative AI • Image Processing", Price = "$80" },

                new { Id = 5, Name = "Natural Language Processing", Description = "Build AI solutions that understand, process and generate human language.", Skills = "Python • NLP • Text Processing • AI", Price = "$180" },

                new { Id = 6, Name = "Computer Vision", Description = "Develop intelligent systems that recognize images, objects and visual information.", Skills = "Python • OpenCV • Image Processing • AI", Price = "$220" },

                new { Id = 7, Name = "AI Automation", Description = "Automate repetitive business tasks and improve productivity with intelligent workflows.", Skills = "Python • Automation • Workflow Design", Price = "$120" },

                new { Id = 8, Name = "Recommendation Systems", Description = "Build personalized recommendation systems for products, services and digital platforms.", Skills = "Python • Machine Learning • Algorithms • Data Analysis", Price = "$170" },

                new { Id = 9, Name = "Predictive Analytics", Description = "Use historical data and AI models to forecast trends and support better business planning.", Skills = "Python • Statistics • Machine Learning • Data Analysis", Price = "$190" },

                new { Id = 10, Name = "AI Integration", Description = "Integrate powerful AI features into existing websites, applications and business systems.", Skills = "C# • Python • APIs • Web Development • AI", Price = "$160" }
            };

            var service = services.FirstOrDefault(s => s.Id == id);

            if (service == null)
            {
                return NotFound();
            }

            ViewBag.ServiceName = service.Name;
            ViewBag.Description = service.Description;
            ViewBag.Skills = service.Skills;
            ViewBag.Price = service.Price;

            return View("~/Views/Services/Details.cshtml");
        }


        // =====================================
        // FREELANCERS PAGE
        // =====================================

        public IActionResult Freelancers()
        {
            return View("~/Views/Freelancers/Index.cshtml");
        }

        public IActionResult About()
        {
            return View("~/Views/About/Index.cshtml");
        }

        public IActionResult Contact()
        {
            return View("~/Views/Contact/Index.cshtml");
        }


        // =====================================
        // LOGIN
        // =====================================

        // Display Login Page
        public IActionResult Login()
        {
            return View("~/Views/Account/Login.cshtml");
        }


        // Login User
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View("~/Views/Account/Login.cshtml", model);
            }

            var email = model.Email.Trim();

            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == email);

            if (user == null)
            {
                ModelState.AddModelError(
                    "",
                    "Invalid email address or password."
                );

                return View("~/Views/Account/Login.cshtml", model);
            }

            var passwordHasher = new PasswordHasher<User>();

            var result = passwordHasher.VerifyHashedPassword(
                user,
                user.PasswordHash,
                model.Password
            );

            if (result == PasswordVerificationResult.Failed)
            {
                ModelState.AddModelError(
                    "",
                    "Invalid email address or password."
                );

                return View("~/Views/Account/Login.cshtml", model);
            }

            if (user.UserRole != "Client" &&
                user.UserRole != "Freelancer")
            {
                ModelState.AddModelError(
                    "",
                    "Invalid user account."
                );

                return View("~/Views/Account/Login.cshtml", model);
            }

            var claims = new List<Claim>
            {
                new Claim(
                    ClaimTypes.NameIdentifier,
                    user.UserId.ToString()
                ),

                new Claim(
                    ClaimTypes.Name,
                    user.FirstName + " " + user.LastName
                ),

                new Claim(
                    "FullName",
                    user.FirstName + " " + user.LastName
                ),

                new Claim(
                    ClaimTypes.Email,
                    user.Email
                ),

                new Claim(
                    ClaimTypes.Role,
                    user.UserRole
                )
            };

            var identity = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme
            );

            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal
            );

            TempData["SuccessMessage"] = "Login successful!";

            if (user.UserRole == "Client")
            {
                return RedirectToAction("Index", "Client");
            }

            return RedirectToAction("Index", "Freelancer");
        }


        // =====================================
        // REGISTRATION
        // =====================================

        // Display Register Page
        public IActionResult Register()
        {
            return View("~/Views/Account/Register.cshtml");
        }


        // Register New User
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View("~/Views/Account/Register.cshtml", model);
            }

            var nameParts = model.FullName.Trim()
                .Split(' ', StringSplitOptions.RemoveEmptyEntries);

            if (nameParts.Length < 2)
            {
                ModelState.AddModelError(
                    nameof(model.FullName),
                    "Please enter your first name and last name."
                );

                return View("~/Views/Account/Register.cshtml", model);
            }

            var email = model.Email.Trim();

            var emailExists = await _context.Users
                .AnyAsync(u => u.Email == email);

            if (emailExists)
            {
                ModelState.AddModelError(
                    nameof(model.Email),
                    "This email address is already registered."
                );

                return View("~/Views/Account/Register.cshtml", model);
            }

            var user = new User
            {
                FirstName = nameParts[0],
                LastName = string.Join(" ", nameParts.Skip(1)),
                Email = email,
                UserRole = model.UserRole,
                PhoneNumber = null
            };

            var passwordHasher = new PasswordHasher<User>();

            user.PasswordHash = passwordHasher.HashPassword(
                user,
                model.Password
            );

            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                _context.Users.Add(user);

                await _context.SaveChangesAsync();

                if (model.UserRole == "Client")
                {
                    var client = new Client
                    {
                        UserId = user.UserId
                    };

                    _context.Clients.Add(client);
                }
                else if (model.UserRole == "Freelancer")
                {
                    var freelancer = new Freelancer
                    {
                        UserId = user.UserId
                    };

                    _context.Freelancers.Add(freelancer);
                }

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                TempData["SuccessMessage"] =
                    "Your account has been created successfully!";

                return RedirectToAction(nameof(Login));
            }
            catch (DbUpdateException)
            {
                await transaction.RollbackAsync();

                ModelState.AddModelError(
                    "",
                    "Registration failed. Please check your details and try again."
                );

                return View("~/Views/Account/Register.cshtml", model);
            }
        }


        // =====================================
        // LOGOUT
        // =====================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme
            );

            return RedirectToAction(nameof(Index));
        }


        // =====================================
        // ERROR PAGE
        // =====================================

        [ResponseCache(
            Duration = 0,
            Location = ResponseCacheLocation.None,
            NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id
                    ?? HttpContext.TraceIdentifier
            });
        }
    }
}