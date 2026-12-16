namespace Snail.MCP.Pinterest.Domain;

/// <summary>One page of a list Pinterest hands out in pages.</summary>
/// <typeparam name="T">What the list holds.</typeparam>
/// <param name="Items">What this page holds.</param>
/// <param name="Next">The bookmark that asks for the next page; null when this page is the last.</param>
public sealed record Page<T>(IReadOnlyList<T> Items, string? Next);
