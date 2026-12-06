using System.ComponentModel.DataAnnotations;

namespace AIProjectsFreelancingPlatform.ViewModels
{
    public class ClientProfileViewModel
    {
        [Required]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        public string LastName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        public string? PhoneNumber { get; set; }

        public string? CompanyName { get; set; }

        public string? CompanyDescription { get; set; }

        public string? Location { get; set; }
    }
}
