using BenchmarkDotNet.Attributes;
using ModelContextProtocol.Protocol;
using Snail.MCP.Pinterest.Adapters.Api;
using Snail.MCP.Pinterest.Configuration;
using Snail.MCP.Pinterest.Tools;

namespace Snail.MCP.Pinterest.Benchmarks;

/// <summary>The answer of a tool, measured; the shared perf workflow compares its allocations with the baseline.</summary>
[MemoryDiagnoser]
public class DiagnosticsBenchmarks
{
    private static readonly PinterestSettings Settings = new("", false, PinterestSettings.TrialBudget);

    private readonly DiagnosticsTools _tools = new(Settings, new PinterestClient(PinterestClient.HttpOf(Settings), Settings, new RequestBudget(Settings, RequestBudget.FileIn(Path.Combine(Path.GetTempPath(), "snail-pinterest-benchmarks")), TimeProvider.System)));

    /// <summary>One diagnosis with no token set: the answer and the quota without the network.</summary>
    [Benchmark]
    public Task<CallToolResult> Diagnose() => _tools.DiagnoseAsync();
}
