using System;
using System.Collections.Generic;

namespace RestoranWPF;

public partial class Employee
{
    public int EmployeeId { get; set; }

    public string? FirstName { get; set; }

    public string? LastName { get; set; }

    public int? PositionId { get; set; }

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
