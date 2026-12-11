using System;
using System.Collections.Generic;

namespace MVC_DatabaseImageCRUD.Models;

public partial class User
{
    public int UserId { get; set; }

    public string FullName { get; set; } = null!;

    public string Username { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string? FavoritePlatform { get; set; }

    public string? Phone { get; set; }

    public string PasswordHash { get; set; } = null!;

    public DateTime? CreatedAt { get; set; }

    public bool? IsActive { get; set; }

    public string Role { get; set; } = null!;
}
