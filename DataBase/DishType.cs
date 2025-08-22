using System;
using System.Collections.Generic;

namespace RestoranWPF;

public partial class DishType
{
    public int DishTypeId { get; set; }

    public string? Type { get; set; }

    public virtual ICollection<Dish> Dishes { get; set; } = new List<Dish>();
}
