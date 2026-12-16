using System.ComponentModel;
using System.Text.Json.Nodes;
using ModelContextProtocol.Protocol;
using ModelContextProtocol.Server;
using Snail.MCP.Pinterest.Application.Ports;
using Snail.MCP.Pinterest.Domain;
using Snail.Sdk.Mcp.Hosting.Answers;

namespace Snail.MCP.Pinterest.Tools;

/// <summary>The pins of the account, of a board or of a section, read a page at a time.</summary>
/// <param name="pinterest">The way to Pinterest.</param>
/// <param name="pictures">The way to the pictures of pins.</param>
[McpServerToolType]
public sealed class PinTools(IPinterest pinterest, IPictures pictures)
{
    /// <summary>Lists a page of pins.</summary>
    [McpServerTool(Name = "pinterest_list_pins", ReadOnly = true, Destructive = false, Idempotent = true, OpenWorld = true)]
    [Description(ToolDescriptions.ListPins)]
    public async Task<CallToolResult> ListPinsAsync(
        [Description(ToolDescriptions.PinsBoardId)] string? boardId = null,
        [Description(ToolDescriptions.SectionId)] string? sectionId = null,
        [Description(ToolDescriptions.Bookmark)] string? bookmark = null,
        [Description(ToolDescriptions.PageSize)] int pageSize = ToolArguments.DefaultPageSize,
        CancellationToken cancellationToken = default)
    {
        if (ProblemOf(boardId, sectionId, pageSize) is { } problem)
            return ToolAnswer.Failed(problem.As<Page<Pin>>());

        Answer<Page<Pin>> pins = await pinterest.ListPinsAsync(boardId, sectionId, bookmark, pageSize, cancellationToken);

        return ToolAnswer.From(pins, page => AnswerFields.Of(page, AnswerFields.Of, "There are no pins here."));
    }

    /// <summary>Reads one pin.</summary>
    [McpServerTool(Name = "pinterest_get_pin", ReadOnly = true, Destructive = false, Idempotent = true, OpenWorld = true)]
    [Description(ToolDescriptions.GetPin)]
    public async Task<CallToolResult> GetPinAsync(
        [Description(ToolDescriptions.PinId)] string pinId,
        CancellationToken cancellationToken = default)
    {
        if (ToolArguments.ProblemOfId(nameof(pinId), pinId) is { } problem)
            return ToolAnswer.Failed(problem.As<Pin>());

        Answer<Pin> pin = await pinterest.GetPinAsync(pinId, cancellationToken);

        return ToolAnswer.From(pin, AnswerFields.Of);
    }

    /// <summary>Shows one pin: its fields and its picture, to look at.</summary>
    [McpServerTool(Name = "pinterest_view_pin", ReadOnly = true, Destructive = false, Idempotent = true, OpenWorld = true)]
    [Description(ToolDescriptions.ViewPin)]
    public async Task<CallToolResult> ViewPinAsync(
        [Description(ToolDescriptions.PinId)] string pinId,
        CancellationToken cancellationToken = default)
    {
        if (ToolArguments.ProblemOfId(nameof(pinId), pinId) is { } problem)
            return ToolAnswer.Failed(problem.As<Pin>());

        Answer<Pin> read = await pinterest.GetPinAsync(pinId, cancellationToken);

        if (!read.TryGet(out Pin? pin))
            return ToolAnswer.Failed(read);

        JsonObject fields = AnswerFields.Of(pin);

        if (pin.Preview is not { } preview)
        {
            fields["note"] = "The pin has no picture to show.";

            return ToolAnswer.Ok(fields);
        }

        Answer<PictureContent> fetched = await pictures.GetAsync(preview, cancellationToken);

        if (!fetched.TryGet(out PictureContent? picture))
            return ToolAnswer.Failed(fetched);

        fields["shown"] = AnswerFields.Of(preview);

        return ToolAnswer.Ok(fields).WithImage(picture.Bytes, picture.MimeType);
    }

    private static AnswerFailure? ProblemOf(string? boardId, string? sectionId, int pageSize) =>
        (boardId is null ? null : ToolArguments.ProblemOfId(nameof(boardId), boardId))
        ?? (sectionId is null ? null : ToolArguments.ProblemOfId(nameof(sectionId), sectionId))
        ?? ToolArguments.ProblemOfSection(boardId, sectionId)
        ?? ToolArguments.ProblemOfPageSize(pageSize);
}
