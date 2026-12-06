using System;
using System.Collections.Generic;

namespace AIProjectsFreelancingPlatform.Models;

public partial class VwAllProjectDetail
{
    public int ProjectId { get; set; }

    public string? Description { get; set; }

    public decimal? Budget { get; set; }

    public string? PaymentType { get; set; }

    public DateOnly? Deadline { get; set; }

    public string? Status { get; set; }

    public string CategoryName { get; set; } = null!;

    public string? CompanyName { get; set; }
}
