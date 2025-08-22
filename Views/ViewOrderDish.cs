using System;
using System.Collections.Generic;

namespace RestoranWPF;

public partial class ViewOrderDish
{
    public int OrderDishId { get; set; }

    public int OrderId { get; set; }

    public int DishId { get; set; }

    public int Count { get; set; }

    public string Name { get; set; } = null!;

    public string? Type { get; set; }

    public decimal Price { get; set; }
}
