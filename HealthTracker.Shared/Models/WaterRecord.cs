namespace HealthTracker.Shared.Models;

public class WaterRecord
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public float Amount { get; set; }
    public DateTime Date { get; set; } = DateTime.UtcNow;
    public User? User { get; set; }
}
