using System.Collections;
using System.Globalization;
using Microsoft.Extensions.Configuration;
using Snail.Sdk.Mcp.Hosting;

namespace Snail.MCP.Pinterest.Configuration;

/// <summary>The account's token, which Pinterest to ask and how many requests a day to spend: the settings file, then the <c>SNAIL_MCP_PINTEREST_</c> variables.</summary>
/// <param name="Token">The access token; empty when it is not set.</param>
/// <param name="IsSandbox">Whether requests go to the sandbox of Pinterest rather than to the account itself.</param>
/// <param name="DailyBudget">The most requests this server sends in a day; 0 counts them without a limit.</param>
public sealed record PinterestSettings(string Token, bool IsSandbox, int DailyBudget)
{
    /// <summary>The server's short name, which names its settings file, its folders, its jobs and the prefix of its variables.</summary>
    public const string Name = "pinterest";

    /// <summary>The requests a day Pinterest grants an app with Trial access, for every call of the app together.</summary>
    /// <remarks>Pinterest's rate limits page, December 2026: Trial is 1000 a day; Standard is 100 a second per user, with no daily cap.</remarks>
    public const int TrialBudget = 1000;

    private static readonly Uri Production = new("https://api.pinterest.com/v5/");

    private static readonly Uri Sandbox = new("https://api-sandbox.pinterest.com/v5/");

    /// <summary>Whether there is a token to ask Pinterest with; without one this server starts, and its tools say what to set.</summary>
    public bool HasToken => Token.Length > 0;

    /// <summary>Whether a day's requests are limited.</summary>
    public bool HasBudget => DailyBudget > 0;

    /// <summary>The root of Pinterest API v5 the requests go to.</summary>
    public Uri Address => IsSandbox ? Sandbox : Production;

    /// <summary>The variables a person sets, for an answer that says nothing is set.</summary>
    public static string WhatToSet => $"Set {SettingOf(nameof(Token))} to an access token of the account, generated for the app at developers.pinterest.com with user_accounts:read, boards:read and pins:read, and start this server again.";

    /// <summary>The settings as they stand: the settings file found, then the process's variables.</summary>
    /// <exception cref="StartRefusedException">A setting holds what it cannot mean.</exception>
    public static PinterestSettings Read() => Read(ServerSettings.FileOf(Name), Environment.GetEnvironmentVariables());

    /// <summary>The settings of <paramref name="file"/>, when there is one, under the server's variables among <paramref name="variables"/>.</summary>
    /// <exception cref="StartRefusedException">A setting holds what it cannot mean.</exception>
    public static PinterestSettings Read(string? file, IDictionary variables)
    {
        IConfiguration source = new ConfigurationBuilder().AddServerSettings(Name, file, variables).Build();
        string token = source[nameof(Token)]?.Trim() ?? "";
        string sandbox = source["Sandbox"]?.Trim() ?? "";
        string budget = source[nameof(DailyBudget)]?.Trim() ?? "";
        List<string> problems = [];

        bool isSandbox = sandbox.Length > 0 && IsSandboxIn(sandbox, problems);
        int dailyBudget = budget.Length == 0 ? TrialBudget : ParsedBudget(budget, problems);

        if (token.Any(char.IsWhiteSpace))
            problems.Add($"{SettingOf(nameof(Token))} holds a space or a line break, so it is not one token; paste the token alone.");

        return problems.Count == 0 ? new PinterestSettings(token, isSandbox, dailyBudget) : throw new StartRefusedException(string.Join(' ', problems));
    }

    private static int ParsedBudget(string budget, List<string> problems)
    {
        bool isNumber = int.TryParse(budget, NumberStyles.None, CultureInfo.InvariantCulture, out int parsed);

        if (isNumber)
            return parsed;

        problems.Add($"{SettingOf(nameof(DailyBudget))} is '{budget}'; it is a whole number of requests a day from 0, where 0 is no limit, such as {TrialBudget}.");

        return 0;
    }

    private static bool IsSandboxIn(string sandbox, List<string> problems)
    {
        bool isSwitch = bool.TryParse(sandbox, out bool parsed);

        if (isSwitch)
            return parsed;

        problems.Add($"{SettingOf("Sandbox")} is '{sandbox}'; it is true or false.");

        return false;
    }

    private static string SettingOf(string key) => ServerSettings.NameOfSetting(Name, key);
}
