using System;
using System.Collections.Generic;

namespace EcommerceWebsite.Models;

public partial class Order
{
    public int OrderId { get; set; }

    public int? Userid { get; set; }

    public DateTime? Orderdate { get; set; }

    public decimal Totalamount { get; set; }

    public string? Status { get; set; }

    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    public virtual User? User { get; set; }
}
