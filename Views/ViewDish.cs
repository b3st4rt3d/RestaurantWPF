using System;
using System.Collections.Generic;

namespace RestoranWPF;

public partial class ViewDish
{
    public int DishId { get; set; }

    public string Name { get; set; } = null!;

    public int? Weight { get; set; }

    public decimal Price { get; set; }

    public int DishTypeId { get; set; }

    public string? Type { get; set; }
}
