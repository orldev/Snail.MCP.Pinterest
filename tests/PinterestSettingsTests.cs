using System.Collections;
using Snail.MCP.Pinterest.Configuration;
using Snail.Sdk.Mcp.Hosting;

namespace Snail.MCP.Pinterest.Tests;

/// <summary>Settings that cannot work are refused at start with the name of the variable; none at all is a start.</summary>
public sealed class PinterestSettingsTests
{
    [Fact]
    public void Read_WithNothingSet_HasNoToken() => Assert.False(Read().HasToken);

    [Fact]
    public void Read_WithNothingSet_SpendsTheTrialBudget() => Assert.Equal(PinterestSettings.TrialBudget, Read().DailyBudget);

    [Fact]
    public void Read_WithNothingSet_AsksTheAccount() => Assert.Equal("api.pinterest.com", Read().Address.Host);

    [Fact]
    public void Read_WithTheSandbox_AsksTheSandbox() => Assert.Equal("api-sandbox.pinterest.com", Read(sandbox: "true").Address.Host);

    [Fact]
    public void Read_WithABudgetOfZero_HasNoBudget() => Assert.False(Read(budget: "0").HasBudget);

    [Theory]
    [InlineData("pina_1 2", "", "", "SNAIL_MCP_PINTEREST_TOKEN")]
    [InlineData("", "yes", "", "SNAIL_MCP_PINTEREST_SANDBOX")]
    [InlineData("", "", "-5", "SNAIL_MCP_PINTEREST_DAILY_BUDGET")]
    [InlineData("", "", "many", "SNAIL_MCP_PINTEREST_DAILY_BUDGET")]
    public void Read_WithWhatCannotWork_RefusesToStart(string token, string sandbox, string budget, string variable)
    {
        StartRefusedException refused = Assert.Throws<StartRefusedException>(() => Read(token, sandbox, budget));

        Assert.Contains(variable, refused.Message, StringComparison.Ordinal);
    }

    private static PinterestSettings Read(string token = "", string sandbox = "", string budget = "") =>
        PinterestSettings.Read(null, new Hashtable
        {
            ["SNAIL_MCP_PINTEREST_TOKEN"] = token,
            ["SNAIL_MCP_PINTEREST_SANDBOX"] = sandbox,
            ["SNAIL_MCP_PINTEREST_DAILY_BUDGET"] = budget
        });
}
