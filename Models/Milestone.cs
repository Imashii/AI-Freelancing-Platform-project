using System;
using System.Collections.Generic;

namespace AIProjectsFreelancingPlatform.Models;

public partial class Milestone
{
    public int MilestoneId { get; set; }

    public int ContractId { get; set; }

    public string? Description { get; set; }

    public decimal? Amount { get; set; }

    public DateOnly? DueDate { get; set; }

    public string? Status { get; set; }

    public virtual Contract Contract { get; set; } = null!;

    public virtual Payment? Payment { get; set; }
}
