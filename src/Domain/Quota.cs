namespace Snail.MCP.Pinterest.Domain;

/// <summary>How much of the day's requests this server has spent, and whether Pinterest asked it to wait.</summary>
/// <param name="Used">Requests sent since the day began.</param>
/// <param name="Budget">The most requests a day; null when they are counted without a limit.</param>
/// <param name="ResetsAt">When the day ends and the count starts again, in UTC.</param>
/// <param name="PausedUntil">Until when Pinterest asked for no more requests after answering 429; null when it did not.</param>
public sealed record Quota(int Used, int? Budget, DateTimeOffset ResetsAt, DateTimeOffset? PausedUntil)
{
    /// <summary>Requests left today; null when they are counted without a limit.</summary>
    public int? Left => Budget is { } budget ? Math.Max(0, budget - Used) : null;
}
