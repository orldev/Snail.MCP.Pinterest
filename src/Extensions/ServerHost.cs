using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Snail.MCP.Pinterest.Configuration;
using Snail.Sdk.Mcp.Hosting;

namespace Snail.MCP.Pinterest.Extensions;

/// <summary>The server as a running host, on the transport it was made for.</summary>
public static class ServerHost
{
    /// <summary>Runs the server until the client or the system ends it.</summary>
    /// <remarks>
    /// A setting the operator got wrong is a <see cref="Snail.Sdk.Mcp.Hosting.StartRefusedException"/>, which the
    /// program writes to stderr as one line and exits with 1: thrown on, it was a crash with a trace and exit code 134.
    /// </remarks>
    /// <exception cref="Snail.Sdk.Mcp.Hosting.StartRefusedException">A setting holds what it cannot mean, or would open the endpoint beyond its reach.</exception>
    public static Task RunAsync(string[] args)
    {
        PinterestSettings settings = PinterestSettings.Read();
        HostApplicationBuilder builder = McpHost.CreateBuilder(args);

        builder.Logging.AddFilter("System.Net.Http.HttpClient", LogLevel.Warning);
        builder.Services.AddPinterest(settings);
        builder.Services.AddMcpServer(ServerRegistration.Describe).ExplainFailures().WithStdioServerTransport().WithServerTools();

        return builder.Build().RunAsync();
    }
}
