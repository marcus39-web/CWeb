using System;
using System.Collections.Generic;

namespace CWeb.Models;

public partial class Person
{
    public int PersonId { get; set; }

    public string LastName { get; set; } = null!;

    public string? FirstName { get; set; }

    public DateTime? Birthday { get; set; }

    public string? Gender { get; set; }

    public int? AdressId { get; set; }

    public virtual Adress? Adress { get; set; }

    public virtual ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
}
