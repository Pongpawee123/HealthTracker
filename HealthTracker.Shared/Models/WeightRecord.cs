namespace HealthTracker.Shared.Models;

public class WeightRecord
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public float Weight { get; set; }
    public DateTime Date { get; set; } = DateTime.UtcNow;
    public string? Note { get; set; }
    public User? User { get; set; }
}
