using System;
using System.Collections.Generic;

namespace BookStoreEF.Models;

public partial class OrderItem
{
    public int OrderItemId { get; set; }

    public int? OrderId { get; set; }

    public string? Isbn13 { get; set; }

    public int? Quantity { get; set; }

    public decimal? UnitPrice { get; set; }

    public virtual Book? Isbn13Navigation { get; set; }

    public virtual Order? Order { get; set; }
}
