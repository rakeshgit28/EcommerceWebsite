using System;
using System.Collections.Generic;

namespace EcommerceWebsite.Models;

public partial class ProductCategory
{
    public int ProductCategoryId { get; set; }

    public string? ProductCat { get; set; }

    public string? FileName { get; set; }

    public string? FilePath { get; set; }
}
