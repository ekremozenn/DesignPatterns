namespace DesignPatterns.Creational.Singleton;

/// <summary>
/// Classic, thread-safe singleton using <see cref="Lazy{T}"/>.
/// In ASP.NET Core prefer <c>services.AddSingleton&lt;T&gt;()</c>: same lifetime, but testable and injectable.
/// </summary>
public sealed class AppSettings
{
    private static readonly Lazy<AppSettings> _instance = new(() => new AppSettings());

    public static AppSettings Instance => _instance.Value;

    // Counts constructor calls so tests can prove only one instance is ever created.
    internal static int CreatedCount;

    private AppSettings()
    {
        Interlocked.Increment(ref CreatedCount);
        LoadedAt = DateTimeOffset.UtcNow;
    }

    public DateTimeOffset LoadedAt { get; }
    public string Environment { get; init; } = "Production";
    public int MaxLoginAttempts { get; init; } = 5;
}
