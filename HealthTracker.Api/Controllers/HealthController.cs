using HealthTracker.Api.Data;
using HealthTracker.Shared.DTOs;
using HealthTracker.Shared.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace HealthTracker.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class HealthController : ControllerBase
{
    private readonly AppDbContext _db;
    public HealthController(AppDbContext db) => _db = db;

    private int GetUserId() =>
        int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

    [HttpGet("dashboard")]
    public async Task<IActionResult> GetDashboard()
    {
        var userId = GetUserId();
        var today = DateTime.Today;

        var latestWeight = await _db.WeightRecords
            .Where(w => w.UserId == userId)
            .OrderByDescending(w => w.Date)
            .FirstOrDefaultAsync();

        var todayWater = await _db.WaterRecords
            .Where(w => w.UserId == userId && w.Date.Date == today)
            .SumAsync(w => (float?)w.Amount) ?? 0;

        var todayExercise = await _db.ExerciseRecords
            .Where(e => e.UserId == userId && e.Date.Date == today)
            .SumAsync(e => (int?)e.DurationMinutes) ?? 0;

        var weightHistory = await _db.WeightRecords
            .Where(w => w.UserId == userId)
            .OrderByDescending(w => w.Date).Take(10).ToListAsync();

        var weeklyWater = await _db.WaterRecords
            .Where(w => w.UserId == userId && w.Date >= today.AddDays(-7))
            .ToListAsync();

        var recentExercise = await _db.ExerciseRecords
            .Where(e => e.UserId == userId)
            .OrderByDescending(e => e.Date).Take(5).ToListAsync();

        return Ok(new DashboardDto
        {
            LatestWeight = latestWeight?.Weight,
            TodayWater = todayWater,
            TodayExerciseMinutes = todayExercise,
            WeightHistory = weightHistory,
            WeeklyWater = weeklyWater,
            RecentExercise = recentExercise
        });
    }

    [HttpGet("weight")]
    public async Task<IActionResult> GetWeight()
    {
        var records = await _db.WeightRecords
            .Where(w => w.UserId == GetUserId())
            .OrderByDescending(w => w.Date).ToListAsync();
        return Ok(records);
    }

    [HttpPost("weight")]
    public async Task<IActionResult> AddWeight(WeightDto dto)
    {
        var record = new WeightRecord
        {
            UserId = GetUserId(),
            Weight = dto.Weight,
            Date = dto.Date,
            Note = dto.Note
        };
        _db.WeightRecords.Add(record);
        await _db.SaveChangesAsync();
        return Ok(record);
    }

    [HttpDelete("weight/{id}")]
    public async Task<IActionResult> DeleteWeight(int id)
    {
        var record = await _db.WeightRecords
            .FirstOrDefaultAsync(w => w.Id == id && w.UserId == GetUserId());
        if (record == null) return NotFound();
        _db.WeightRecords.Remove(record);
        await _db.SaveChangesAsync();
        return Ok();
    }

    [HttpGet("water")]
    public async Task<IActionResult> GetWater()
    {
        var records = await _db.WaterRecords
            .Where(w => w.UserId == GetUserId())
            .OrderByDescending(w => w.Date).ToListAsync();
        return Ok(records);
    }

    [HttpPost("water")]
    public async Task<IActionResult> AddWater(WaterDto dto)
    {
        var record = new WaterRecord
        {
            UserId = GetUserId(),
            Amount = dto.Amount,
            Date = dto.Date
        };
        _db.WaterRecords.Add(record);
        await _db.SaveChangesAsync();
        return Ok(record);
    }

    [HttpGet("exercise")]
    public async Task<IActionResult> GetExercise()
    {
        var records = await _db.ExerciseRecords
            .Where(e => e.UserId == GetUserId())
            .OrderByDescending(e => e.Date).ToListAsync();
        return Ok(records);
    }

    [HttpPost("exercise")]
    public async Task<IActionResult> AddExercise(ExerciseDto dto)
    {
        var record = new ExerciseRecord
        {
            UserId = GetUserId(),
            ActivityType = dto.ActivityType,
            DurationMinutes = dto.DurationMinutes,
            CaloriesBurned = dto.CaloriesBurned,
            Date = dto.Date,
            Note = dto.Note
        };
        _db.ExerciseRecords.Add(record);
        await _db.SaveChangesAsync();
        return Ok(record);
    }

    [HttpDelete("water/{id}")]
    public async Task<IActionResult> DeleteWater(int id)
    {
        var record = await _db.WaterRecords
            .FirstOrDefaultAsync(w => w.Id == id && w.UserId == GetUserId());
        if (record == null) return NotFound();
        _db.WaterRecords.Remove(record);
        await _db.SaveChangesAsync();
        return Ok();
    }

    [HttpDelete("exercise/{id}")]
    public async Task<IActionResult> DeleteExercise(int id)
    {
        var record = await _db.ExerciseRecords
            .FirstOrDefaultAsync(e => e.Id == id && e.UserId == GetUserId());
        if (record == null) return NotFound();
        _db.ExerciseRecords.Remove(record);
        await _db.SaveChangesAsync();
        return Ok();
    }
}
