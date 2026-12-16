using System.ComponentModel;
using ModelContextProtocol.Protocol;
using ModelContextProtocol.Server;
using Snail.MCP.Pinterest.Application.Ports;
using Snail.MCP.Pinterest.Domain;
using Snail.Sdk.Mcp.Hosting.Answers;

namespace Snail.MCP.Pinterest.Tools;

/// <summary>The boards of the account and their sections, read a page at a time.</summary>
/// <param name="pinterest">The way to Pinterest.</param>
[McpServerToolType]
public sealed class BoardTools(IPinterest pinterest)
{
    /// <summary>Lists a page of the account's boards.</summary>
    [McpServerTool(Name = "pinterest_list_boards", ReadOnly = true, Destructive = false, Idempotent = true, OpenWorld = true)]
    [Description(ToolDescriptions.ListBoards)]
    public async Task<CallToolResult> ListBoardsAsync(
        [Description(ToolDescriptions.Bookmark)] string? bookmark = null,
        [Description(ToolDescriptions.PageSize)] int pageSize = ToolArguments.DefaultPageSize,
        CancellationToken cancellationToken = default)
    {
        if (ToolArguments.ProblemOfPageSize(pageSize) is { } problem)
            return ToolAnswer.Failed(problem.As<Page<Board>>());

        Answer<Page<Board>> boards = await pinterest.ListBoardsAsync(bookmark, pageSize, cancellationToken);

        return ToolAnswer.From(boards, page => AnswerFields.Of(page, AnswerFields.Of, "The account has no boards."));
    }

    /// <summary>Reads one board.</summary>
    [McpServerTool(Name = "pinterest_get_board", ReadOnly = true, Destructive = false, Idempotent = true, OpenWorld = true)]
    [Description(ToolDescriptions.GetBoard)]
    public async Task<CallToolResult> GetBoardAsync(
        [Description(ToolDescriptions.BoardId)] string boardId,
        CancellationToken cancellationToken = default)
    {
        if (ToolArguments.ProblemOfId(nameof(boardId), boardId) is { } problem)
            return ToolAnswer.Failed(problem.As<Board>());

        Answer<Board> board = await pinterest.GetBoardAsync(boardId, cancellationToken);

        return ToolAnswer.From(board, AnswerFields.Of);
    }

    /// <summary>Lists a page of the sections of a board.</summary>
    [McpServerTool(Name = "pinterest_list_sections", ReadOnly = true, Destructive = false, Idempotent = true, OpenWorld = true)]
    [Description(ToolDescriptions.ListSections)]
    public async Task<CallToolResult> ListSectionsAsync(
        [Description(ToolDescriptions.BoardId)] string boardId,
        [Description(ToolDescriptions.Bookmark)] string? bookmark = null,
        [Description(ToolDescriptions.PageSize)] int pageSize = ToolArguments.DefaultPageSize,
        CancellationToken cancellationToken = default)
    {
        if ((ToolArguments.ProblemOfId(nameof(boardId), boardId) ?? ToolArguments.ProblemOfPageSize(pageSize)) is { } problem)
            return ToolAnswer.Failed(problem.As<Page<Section>>());

        Answer<Page<Section>> sections = await pinterest.ListSectionsAsync(boardId, bookmark, pageSize, cancellationToken);

        return ToolAnswer.From(sections, page => AnswerFields.Of(page, AnswerFields.Of, "The board has no sections; its pins are on the board itself."));
    }
}
