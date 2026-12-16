using System.Net;
using Snail.MCP.Pinterest.Domain;
using Snail.Sdk.Mcp.Hosting.Answers;

namespace Snail.MCP.Pinterest.Tests;

/// <summary>The way to Pinterest: what it answers becomes an answer, and the quota is guarded before anything is sent.</summary>
public sealed class PinterestClientTests
{
    private const string AccountBody = """{"username":"snail","account_type":"BUSINESS","board_count":12,"pin_count":480,"follower_count":31,"monthly_views":2048}""";

    private static readonly DateTimeOffset Noon = new(2026, 12, 16, 12, 0, 0, TimeSpan.Zero);

    [Fact]
    public async Task GetAccount_WhenPinterestAnswers_ReadsTheAccount()
    {
        using ClientOnStand stand = new(new StandInPinterest(StandInPinterest.Json(HttpStatusCode.OK, AccountBody)), new StandingClock(Noon));

        Answer<Account> account = await stand.Client.GetAccountAsync(CancellationToken.None);

        Assert.Equal(new Account("snail", "BUSINESS", 12, 480, 31, 2048), account.Value);
    }

    [Fact]
    public async Task GetAccount_AskedOnce_SpendsOneRequest()
    {
        using ClientOnStand stand = new(new StandInPinterest(StandInPinterest.Json(HttpStatusCode.OK, AccountBody)), new StandingClock(Noon));

        await stand.Client.GetAccountAsync(CancellationToken.None);

        Assert.Equal(1, stand.Client.Quota.Used);
    }

    [Fact]
    public async Task GetAccount_WithATokenPinterestRefuses_IsUnauthorizedInItsWords()
    {
        using ClientOnStand stand = new(new StandInPinterest(StandInPinterest.Json(HttpStatusCode.Unauthorized, """{"code":2,"message":"Authentication failed."}""")), new StandingClock(Noon));

        Answer<Account> account = await stand.Client.GetAccountAsync(CancellationToken.None);

        Assert.Equal(("unauthorized", true), (account.Type, account.Error!.Contains("Authentication failed.", StringComparison.Ordinal)));
    }

    [Fact]
    public async Task GetAccount_WithoutAToken_SendsNothing()
    {
        StandInPinterest pinterest = new();
        using ClientOnStand stand = new(pinterest, new StandingClock(Noon), token: "");

        Answer<Account> account = await stand.Client.GetAccountAsync(CancellationToken.None);

        Assert.Equal(("notConfigured", 0), (account.Type, pinterest.Requests.Count));
    }

    /// <summary>After a 429 nothing goes out until the time Pinterest named: one more request would only stretch the limit.</summary>
    [Fact]
    public async Task GetAccount_AfterA429_SendsNothingUntilThePauseEnds()
    {
        HttpResponseMessage limited = StandInPinterest.Json(HttpStatusCode.TooManyRequests, """{"code":8,"message":"Rate limit exceeded."}""");
        limited.Headers.RetryAfter = new(TimeSpan.FromMinutes(5));
        StandInPinterest pinterest = new(limited);
        using ClientOnStand stand = new(pinterest, new StandingClock(Noon));

        await stand.Client.GetAccountAsync(CancellationToken.None);
        Answer<Account> second = await stand.Client.GetAccountAsync(CancellationToken.None);

        Assert.Equal(("rateLimited", 1), (second.Type, pinterest.Requests.Count));
    }

    [Fact]
    public async Task GetAccount_WithTheDaySpent_SendsNothing()
    {
        StandInPinterest pinterest = new(StandInPinterest.Json(HttpStatusCode.OK, AccountBody));
        using ClientOnStand stand = new(pinterest, new StandingClock(Noon), budget: 1);

        await stand.Client.GetAccountAsync(CancellationToken.None);
        Answer<Account> second = await stand.Client.GetAccountAsync(CancellationToken.None);

        Assert.Equal(("quotaSpent", 1), (second.Type, pinterest.Requests.Count));
    }

    [Fact]
    public async Task GetAccount_WithABodyThatIsNotJson_IsUnreadable()
    {
        using ClientOnStand stand = new(new StandInPinterest(StandInPinterest.Json(HttpStatusCode.OK, "<html>")), new StandingClock(Noon));

        Answer<Account> account = await stand.Client.GetAccountAsync(CancellationToken.None);

        Assert.Equal("unreadable", account.Type);
    }
}
