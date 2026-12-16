using System.Text.Json;
using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;
using Snail.MCP.Pinterest.Adapters.Api;
using Snail.MCP.Pinterest.Extensions;
using Snail.MCP.Pinterest.Tools;
using Snail.Sdk.Mcp.Testing;

namespace Snail.MCP.Pinterest.Tests;

/// <summary>The server as a program, started the way a client starts it: the build beside the tests, or the one SNAIL_PINTEREST_SERVER names.</summary>
public sealed class StdioContractTests
{
    private const string Assembly = "Snail.MCP.Pinterest";

    private const string Variable = "SNAIL_PINTEREST_SERVER";

    [Fact]
    public async Task Tools_AsListed_KeepTheGuardRules()
    {
        await using McpClient client = await ServerProgram.StartAsync(Assembly, Variable);

        IList<McpClientTool> listed = await client.ListToolsAsync();

        Assert.Empty(ToolGuards.Problems(listed.Select(tool => tool.ProtocolTool)));
    }

    /// <summary>A client knows the server by the command a person types to start it.</summary>
    [Fact]
    public async Task Initialize_AsAProgram_NamesTheServerByItsCommand()
    {
        await using McpClient client = await ServerProgram.StartAsync(Assembly, Variable);

        Assert.Equal("s3l-mcp-pinterest", client.ServerInfo?.Name);
    }

    [Fact]
    public async Task Diagnose_AsAProgram_ReportsTheQuota()
    {
        await using McpClient client = await ServerProgram.StartAsync(Assembly, Variable);

        CallToolResult answer = await client.CallToolAsync("pinterest_diagnose", new Dictionary<string, object?>());

        Assert.True(answer.IsOk(), answer.Text());
        Assert.NotNull(answer.Data()!["quota"]);
    }

    [Theory]
    [InlineData("pinterest_list_boards", "pageSize", 251)]
    [InlineData("pinterest_list_boards", "pageSize", 0)]
    [InlineData("pinterest_get_board", "boardId", "../user_account")]
    [InlineData("pinterest_list_pins", "sectionId", "3")]
    [InlineData("pinterest_view_pin", "pinId", "")]
    public async Task Reading_WithWhatCannotBeAsked_IsRefusedForItsArguments(string tool, string parameter, object value)
    {
        await using McpClient client = await ServerProgram.StartAsync(Assembly, Variable);

        CallToolResult refused = await client.CallToolAsync(tool, new Dictionary<string, object?> { [parameter] = value });

        Assert.Equal("arguments", refused.Type());
    }

    /// <summary>A limit written in a description drifts from the one in code; the words are held to the constant.</summary>
    [Fact]
    public async Task PageSize_AsListed_NamesTheMost()
    {
        await using McpClient client = await ServerProgram.StartAsync(Assembly, Variable);

        IList<McpClientTool> listed = await client.ListToolsAsync();
        JsonElement pageSize = listed.Single(tool => string.Equals(tool.Name, "pinterest_list_pins", StringComparison.Ordinal)).ProtocolTool.InputSchema.GetProperty("properties").GetProperty("pageSize");

        Assert.Contains($"1 to {ToolArguments.MostPageSize}", pageSize.GetProperty("description").GetString(), StringComparison.Ordinal);
    }

    /// <summary>A model branches on the type of a failure, so the instructions name every type the server answers with.</summary>
    [Fact]
    public void Instructions_NameEveryFailureType()
    {
        IReadOnlyList<string> unnamed = [.. PinterestFailures.Types.Where(type => !ServerRegistration.Instructions.Contains(type, StringComparison.Ordinal))];

        Assert.Empty(unnamed);
    }
}
