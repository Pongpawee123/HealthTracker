using HealthTracker.Shared.DTOs;
using HealthTracker.Shared.Models;
using System.Net.Http.Json;

namespace HealthTracker.Web.Services;

public class HealthService
{
    private readonly HttpClient _http;
    public HealthService(HttpClient http) => _http = http;


    public async Task<DashboardDto?> GetDashboardAsync()
        => await _http.GetFromJsonAsync<DashboardDto>("api/health/dashboard");

    public async Task<List<WeightRecord>> GetWeightAsync()
        => await _http.GetFromJsonAsync<List<WeightRecord>>("api/health/weight") ?? new();

    public async Task<bool> AddWeightAsync(WeightDto dto)
    {
        var res = await _http.PostAsJsonAsync("api/health/weight", dto);
        return res.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteWeightAsync(int id)
    {
        var res = await _http.DeleteAsync($"api/health/weight/{id}");
        return res.IsSuccessStatusCode;
    }

    public async Task DeleteWaterAsync(int id)
    => await _http.DeleteAsync($"api/health/water/{id}");

    public async Task DeleteExerciseAsync(int id)
        => await _http.DeleteAsync($"api/health/exercise/{id}");

    public async Task<List<WaterRecord>> GetWaterAsync()
        => await _http.GetFromJsonAsync<List<WaterRecord>>("api/health/water") ?? new();

    public async Task<bool> AddWaterAsync(WaterDto dto)
    {
        var res = await _http.PostAsJsonAsync("api/health/water", dto);
        return res.IsSuccessStatusCode;
    }

    public async Task<List<ExerciseRecord>> GetExerciseAsync()
        => await _http.GetFromJsonAsync<List<ExerciseRecord>>("api/health/exercise") ?? new();

    public async Task<bool> AddExerciseAsync(ExerciseDto dto)
    {
        var res = await _http.PostAsJsonAsync("api/health/exercise", dto);
        return res.IsSuccessStatusCode;
    }
}
