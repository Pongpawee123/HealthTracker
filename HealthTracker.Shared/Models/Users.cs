namespace HealthTracker.Shared.Models;

public class User
{
    public int Id { get; set; }
    public string Username { get; set; } = "";
    public string Email { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public string Role { get; set; } = "User";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public bool IsActive { get; set; } = true;
    public ICollection<WeightRecord> WeightRecords { get; set; } = new List<WeightRecord>();
    public ICollection<WaterRecord> WaterRecords { get; set; } = new List<WaterRecord>();
    public ICollection<ExerciseRecord> ExerciseRecords { get; set; } = new List<ExerciseRecord>();
}
