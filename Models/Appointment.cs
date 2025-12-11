using System;
using System.Collections.Generic;

namespace CWeb.Models;

public partial class Appointment
{
    public int AppId { get; set; }

    public string Title { get; set; } = null!;

    public string? Description { get; set; }

    public string? Location { get; set; }

    public DateTime? StartTime { get; set; }
    public DateTime? EndTime { get; set; }

    public int PersonId { get; set; }

    public virtual Person Person { get; set; } = null!;
}
