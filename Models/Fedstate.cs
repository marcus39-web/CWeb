using System;
using System.Collections.Generic;

namespace CWeb.Models;

public partial class Fedstate
{
    public int FedId { get; set; }

    public string FedName { get; set; } = null!;

    //public virtual ICollection<Adress> Adresses { get; set; } = new List<Adress>();
}
