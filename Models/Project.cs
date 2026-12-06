using System;
using System.Collections.Generic;

namespace AIProjectsFreelancingPlatform.Models;

public partial class Project
{
    public int ProjectId { get; set; }

    public int ClientId { get; set; }

    public int CategoryId { get; set; }

    public decimal? Budget { get; set; }

    public string? PaymentType { get; set; }

    public string? Description { get; set; }

    public DateOnly? Deadline { get; set; }

    public string? Status { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual Category Category { get; set; } = null!;

    public virtual Client Client { get; set; } = null!;

    public virtual ICollection<Proposal> Proposals { get; set; } = new List<Proposal>();
}
