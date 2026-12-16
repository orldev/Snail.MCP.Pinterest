using System.ComponentModel;
using System.Reflection;
using System.Text.Json.Nodes;
using ModelContextProtocol.Protocol;
using ModelContextProtocol.Server;
using Snail.MCP.Pinterest.Application.Ports;
using Snail.MCP.Pinterest.Configuration;
using Snail.MCP.Pinterest.Domain;
using Snail.Sdk.Mcp.Hosting.Answers;

namespace Snail.MCP.Pinterest.Tools;

/// <summary>The state of this server, of its quota and of the account behind its token.</summary>
/// <param name="settings">The token, the address and the budget.</param>
/// <param name="pinterest">The way to Pinterest.</param>
[McpServerToolType]
public sealed class DiagnosticsTools(PinterestSettings settings, IPinterest pinterest)
{
    /// <summary>Reports this server and its quota, and whether Pinterest accepts the token and for which account.</summary>
    /// <remarks>A token Pinterest refuses is a finding and not a failure: this is the tool that says so.</remarks>
    [McpServerTool(Name = "pinterest_diagnose", ReadOnly = true, Destructive = false, Idempotent = true, OpenWorld = true)]
    [Description(ToolDescriptions.Diagnose)]
    public async Task<CallToolResult> DiagnoseAsync(CancellationToken cancellationToken = default)
    {
        AssemblyName assembly = typeof(DiagnosticsTools).Assembly.GetName();
        JsonObject state = new()
        {
            ["server"] = assembly.Name,
            ["version"] = assembly.Version?.ToString(3),
            ["runtime"] = Environment.Version.ToString(),
            ["api"] = settings.Address.ToString(),
            ["isSandbox"] = settings.IsSandbox,
            ["account"] = null,
            ["quota"] = null,
            ["problem"] = null
        };

        if (!settings.HasToken)
            state["problem"] = PinterestSettings.WhatToSet;
        else
            await DescribeAccountAsync(state, cancellationToken);

        state["quota"] = AnswerFields.Of(pinterest.Quota);

        return ToolAnswer.Ok(state);
    }

    private async Task DescribeAccountAsync(JsonObject state, CancellationToken cancellationToken)
    {
        Answer<Account> account = await pinterest.GetAccountAsync(cancellationToken);

        if (account.TryGet(out Account? found))
            state["account"] = AnswerFields.Of(found);
        else
            state["problem"] = $"{account.Error} {account.Hint}".TrimEnd();
    }
}
