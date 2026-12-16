using System.Net;

namespace Snail.MCP.Pinterest.Tests;

/// <summary>The day's count lives in a file, so a new session goes on from where the last one stopped, and a new day starts from zero.</summary>
public sealed class RequestBudgetTests
{
    private const string AccountBody = """{"username":"snail"}""";

    private static readonly DateTimeOffset LateEvening = new(2026, 12, 16, 23, 30, 0, TimeSpan.Zero);

    [Fact]
    public async Task Now_TheNextDay_StartsFromZero()
    {
        StandingClock clock = new(LateEvening);
        using ClientOnStand stand = new(new StandInPinterest(StandInPinterest.Json(HttpStatusCode.OK, AccountBody)), clock);
        await stand.Client.GetAccountAsync(CancellationToken.None);

        clock.Now = LateEvening.AddHours(1);

        Assert.Equal(0, stand.Budget.Now().Used);
    }

    [Fact]
    public void Now_Anytime_ResetsAtTheNextUtcMidnight()
    {
        using ClientOnStand stand = new(new StandInPinterest(), new StandingClock(LateEvening));

        Assert.Equal(new DateTimeOffset(2026, 12, 17, 0, 0, 0, TimeSpan.Zero), stand.Budget.Now().ResetsAt);
    }

    [Fact]
    public void Pause_WithoutATimeNamed_WaitsTheDefault()
    {
        using ClientOnStand stand = new(new StandInPinterest(), new StandingClock(LateEvening));

        DateTimeOffset until = stand.Budget.Pause(null);

        Assert.Equal(LateEvening + Adapters.Api.RequestBudget.DefaultPause, until);
    }
}
