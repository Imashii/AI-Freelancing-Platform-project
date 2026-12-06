using System;
using System.Collections.Generic;

namespace AIProjectsFreelancingPlatform.Models;

public partial class Proposal
{
    public int ProposalId { get; set; }

    public int ProjectId { get; set; }

    public int FreelancerId { get; set; }

    public string? CoverLetter { get; set; }

    public DateTime? SubmittedAt { get; set; }

    public decimal? ProposedBudget { get; set; }

    public int? DeliveryTime { get; set; }

    public string? Status { get; set; }

    public virtual Contract? Contract { get; set; }

    public virtual Freelancer Freelancer { get; set; } = null!;

    public virtual Project Project { get; set; } = null!;
}
