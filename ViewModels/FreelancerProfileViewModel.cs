using System.ComponentModel.DataAnnotations;

namespace AIProjectsFreelancingPlatform.ViewModels
{
    public class FreelancerProfileViewModel
    {
        [Required]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        public string LastName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        public string? PhoneNumber { get; set; }

        public string? ProfessionalTitle { get; set; }

        public string? Biography { get; set; }

        public string? ExperienceLevel { get; set; }

        public decimal? HourlyRate { get; set; }

        public string? Location { get; set; }

        public string? Skills { get; set; }

        public string? PortfolioUrl { get; set; }
    }
}
