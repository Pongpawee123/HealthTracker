namespace HealthTracker.Shared.Models;

public class ExerciseRecord
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string ActivityType { get; set; } = "";
    public int DurationMinutes { get; set; }
    public float CaloriesBurned { get; set; }
    public DateTime Date { get; set; } = DateTime.UtcNow;
    public string? Note { get; set; }
    public User? User { get; set; }
}
