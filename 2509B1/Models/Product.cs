using System;
using System.Collections.Generic;

namespace _2509B1.Models;

public partial class Product
{
    public int Id { get; set; }

    public string Title { get; set; } = null!;

    public string Desc { get; set; } = null!;

    public string Price { get; set; } = null!;

    public string Stock { get; set; } = null!;

    public string Image { get; set; } = null!;

    public int CatId { get; set; }

    public virtual Category Cat { get; set; } = null!;
}
