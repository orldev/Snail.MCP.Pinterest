using Snail.MCP.Pinterest.Domain;
using Snail.Sdk.Mcp.Hosting.Answers;

namespace Snail.MCP.Pinterest.Application.Ports;

/// <summary>Pinterest API v5 as the tools ask it: every request is counted against the day's quota before it is sent.</summary>
/// <remarks>A list comes a page at a time: <c>bookmark</c> is the <see cref="Page{T}.Next"/> of the page before, null for the first.</remarks>
public interface IPinterest
{
    /// <summary>How much of the day's requests is spent, read without asking Pinterest.</summary>
    Quota Quota { get; }

    /// <summary>The account the token belongs to; costs one request.</summary>
    Task<Answer<Account>> GetAccountAsync(CancellationToken cancellationToken);

    /// <summary>A page of the account's boards; costs one request.</summary>
    Task<Answer<Page<Board>>> ListBoardsAsync(string? bookmark, int pageSize, CancellationToken cancellationToken);

    /// <summary>One board; costs one request.</summary>
    Task<Answer<Board>> GetBoardAsync(string boardId, CancellationToken cancellationToken);

    /// <summary>A page of the sections of a board; costs one request.</summary>
    Task<Answer<Page<Section>>> ListSectionsAsync(string boardId, string? bookmark, int pageSize, CancellationToken cancellationToken);

    /// <summary>A page of pins: of a section when <paramref name="sectionId"/> is given, of a board when only <paramref name="boardId"/> is, of the whole account when neither; costs one request.</summary>
    Task<Answer<Page<Pin>>> ListPinsAsync(string? boardId, string? sectionId, string? bookmark, int pageSize, CancellationToken cancellationToken);

    /// <summary>One pin; costs one request.</summary>
    Task<Answer<Pin>> GetPinAsync(string pinId, CancellationToken cancellationToken);
}
