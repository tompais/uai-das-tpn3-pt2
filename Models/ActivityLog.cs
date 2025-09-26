using System;

namespace UaiDasTpn3Pt2.Models;

public class ActivityLog
{
    public int Id { get; set; }
    public DateTime Date { get; set; }
    public string Operation { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string? Details { get; set; }
}
