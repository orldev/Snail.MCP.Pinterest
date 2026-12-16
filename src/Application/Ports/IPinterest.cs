using Snail.MCP.Pinterest.Domain;
using Snail.Sdk.Mcp.Hosting.Answers;

namespace Snail.MCP.Pinterest.Application.Ports;

/// <summary>Pinterest API v5 as the tools ask it: every request is counted against the day's quota before it is sent.</summary>
public interface IPinterest
{
    /// <summary>How much of the day's requests is spent, read without asking Pinterest.</summary>
    Quota Quota { get; }

    /// <summary>The account the token belongs to; costs one request.</summary>
    Task<Answer<Account>> GetAccountAsync(CancellationToken cancellationToken);
}
