using System;
using System.Collections.Generic;

namespace MVC_DatabaseImageCRUD.Models;

public partial class Product
{
    public int ProductId { get; set; }

    public string ProductName { get; set; } = null!;

    public string Description { get; set; } = null!;

    public int CategoryId { get; set; }

    public int PlatformId { get; set; }

    public string Brand { get; set; } = null!;

    public decimal RegularPrice { get; set; }

    public decimal? DiscountPrice { get; set; }

    public int StockQuantity { get; set; }

    public string Condition { get; set; } = null!;

    public DateOnly? ReleaseDate { get; set; }

    public string? Specifications { get; set; }

    public string? ProductImage { get; set; }

    public string PublishStatus { get; set; } = null!;

    public bool IsFeatured { get; set; }

    public bool IsBestSeller { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual Category Category { get; set; } = null!;
}
