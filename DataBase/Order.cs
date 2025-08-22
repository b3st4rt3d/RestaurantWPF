using System;
using System.Collections.Generic;

namespace RestoranWPF;

public partial class Order
{
    public int OrderId { get; set; }

    public DateOnly? Date { get; set; }

    public decimal? Total { get; set; }

    public int? EmployeeId { get; set; }

    public int? StateId { get; set; }

    public virtual ICollection<Delivery> Deliveries { get; set; } = new List<Delivery>();

    public virtual Employee? Employee { get; set; }

    public virtual ICollection<OrderDish> OrderDishes { get; set; } = new List<OrderDish>();

    public virtual State? State { get; set; }
}
