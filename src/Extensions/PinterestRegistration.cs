using Microsoft.Extensions.DependencyInjection;
using Snail.MCP.Pinterest.Adapters.Api;
using Snail.MCP.Pinterest.Application.Ports;
using Snail.MCP.Pinterest.Configuration;
using Snail.Sdk.Mcp.Hosting;

namespace Snail.MCP.Pinterest.Extensions;

/// <summary>Registers the way to Pinterest: the settings, the shared request ledger and the client the tools ask.</summary>
public static class PinterestRegistration
{
    extension(IServiceCollection services)
    {
        /// <summary>Pinterest API v5 as <see cref="IPinterest"/>, registered with or without a token: without one its answers say what to set.</summary>
        public IServiceCollection AddPinterest(PinterestSettings settings)
        {
            string ledger = RequestBudget.FileIn(ServerFolders.DataDirectory(PinterestSettings.Name));

            services.AddSingleton(settings);
            services.AddSingleton(new RequestBudget(settings, ledger, TimeProvider.System));
            services.AddSingleton<IPinterest>(provider => new PinterestClient(PinterestClient.HttpOf(settings), settings, provider.GetRequiredService<RequestBudget>()));

            return services;
        }
    }
}
