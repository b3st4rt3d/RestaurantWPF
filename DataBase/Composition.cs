using System;
using System.Collections.Generic;

namespace RestoranWPF;

public partial class Composition
{
    public int CompositionId { get; set; }

    public int DishId { get; set; }

    public int Ingredient { get; set; }

    public virtual Dish Dish { get; set; } = null!;

    public virtual Ingredient IngredientNavigation { get; set; } = null!;
}
