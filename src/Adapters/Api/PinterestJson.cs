using System.Text.Json.Serialization;
using Snail.MCP.Pinterest.Domain;

namespace Snail.MCP.Pinterest.Adapters.Api;

/// <summary>The JSON of Pinterest API v5 and of the request ledger, generated: a native build looks nothing up at run time.</summary>
[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.SnakeCaseLower)]
[JsonSerializable(typeof(AccountWire))]
[JsonSerializable(typeof(ErrorWire))]
[JsonSerializable(typeof(Ledger))]
internal sealed partial class PinterestJson : JsonSerializerContext;

/// <summary>The body of <c>GET /user_account</c>, the fields this server reads.</summary>
internal sealed record AccountWire(string? Username, string? AccountType, int? BoardCount, int? PinCount, int? FollowerCount, long? MonthlyViews)
{
    public Account ToAccount() => new(Username ?? "", AccountType ?? "", BoardCount ?? 0, PinCount ?? 0, FollowerCount ?? 0, MonthlyViews ?? 0);
}

/// <summary>The body Pinterest refuses with: its own code and its words.</summary>
internal sealed record ErrorWire(int? Code, string? Message);

/// <summary>What the request ledger keeps between sessions: the day, the requests sent in it and a pause Pinterest asked for.</summary>
/// <param name="Day">The UTC day counted, as yyyy-MM-dd.</param>
/// <param name="Used">Requests sent that day.</param>
/// <param name="PausedUntil">Until when to send nothing; null when no pause stands.</param>
internal sealed record Ledger(string Day, int Used, DateTimeOffset? PausedUntil);
