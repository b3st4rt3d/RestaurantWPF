using System;
using System.Collections.Generic;

namespace RestoranWPF;

public partial class Ingredient
{
    public int IngredientId { get; set; }

    public string Name { get; set; } = null!;

    public int? Weight { get; set; }

    public decimal Price { get; set; }

    public virtual ICollection<Composition> Compositions { get; set; } = new List<Composition>();
}
