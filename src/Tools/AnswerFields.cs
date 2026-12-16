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

    /// <summary>A board as a model reads it.</summary>
    public static JsonObject Of(Board board) => new()
    {
        ["id"] = board.Id,
        ["name"] = board.Name,
        ["description"] = board.Description,
        ["privacy"] = board.Privacy,
        ["pins"] = board.Pins,
        ["followers"] = board.Followers,
        ["collaborators"] = board.Collaborators,
        ["cover"] = board.Cover,
        ["createdAt"] = board.CreatedAt,
        ["pinsModifiedAt"] = board.PinsModifiedAt
    };

    /// <summary>A section as a model reads it.</summary>
    public static JsonObject Of(Section section) => new()
    {
        ["id"] = section.Id,
        ["name"] = section.Name
    };

    /// <summary>A pin as a model reads it.</summary>
    public static JsonObject Of(Pin pin) => new()
    {
        ["id"] = pin.Id,
        ["title"] = pin.Title,
        ["description"] = pin.Description,
        ["altText"] = pin.AltText,
        ["link"] = pin.Link,
        ["boardId"] = pin.BoardId,
        ["sectionId"] = pin.SectionId,
        ["createdAt"] = pin.CreatedAt,
        ["mediaType"] = pin.MediaType,
        ["dominantColor"] = pin.DominantColor,
        ["picture"] = pin.Picture?.Url,
        ["isOwner"] = pin.IsOwner
    };

    /// <summary>A picture as a model reads it.</summary>
    public static JsonObject Of(Picture picture) => new()
    {
        ["url"] = picture.Url,
        ["width"] = picture.Width,
        ["height"] = picture.Height
    };

    /// <summary>A page as a model reads it: its items, the bookmark of the next page, and what an empty page means.</summary>
    /// <param name="page">The page.</param>
    /// <param name="item">The fields of one item.</param>
    /// <param name="empty">What an empty first page says about the account.</param>
    public static JsonObject Of<T>(Page<T> page, Func<T, JsonObject> item, string empty)
    {
        JsonArray items = [.. page.Items.Select(item)];
        JsonObject fields = new()
        {
            ["items"] = items,
            ["count"] = page.Items.Count,
            ["next"] = page.Next
        };

        if (page.Items.Count == 0)
            fields["note"] = empty;

        return fields;
    }
}
