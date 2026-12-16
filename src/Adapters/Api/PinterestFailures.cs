using System.Net;
using System.Text.Json;
using Snail.MCP.Pinterest.Configuration;
using Snail.MCP.Pinterest.Domain;
using Snail.Sdk.Mcp.Hosting;
using Snail.Sdk.Mcp.Hosting.Answers;

namespace Snail.MCP.Pinterest.Adapters.Api;

/// <summary>What goes wrong between this server and Pinterest, as answers a model can act on.</summary>
/// <remarks>The types a failure carries are the words the server's instructions list, so a model can branch on them.</remarks>
internal static class PinterestFailures
{
    /// <summary>Every type a failure of this server carries.</summary>
    public static readonly IReadOnlyList<string> Types = ["arguments", "notConfigured", "unauthorized", "forbidden", "notFound", "rateLimited", "quotaSpent", "refused", "unavailable", "unreachable", "unreadable"];

    /// <summary>No token is set.</summary>
    public static AnswerFailure NotConfigured => Answer.Failed("No Pinterest token is set.", PinterestSettings.WhatToSet, "notConfigured");

    /// <summary>Pinterest answered with a body this server cannot read.</summary>
    public static AnswerFailure Unreadable => Answer.Failed("Pinterest answered with a body this server cannot read.", "Call pinterest_diagnose; if it answers, the API has changed under this server.", "unreadable");

    /// <summary>Whether a failure is one of the way to Pinterest or of its answer; a cancellation the caller asked for is not.</summary>
    public static bool IsOf(Exception failure, CancellationToken cancellationToken) =>
        failure is HttpRequestException or JsonException
        || (failure is OperationCanceledException && !cancellationToken.IsCancellationRequested);

    /// <summary>Such a failure as an answer.</summary>
    public static AnswerFailure Of(Exception failure) => failure switch
    {
        JsonException => Unreadable,
        OperationCanceledException => Answer.Failed("Pinterest did not answer in time.", "Call pinterest_diagnose: it says whether Pinterest answers at all.", "unreachable"),
        _ => Answer.Failed($"Pinterest cannot be reached: {failure.Message}", "Check the connection, then call pinterest_diagnose.", "unreachable")
    };

    /// <summary>A refusal of Pinterest as an answer, with its own words.</summary>
    public static AnswerFailure Of(HttpStatusCode status, string said) => status switch
    {
        HttpStatusCode.Unauthorized => Answer.Failed($"Pinterest does not accept the token: {said}", $"The token has expired or is not the account's. {PinterestSettings.WhatToSet}", "unauthorized"),
        HttpStatusCode.Forbidden => Answer.Failed($"Pinterest refuses this to the token: {said}", "The token lacks a scope this call needs, or the app's access tier does not allow it; generate a token with the scope and say which tier the app has.", "forbidden"),
        HttpStatusCode.NotFound => Answer.Failed($"Pinterest has no such thing: {said}", "Check the id; list what there is first.", "notFound"),
        >= HttpStatusCode.InternalServerError => Answer.Failed($"Pinterest failed on its side ({(int)status}): {said}", "Try again in a few minutes.", "unavailable"),
        _ => Answer.Failed($"Pinterest refused the request ({(int)status}): {said}", "Read Pinterest's words and fix the call.", "refused")
    };

    /// <summary>Pinterest answered 429 and asked to wait.</summary>
    public static AnswerFailure RateLimited(string said, DateTimeOffset until) =>
        Answer.Failed($"Pinterest limits the requests of this app: {said}", $"No request goes out until {ToolAnswer.Moment(until)}; pinterest_diagnose shows the quota.", "rateLimited");

    /// <summary>A pause after a 429 still stands.</summary>
    public static AnswerFailure Paused(DateTimeOffset until) =>
        Answer.Failed($"Pinterest asked for no requests until {ToolAnswer.Moment(until)}.", "Wait until then; pinterest_diagnose shows the quota without spending it.", "rateLimited");

    /// <summary>The day's budget is spent.</summary>
    public static AnswerFailure Spent(Quota quota) =>
        Answer.Failed($"Today's {quota.Budget} requests to Pinterest are spent.", $"The count starts again at {ToolAnswer.Moment(quota.ResetsAt)}; with Standard access raise {SettingOfBudget}.", "quotaSpent");

    private static string SettingOfBudget => ServerSettings.NameOfSetting(PinterestSettings.Name, nameof(PinterestSettings.DailyBudget));
}
