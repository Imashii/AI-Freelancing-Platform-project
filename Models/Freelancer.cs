using System;
using System.Collections.Generic;

namespace AIProjectsFreelancingPlatform.Models;

public partial class Freelancer
{
    public int UserId { get; set; }

    public string? Biography { get; set; }

    public string? ExperienceLevel { get; set; }

    public decimal? HourlyRate { get; set; }

    public string? Location { get; set; }

    public string? ProfessionalTitle { get; set; }

    public virtual ICollection<Portfolio> Portfolios { get; set; } = new List<Portfolio>();

    public virtual ICollection<Proposal> Proposals { get; set; } = new List<Proposal>();

    public virtual User User { get; set; } = null!;

    public virtual ICollection<Skill> Skills { get; set; } = new List<Skill>();
}
