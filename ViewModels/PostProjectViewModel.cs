using System.ComponentModel.DataAnnotations;

namespace AIProjectsFreelancingPlatform.ViewModels
{
    public class PostProjectViewModel
    {
        [Range(1, int.MaxValue, ErrorMessage = "Please select a category.")]
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "Please enter the project description.")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter the project budget.")]
        [Range(1, 100000000)]
        public decimal? Budget { get; set; }

        [Required(ErrorMessage = "Please select a payment type.")]
        public string PaymentType { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please select a deadline.")]
        public DateOnly? Deadline { get; set; }
    }
}
