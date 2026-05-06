using System;
using System.Collections.Generic;

namespace EcommerceWebsite.Models;

public partial class Employee
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public decimal Salary { get; set; }

    public string Department { get; set; } = null!;
}
