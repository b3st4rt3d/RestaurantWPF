using System;
using System.Collections.Generic;

namespace RestoranWPF;

public partial class Delivery
{
    public int DeliveryId { get; set; }

    public int? OrderId { get; set; }

    public string? City { get; set; }

    public string? Street { get; set; }

    public string? Home { get; set; }

    public string? Number { get; set; }

    public int? AreaId { get; set; }

    public virtual Area? Area { get; set; }

    public virtual Order? Order { get; set; }
}
