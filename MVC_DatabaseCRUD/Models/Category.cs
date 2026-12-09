using System;
using System.Collections.Generic;

namespace MVC_DatabaseCRUD.Models;

public partial class Category
{
    public int CategoryId { get; set; }

    public string CategoryName { get; set; } = null!;

    public string? Description { get; set; }

    public string Status { get; set; } = null!;
}
