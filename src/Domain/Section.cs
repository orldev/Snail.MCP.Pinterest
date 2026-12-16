namespace Snail.MCP.Pinterest.Domain;

/// <summary>A section of a board.</summary>
/// <param name="Id">Pinterest's id of the section.</param>
/// <param name="Name">Its name.</param>
public sealed record Section(string Id, string Name);
