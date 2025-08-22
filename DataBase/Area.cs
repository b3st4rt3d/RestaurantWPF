using System;
using System.Collections.Generic;

namespace RestoranWPF;

public partial class Area
{
    public int AreaId { get; set; }

    public string? Area1 { get; set; }

    public int? Price { get; set; }

    public virtual ICollection<Delivery> Deliveries { get; set; } = new List<Delivery>();
}
