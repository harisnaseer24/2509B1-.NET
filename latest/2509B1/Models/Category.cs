using System;
using System.Collections.Generic;

namespace _2509B1.Models;

public partial class Category
{
    public int CatId { get; set; }

    public string CatName { get; set; } = null!;

    public string CatDesc { get; set; } = null!;

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
