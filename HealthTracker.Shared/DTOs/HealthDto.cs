using HealthTracker.Shared.Models;

namespace HealthTracker.Shared.DTOs;

public class WeightDto
{
    public float Weight { get; set; }
    public DateTime Date { get; set; } = DateTime.Today;
    public string? Note { get; set; }
}

public class WaterDto
{
    public float Amount { get; set; }
    public DateTime Date { get; set; } = DateTime.Today;
}

public class ExerciseDto
{
    public string ActivityType { get; set; } = "";
    public int DurationMinutes { get; set; }
    public float CaloriesBurned { get; set; }
    public DateTime Date { get; set; } = DateTime.Today;
    public string? Note { get; set; }
}

public class DashboardDto
{
    public float? LatestWeight { get; set; }
    public float TodayWater { get; set; }
    public float WaterGoal { get; set; } = 2000;
    public int TodayExerciseMinutes { get; set; }
    public List<WeightRecord> WeightHistory { get; set; } = new();
    public List<WaterRecord> WeeklyWater { get; set; } = new();
    public List<ExerciseRecord> RecentExercise { get; set; } = new();
}
