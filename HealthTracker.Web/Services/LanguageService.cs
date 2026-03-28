namespace HealthTracker.Web.Services;

public class LanguageService
{
    public bool IsThai { get; private set; } = true;
    public event Action? OnChange;

    public void Toggle()
    {
        IsThai = !IsThai;
        OnChange?.Invoke();
    }

    public string T(string thai, string english) => IsThai ? thai : english;
}
