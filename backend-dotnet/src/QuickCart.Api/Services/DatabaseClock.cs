namespace QuickCart.Api.Services;

public static class DatabaseClock
{
    /// <summary>
    /// The current UTC time truncated to microseconds, the precision Postgres
    /// stores, so a timestamp returned when something is created equals the
    /// one read back later.
    /// </summary>
    public static DateTimeOffset GetUtcNowForDatabase(this TimeProvider clock)
    {
        var now = clock.GetUtcNow();
        return now.AddTicks(-(now.Ticks % 10));
    }
}
