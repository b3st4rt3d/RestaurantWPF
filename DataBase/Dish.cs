using System;
using System.Collections.Generic;

namespace RestoranWPF;

public partial class Dish
{
    public int DishId { get; set; }

    public string Name { get; set; } = null!;

    public int? Weight { get; set; }

    public int DishTypeId { get; set; }

    public decimal Price { get; set; }

    public virtual ICollection<Composition> Compositions { get; set; } = new List<Composition>();

    public virtual DishType DishType { get; set; } = null!;

    public virtual ICollection<OrderDish> OrderDishes { get; set; } = new List<OrderDish>();
}
