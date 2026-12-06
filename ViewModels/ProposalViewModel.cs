using System.ComponentModel.DataAnnotations;

namespace AIProjectsFreelancingPlatform.ViewModels
{
    public class ProposalViewModel
    {
        public int ProjectId { get; set; }

        [Required(ErrorMessage = "Please enter your cover letter.")]
        [StringLength(1000)]
        public string CoverLetter { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter your proposed budget.")]
        [Range(1, 100000000)]
        public decimal ProposedBudget { get; set; }

        [Required(ErrorMessage = "Please enter the delivery time.")]
        [Range(1, 365)]
        public int DeliveryTime { get; set; }
    }
}
