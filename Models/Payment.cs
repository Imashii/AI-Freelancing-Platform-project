using System;
using System.Collections.Generic;

namespace AIProjectsFreelancingPlatform.Models;

public partial class Payment
{
    public int PaymentId { get; set; }

    public int MilestoneId { get; set; }

    public decimal? Amount { get; set; }

    public string? PaymentMethod { get; set; }

    public string? TransactionReference { get; set; }

    public string? PaymentStatus { get; set; }

    public DateTime? PaymentDate { get; set; }

    public virtual Milestone Milestone { get; set; } = null!;
}
