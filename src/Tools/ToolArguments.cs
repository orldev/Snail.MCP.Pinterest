using Snail.Sdk.Mcp.Hosting.Answers;

namespace Snail.MCP.Pinterest.Tools;

/// <summary>What is wrong with the arguments of a call, found before a request of the day's quota is spent on it.</summary>
internal static class ToolArguments
{
    /// <summary>The most items a page of Pinterest holds.</summary>
    /// <remarks>Pinterest API v5 reference, version 5.32.0: page_size is 1 to 250, 25 when not given.</remarks>
    public const int MostPageSize = 250;

    /// <summary>The items a page holds when the call does not say.</summary>
    public const int DefaultPageSize = 25;

    /// <summary>The longest id Pinterest gives; its ids are 18 or 19 digits today.</summary>
    private const int LongestId = 32;

    /// <summary>A refusal of the call as it is written.</summary>
    public static AnswerFailure Failed(string error, string hint) => Answer.Failed(error, hint, "arguments");

    /// <summary>Why a page cannot hold that many; null when it can.</summary>
    public static AnswerFailure? ProblemOfPageSize(int pageSize) =>
        pageSize is < 1 or > MostPageSize ? Failed($"pageSize is {pageSize}; a page holds 1 to {MostPageSize}.", $"Send pageSize from 1 to {MostPageSize}, or leave it out for {DefaultPageSize}.") : null;

    /// <summary>Why <paramref name="id"/> is not an id of Pinterest; null when it is one.</summary>
    /// <param name="name">The parameter that holds it.</param>
    /// <param name="id">What it holds.</param>
    public static AnswerFailure? ProblemOfId(string name, string? id) =>
        id is { Length: > 0 and <= LongestId } && id.All(char.IsAsciiDigit)
            ? null
            : Failed($"{name} is '{id}'; an id of Pinterest is digits only.", "Take the id from a list this server answered with.");

    /// <summary>Why a section cannot be named without its board; null when it can.</summary>
    public static AnswerFailure? ProblemOfSection(string? boardId, string? sectionId) =>
        sectionId is not null && boardId is null ? Failed("sectionId is given without boardId; a section is asked for through its board.", "Send the boardId the section belongs to as well.") : null;
}
