using System;
using System.Collections.Generic;

namespace AIProjectsFreelancingPlatform.Models;

public partial class Client
{
    public int UserId { get; set; }

    public string? CompanyName { get; set; }

    public string? CompanyDescription { get; set; }

    public string? Location { get; set; }

    public virtual ICollection<Project> Projects { get; set; } = new List<Project>();

    public virtual User User { get; set; } = null!;
}
