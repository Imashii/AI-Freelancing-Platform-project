using System;
using System.Collections.Generic;

namespace AIProjectsFreelancingPlatform.Models;

public partial class Message
{
    public int MessageId { get; set; }

    public string? MessageContent { get; set; }

    public DateTime? SendAt { get; set; }

    public int SenderId { get; set; }

    public int ReceiverId { get; set; }

    public bool? IsRead { get; set; }

    public virtual User Receiver { get; set; } = null!;

    public virtual User Sender { get; set; } = null!;
}
