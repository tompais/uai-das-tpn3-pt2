using System;

namespace UaiDasTpn3Pt2.Models;

public class User
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; init; } = string.Empty;
    public bool IsBlocked { get; set; }
    public int FailedLoginAttempts { get; set; }
    public bool IsAdmin { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? LastLoginAt { get; set; }
}
