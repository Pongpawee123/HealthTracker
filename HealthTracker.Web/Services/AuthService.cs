using Blazored.LocalStorage;
using HealthTracker.Shared.DTOs;
using System.Net.Http.Json;

namespace HealthTracker.Web.Services;

public class AuthService
{
    private readonly HttpClient _http;
    private readonly ILocalStorageService _storage;

    public AuthService(HttpClient http, ILocalStorageService storage)
    {
        _http = http;
        _storage = storage;
    }

    public async Task<bool> LoginAsync(LoginDto dto)
    {
        var response = await _http.PostAsJsonAsync("api/auth/login", dto);
        if (!response.IsSuccessStatusCode) return false;
        var result = await response.Content.ReadFromJsonAsync<AuthResponseDto>();
        if (result == null) return false;
        await _storage.SetItemAsync("token", result.Token);
        await _storage.SetItemAsync("username", result.Username);
        await _storage.SetItemAsync("role", result.Role);
        await _storage.SetItemAsync("userId", result.UserId);
        _http.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", result.Token);
        return true;
    }

    public async Task<bool> RegisterAsync(RegisterDto dto)
    {
        var response = await _http.PostAsJsonAsync("api/auth/register", dto);
        return response.IsSuccessStatusCode;
    }

    public async Task LogoutAsync()
    {
        await _storage.RemoveItemAsync("token");
        await _storage.RemoveItemAsync("username");
        await _storage.RemoveItemAsync("role");
        _http.DefaultRequestHeaders.Authorization = null;
    }

 
    public async Task<bool> IsAuthenticatedAsync()
    {
        try
        {
            var token = await _storage.GetItemAsync<string>("token");
            return !string.IsNullOrEmpty(token);
        }
        catch
        {
            return false;
        }
    }

    public async Task<string> GetUsernameAsync()
    {
        try { return await _storage.GetItemAsync<string>("username") ?? ""; }
        catch { return ""; }
    }

    public async Task<string> GetRoleAsync()
        => await _storage.GetItemAsync<string>("role") ?? "";

    public async Task InitializeAsync()
    {
        try
        {
            var token = await _storage.GetItemAsync<string>("token");
            if (!string.IsNullOrEmpty(token))
                _http.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
        }
        catch { }
    }
}
