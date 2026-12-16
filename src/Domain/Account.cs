namespace Snail.MCP.Pinterest.Domain;

/// <summary>The Pinterest account the token belongs to, as Pinterest counts it.</summary>
/// <param name="Username">The account's name on Pinterest.</param>
/// <param name="Kind">BUSINESS or PINNER, as Pinterest names the kind of account.</param>
/// <param name="Boards">The boards the account has.</param>
/// <param name="Pins">The pins the account has saved.</param>
/// <param name="Followers">The accounts that follow it.</param>
/// <param name="MonthlyViews">How many times its pins were seen in the last 30 days; null when Pinterest does not say.</param>
/// <remarks>Pinterest answers -1 for the views it does not count, a sandbox account among them; that is null here, not a number.</remarks>
public sealed record Account(string Username, string Kind, int Boards, int Pins, int Followers, long? MonthlyViews);
