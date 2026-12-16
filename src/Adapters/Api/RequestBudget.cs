using System.Globalization;
using System.Net.Http.Headers;
using System.Text.Json;
using Snail.MCP.Pinterest.Configuration;
using Snail.MCP.Pinterest.Domain;
using Snail.Sdk.Mcp.Hosting.Answers;

namespace Snail.MCP.Pinterest.Adapters.Api;

/// <summary>The day's requests to Pinterest, counted in a file every session of this server shares, and the pause after a 429.</summary>
/// <remarks>
/// A stdio server is a process per session, so a count kept in memory would start from zero in every session and spend
/// a Trial app's 1000 requests several times over; the ledger is a file in the server's data folder. It is a guard and
/// not a bill: two sessions writing at the same moment may lose a request or two between them, and the file is replaced
/// whole by a rename, so a reader never sees half of it. The day is the UTC day, since Pinterest does not say which day it counts.
/// </remarks>
internal sealed class RequestBudget(PinterestSettings settings, string ledgerFile, TimeProvider time)
{
    /// <summary>How long to wait after a 429 that names no time.</summary>
    public static readonly TimeSpan DefaultPause = TimeSpan.FromMinutes(1);

    private const string DayFormat = "yyyy-MM-dd";

    private readonly Lock _gate = new();

    /// <summary>The ledger's place in <paramref name="dataDirectory"/>.</summary>
    public static string FileIn(string dataDirectory) => Path.Combine(dataDirectory, "requests.json");

    /// <summary>The day's count as it stands.</summary>
    public Quota Now()
    {
        lock (_gate)
            return QuotaOf(Load());
    }

    /// <summary>Counts one request, or says why none may be sent now.</summary>
    /// <returns>Null when the request is counted and may go; the refusal otherwise.</returns>
    public AnswerFailure? TryTake()
    {
        lock (_gate)
        {
            Ledger ledger = Load();
            Quota quota = QuotaOf(ledger);

            if (quota.PausedUntil is { } until)
                return PinterestFailures.Paused(until);

            if (quota.Left == 0)
                return PinterestFailures.Spent(quota);

            Save(ledger with { Used = ledger.Used + 1 });

            return null;
        }
    }

    /// <summary>Stops every request until the time Pinterest named, or for <see cref="DefaultPause"/> when it named none.</summary>
    /// <returns>When requests may go again.</returns>
    public DateTimeOffset Pause(RetryConditionHeaderValue? retryAfter)
    {
        DateTimeOffset now = time.GetUtcNow();
        DateTimeOffset until = retryAfter switch
        {
            { Delta: { } delta } => now + delta,
            { Date: { } date } => date,
            _ => now + DefaultPause
        };

        lock (_gate)
            Save(Load() with { PausedUntil = until });

        return until;
    }

    private Quota QuotaOf(Ledger ledger)
    {
        DateTimeOffset now = time.GetUtcNow();
        DateTimeOffset? pausedUntil = ledger.PausedUntil > now ? ledger.PausedUntil : null;
        int? budget = settings.HasBudget ? settings.DailyBudget : null;

        return new Quota(ledger.Used, budget, new DateTimeOffset(now.UtcDateTime.Date.AddDays(1), TimeSpan.Zero), pausedUntil);
    }

    private Ledger Load()
    {
        Ledger fresh = new(Today(), 0, null);

        if (!File.Exists(ledgerFile))
            return fresh;

        try
        {
            Ledger? read = JsonSerializer.Deserialize(File.ReadAllText(ledgerFile), PinterestJson.Default.Ledger);

            return read is not null && string.Equals(read.Day, fresh.Day, StringComparison.Ordinal) ? read : fresh with { PausedUntil = read?.PausedUntil };
        }
        catch (Exception failure) when (failure is JsonException or IOException)
        {
            return fresh;
        }
    }

    private void Save(Ledger ledger)
    {
        string written = $"{ledgerFile}.{Environment.ProcessId}";

        Directory.CreateDirectory(Path.GetDirectoryName(ledgerFile)!);
        File.WriteAllText(written, JsonSerializer.Serialize(ledger, PinterestJson.Default.Ledger));
        File.Move(written, ledgerFile, overwrite: true);
    }

    private string Today() => time.GetUtcNow().UtcDateTime.ToString(DayFormat, CultureInfo.InvariantCulture);
}
