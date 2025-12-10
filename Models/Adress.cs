using System;
using System.Collections.Generic;

namespace CWeb.Models;

public partial class Adress
{
    public int AdressId { get; set; }

    public string? City { get; set; }

    public string? Zip { get; set; }

    public string? Street { get; set; }

    public string? No { get; set; }

    public int? FedId { get; set; }

    public virtual Fedstate? Fed { get; set; }

    //public virtual ICollection<Person> People { get; set; } = new List<Person>();
}
