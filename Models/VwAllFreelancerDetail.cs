using System;
using System.Collections.Generic;

namespace AIProjectsFreelancingPlatform.Models;

public partial class VwAllFreelancerDetail
{
    public int UserId { get; set; }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string? ProfessionalTitle { get; set; }

    public string? ExperienceLevel { get; set; }

    public decimal? HourlyRate { get; set; }

    public string? Location { get; set; }
}
