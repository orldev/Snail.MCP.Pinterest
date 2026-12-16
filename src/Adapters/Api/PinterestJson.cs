using System.Text.Json.Serialization;
using Snail.MCP.Pinterest.Domain;

namespace Snail.MCP.Pinterest.Adapters.Api;

/// <summary>The JSON of Pinterest API v5 and of the request ledger, generated: a native build looks nothing up at run time.</summary>
[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.SnakeCaseLower)]
[JsonSerializable(typeof(AccountWire))]
[JsonSerializable(typeof(BoardWire))]
[JsonSerializable(typeof(PinWire))]
[JsonSerializable(typeof(PageWire<BoardWire>))]
[JsonSerializable(typeof(PageWire<SectionWire>))]
[JsonSerializable(typeof(PageWire<PinWire>))]
[JsonSerializable(typeof(ErrorWire))]
[JsonSerializable(typeof(Ledger))]
internal sealed partial class PinterestJson : JsonSerializerContext;

/// <summary>The body of <c>GET /user_account</c>, the fields this server reads.</summary>
internal sealed record AccountWire(string? Username, string? AccountType, int? BoardCount, int? PinCount, int? FollowerCount, long? MonthlyViews)
{
    public Account ToAccount() => new(Username ?? "", AccountType ?? "", BoardCount ?? 0, PinCount ?? 0, FollowerCount ?? 0, MonthlyViews >= 0 ? MonthlyViews : null);
}

/// <summary>A page of a list: what it holds and the bookmark of the next.</summary>
internal sealed record PageWire<T>(List<T>? Items, string? Bookmark)
{
    public Page<TDomain> ToPage<TDomain>(Func<T, TDomain> map)
    {
        List<TDomain> items = [.. (Items ?? []).Select(map)];

        return new Page<TDomain>(items, string.IsNullOrEmpty(Bookmark) ? null : Bookmark);
    }
}

/// <summary>A board as Pinterest writes it.</summary>
internal sealed record BoardWire(
    string Id,
    string? Name,
    string? Description,
    string? Privacy,
    int? PinCount,
    int? FollowerCount,
    int? CollaboratorCount,
    string? CreatedAt,
    string? BoardPinsModifiedAt,
    BoardMediaWire? Media)
{
    public Board ToBoard() => new(Id, Name ?? "", Description ?? "", Privacy ?? "", PinCount ?? 0, FollowerCount ?? 0, CollaboratorCount ?? 0, Media?.ImageCoverUrl, CreatedAt, BoardPinsModifiedAt);
}

/// <summary>The pictures of a board.</summary>
internal sealed record BoardMediaWire(string? ImageCoverUrl);

/// <summary>A section as Pinterest writes it.</summary>
internal sealed record SectionWire(string Id, string? Name)
{
    public Section ToSection() => new(Id, Name ?? "");
}

/// <summary>A pin as Pinterest writes it.</summary>
internal sealed record PinWire(
    string Id,
    string? Title,
    string? Description,
    string? AltText,
    string? Link,
    string? BoardId,
    string? BoardSectionId,
    string? CreatedAt,
    string? DominantColor,
    bool? IsOwner,
    PinMediaWire? Media)
{
    public Pin ToPin() => new(
        Id,
        Title ?? "",
        Description ?? "",
        AltText ?? "",
        string.IsNullOrEmpty(Link) ? null : Link,
        BoardId ?? "",
        BoardSectionId,
        CreatedAt,
        Media?.MediaType ?? "",
        DominantColor,
        Media?.Picture(PinMediaWire.Largest),
        Media?.Picture(PinMediaWire.ToLookAt),
        IsOwner ?? false);
}

/// <summary>What a pin shows: one picture in sizes, a video with its cover, or several of either.</summary>
internal sealed record PinMediaWire(string? MediaType, Dictionary<string, ImageWire>? Images, string? CoverImageUrl, int? Width, int? Height, List<PinMediaWire>? Items)
{
    /// <summary>The sizes from the largest down, as the API reference lists them for every image pin.</summary>
    public static readonly IReadOnlyList<string> Largest = ["1200x", "600x", "400x300", "150x150"];

    /// <summary>The size to look at first: 600 pixels wide shows a pin whole at a tenth of the bytes of the largest.</summary>
    public static readonly IReadOnlyList<string> ToLookAt = ["600x", "1200x", "400x300", "150x150"];

    public Picture? Picture(IReadOnlyList<string> sizes)
    {
        ImageWire? found = sizes.Select(size => Images?.GetValueOrDefault(size)).FirstOrDefault(image => !string.IsNullOrEmpty(image?.Url));

        if (found is not null)
            return new Picture(found.Url!, found.Width ?? 0, found.Height ?? 0);

        if (!string.IsNullOrEmpty(CoverImageUrl))
            return new Picture(CoverImageUrl, Width ?? 0, Height ?? 0);

        return Items?.Select(item => item.Picture(sizes)).FirstOrDefault(picture => picture is not null);
    }
}

/// <summary>One size of a picture.</summary>
internal sealed record ImageWire(string? Url, int? Width, int? Height);

/// <summary>The body Pinterest refuses with: its own code and its words.</summary>
internal sealed record ErrorWire(int? Code, string? Message);

/// <summary>What the request ledger keeps between sessions: the day, the requests sent in it and a pause Pinterest asked for.</summary>
/// <param name="Day">The UTC day counted, as yyyy-MM-dd.</param>
/// <param name="Used">Requests sent that day.</param>
/// <param name="PausedUntil">Until when to send nothing; null when no pause stands.</param>
internal sealed record Ledger(string Day, int Used, DateTimeOffset? PausedUntil);
