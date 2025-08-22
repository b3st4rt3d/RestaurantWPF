using System;
using System.Collections.Generic;

namespace RestoranWPF;

public partial class ViewComposition
{
    public int DishId { get; set; }

    public string Name { get; set; } = null!;

    public int? Weight { get; set; }

    public decimal Price { get; set; }

    public int CompositionId { get; set; }

    public int IngredientId { get; set; }

    public string Ingredient { get; set; } = null!;

    public int? IngredientWeight { get; set; }

    public decimal IngredientPrice { get; set; }

    public int DishTypeId { get; set; }

    public string? Type { get; set; }
}
