using Microsoft.Extensions.DependencyInjection;
using ModelContextProtocol.Server;
using Snail.MCP.Pinterest.Configuration;
using Snail.MCP.Pinterest.Tools;
using Snail.Sdk.Mcp.Hosting;
using Snail.Sdk.Mcp.Hosting.Jobs;

namespace Snail.MCP.Pinterest.Extensions;

/// <summary>What the server says about itself and which tools it offers, the same over every transport.</summary>
public static class ServerRegistration
{
    /// <summary>The words a client shows the model before any tool: what the server is for, where to start, and how it answers.</summary>
    /// <remarks>The failure types listed here are <c>PinterestFailures.Types</c>; a guard test holds the words to them.</remarks>
    public const string Instructions =
        """
        Reads, publishes, analyses and tidies the boards and pins of one Pinterest account through Pinterest API v5.
        Start with pinterest_diagnose: it says whether a token is set, which account it belongs to, whether requests go
        to the account or to the sandbox, and how much of the day's request quota is left. The quota is small (a Trial
        app has 1000 requests a day for everything), so ask for what you need rather than everything there is.

        Reading: pinterest_list_boards, pinterest_get_board, pinterest_list_sections, pinterest_list_pins,
        pinterest_get_pin and pinterest_view_pin, which shows the pin's picture. A list comes a page at a time; an
        answer's next is the bookmark of the page after it, and null means the list has ended.

        Every answer is JSON with an ok flag, and a failed call is also flagged isError. When ok is false, read error
        and hint and fix the call instead of retrying it verbatim; type names the failure: arguments, notConfigured,
        unauthorized, forbidden, notFound, rateLimited, quotaSpent, refused, unavailable, unreachable, unreadable.
        """;

    /// <summary>The server's name, version and instructions.</summary>
    public static void Describe(McpServerOptions server)
    {
        server.ServerInfo = ServerIdentity.Of(typeof(ServerRegistration).Assembly);
        server.ServerInstructions = Instructions;
    }

    extension(IMcpServerBuilder builder)
    {
        /// <summary>Every tool of the server; a native build keeps the methods of the classes named here.</summary>
        /// <remarks>The jobs of the server beside its tools: the mirror's sync and the analysis will be jobs a client reads or awaits as a resource.</remarks>
        public IMcpServerBuilder WithServerTools() =>
            builder
                .WithTools<DiagnosticsTools>()
                .WithTools<BoardTools>()
                .WithTools<PinTools>()
                .WithJobs(PinterestSettings.Name);
    }
}
