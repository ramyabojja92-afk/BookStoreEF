using System;
using System.Collections.Generic;

namespace BookStoreEF.Models;

public partial class Book
{
    public string Isbn13 { get; set; } = null!;

    public string? Title { get; set; }

    public string? LanguageCode { get; set; }

    public decimal? Price { get; set; }

    public DateOnly? PublicationDate { get; set; }

    public int? AuthorId { get; set; }

    public int? PublisherId { get; set; }

    public string? Genre { get; set; }

    public int? Pages { get; set; }

    public virtual Author? Author { get; set; }

    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    public virtual Publisher? Publisher { get; set; }

    public virtual ICollection<StockBalance> StockBalances { get; set; } = new List<StockBalance>();
}
