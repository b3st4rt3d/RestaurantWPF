using System;
using System.Collections.Generic;

namespace RestoranWPF;

public partial class ViewOrder
{
    public int OrderId { get; set; }

    public DateOnly? Date { get; set; }

    public decimal? Total { get; set; }

    public int? EmployeeId { get; set; }

    public int StateId { get; set; }

    public string State { get; set; } = null!;

    public string? Background { get; set; }
}
