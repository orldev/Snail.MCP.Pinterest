namespace Snail.MCP.Pinterest.Tools;

/// <summary>What a model reads about the tools: instructions it acts on, changed with care, apart from the words a person reads.</summary>
/// <remarks>Attributes take constants, so every description is static and a guard test can hold its words to the code.</remarks>
internal static class ToolDescriptions
{
    public const string Diagnose = "Say what state this server is in: its version, which Pinterest it asks (the account or the sandbox), the day's request quota, and the account the token belongs to, or what to set when there is no token or Pinterest refuses it. Asking for the account spends one request of the quota. Changes nothing.";
}
