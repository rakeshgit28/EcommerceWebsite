using System;
using System.Collections.Generic;

namespace EcommerceWebsite.Models;

public partial class CartItem
{
    public int CartItemId { get; set; }

    public int? UserId { get; set; }

    public int? Productid { get; set; }

    public int Qunatity { get; set; }

    public DateTime? AddedAt { get; set; }

    public virtual Product? Product { get; set; }

    public virtual User? User { get; set; }
}
