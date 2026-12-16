using System.Text.Json.Nodes;
using Snail.MCP.Pinterest.Domain;
using Snail.Sdk.Mcp.Hosting.Answers;

namespace Snail.MCP.Pinterest.Tools;

/// <summary>The fields of an answer's data, an overload per record of the domain.</summary>
internal static class AnswerFields
{
    /// <summary>The account as a model reads it.</summary>
    public static JsonObject Of(Account account) => new()
    {
        ["username"] = account.Username,
        ["kind"] = account.Kind,
        ["boards"] = account.Boards,
        ["pins"] = account.Pins,
        ["followers"] = account.Followers,
        ["monthlyViews"] = account.MonthlyViews
    };

    /// <summary>The day's requests as a model reads them.</summary>
    public static JsonObject Of(Quota quota) => new()
    {
        ["used"] = quota.Used,
        ["budget"] = quota.Budget,
        ["left"] = quota.Left,
        ["resetsAt"] = ToolAnswer.Moment(quota.ResetsAt),
        ["pausedUntil"] = quota.PausedUntil is { } until ? ToolAnswer.Moment(until) : null
    };
}
