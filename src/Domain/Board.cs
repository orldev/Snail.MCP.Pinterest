namespace Snail.MCP.Pinterest.Domain;

/// <summary>A board of the account.</summary>
/// <param name="Id">Pinterest's id of the board.</param>
/// <param name="Name">Its name.</param>
/// <param name="Description">Its description; empty when it has none.</param>
/// <param name="Privacy">PUBLIC, PROTECTED or SECRET, as Pinterest names who sees it.</param>
/// <param name="Pins">The pins on it.</param>
/// <param name="Followers">The accounts that follow it.</param>
/// <param name="Collaborators">The accounts besides the owner that may pin to it; more than 0 is a group board.</param>
/// <param name="Cover">The address of its cover picture; null when it has none.</param>
/// <param name="CreatedAt">When it was made, as Pinterest writes it.</param>
/// <param name="PinsModifiedAt">When a pin was last added to it or taken from it, as Pinterest writes it.</param>
public sealed record Board(string Id, string Name, string Description, string Privacy, int Pins, int Followers, int Collaborators, string? Cover, string? CreatedAt, string? PinsModifiedAt);
