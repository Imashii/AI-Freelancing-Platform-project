using System;
using System.Collections.Generic;

namespace AIProjectsFreelancingPlatform.Models;

public partial class Portfolio
{
    public int PortfolioId { get; set; }

    public int UserId { get; set; }

    public string Title { get; set; } = null!;

    public string? Description { get; set; }

    public string? FileUrl { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual Freelancer User { get; set; } = null!;
}
