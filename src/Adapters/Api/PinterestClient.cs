using System.Globalization;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using Snail.MCP.Pinterest.Application.Ports;
using Snail.MCP.Pinterest.Configuration;
using Snail.MCP.Pinterest.Domain;
using Snail.Sdk.Mcp.Hosting.Answers;

namespace Snail.MCP.Pinterest.Adapters.Api;

/// <summary><see cref="IPinterest"/> over one <see cref="HttpClient"/> to Pinterest API v5, every request counted by <see cref="RequestBudget"/> first.</summary>
/// <remarks>
/// A request the budget refuses is never sent, and a 429 stops every request of every session until the time Pinterest
/// named: Figma's REST quota taught that one careless burst can close an API for a day or more.
/// </remarks>
internal sealed class PinterestClient(HttpClient http, PinterestSettings settings, RequestBudget budget) : IPinterest, IDisposable
{
    private static readonly TimeSpan LongestConnecting = TimeSpan.FromSeconds(10);

    private static readonly TimeSpan LifeOfAConnection = TimeSpan.FromMinutes(5);

    private static readonly TimeSpan LongestAnswer = TimeSpan.FromSeconds(30);

    /// <inheritdoc/>
    public Quota Quota => budget.Now();

    /// <summary>The client this server asks Pinterest with: its address, its token and connections that renew themselves.</summary>
    /// <remarks>A client kept by a singleton never gets a new handler, so the connections are renewed by their own lifetime instead.</remarks>
    public static HttpClient HttpOf(PinterestSettings settings)
    {
        SocketsHttpHandler transport = new() { ConnectTimeout = LongestConnecting, PooledConnectionLifetime = LifeOfAConnection };
        HttpClient client = new(transport) { BaseAddress = settings.Address, Timeout = LongestAnswer };

        client.DefaultRequestHeaders.UserAgent.Add(new ProductInfoHeaderValue("Snail.MCP.Pinterest", typeof(PinterestClient).Assembly.GetName().Version?.ToString(3)));

        if (settings.HasToken)
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", settings.Token);

        return client;
    }

    /// <inheritdoc/>
    public Task<Answer<Account>> GetAccountAsync(CancellationToken cancellationToken) =>
        GetAsync("user_account", PinterestJson.Default.AccountWire, wire => wire.ToAccount(), cancellationToken);

    /// <inheritdoc/>
    public Task<Answer<Page<Board>>> ListBoardsAsync(string? bookmark, int pageSize, CancellationToken cancellationToken) =>
        GetAsync(Paged("boards", bookmark, pageSize), PinterestJson.Default.PageWireBoardWire, wire => wire.ToPage(board => board.ToBoard()), cancellationToken);

    /// <inheritdoc/>
    public Task<Answer<Board>> GetBoardAsync(string boardId, CancellationToken cancellationToken) =>
        GetAsync($"boards/{Escaped(boardId)}", PinterestJson.Default.BoardWire, wire => wire.ToBoard(), cancellationToken);

    /// <inheritdoc/>
    public Task<Answer<Page<Section>>> ListSectionsAsync(string boardId, string? bookmark, int pageSize, CancellationToken cancellationToken) =>
        GetAsync(Paged($"boards/{Escaped(boardId)}/sections", bookmark, pageSize), PinterestJson.Default.PageWireSectionWire, wire => wire.ToPage(section => section.ToSection()), cancellationToken);

    /// <inheritdoc/>
    public Task<Answer<Page<Pin>>> ListPinsAsync(string? boardId, string? sectionId, string? bookmark, int pageSize, CancellationToken cancellationToken)
    {
        string path = (boardId, sectionId) switch
        {
            ({ } board, { } section) => $"boards/{Escaped(board)}/sections/{Escaped(section)}/pins",
            ({ } board, null) => $"boards/{Escaped(board)}/pins",
            _ => "pins"
        };

        return GetAsync(Paged(path, bookmark, pageSize), PinterestJson.Default.PageWirePinWire, wire => wire.ToPage(pin => pin.ToPin()), cancellationToken);
    }

    /// <inheritdoc/>
    public Task<Answer<Pin>> GetPinAsync(string pinId, CancellationToken cancellationToken) =>
        GetAsync($"pins/{Escaped(pinId)}", PinterestJson.Default.PinWire, wire => wire.ToPin(), cancellationToken);

    /// <inheritdoc/>
    public void Dispose() => http.Dispose();

    private async Task<Answer<T>> GetAsync<TWire, T>(string path, JsonTypeInfo<TWire> shape, Func<TWire, T> map, CancellationToken cancellationToken)
    {
        if (!settings.HasToken)
            return PinterestFailures.NotConfigured.As<T>();

        AnswerFailure? refused = budget.TryTake();

        if (refused is not null)
            return refused.As<T>();

        try
        {
            using HttpResponseMessage response = await http.GetAsync(path, cancellationToken);

            if (!response.IsSuccessStatusCode)
                return (await RefusalOfAsync(response, cancellationToken)).As<T>();

            TWire? wire = await response.Content.ReadFromJsonAsync(shape, cancellationToken);

            return wire is null ? PinterestFailures.Unreadable.As<T>() : Answer.Ok(map(wire));
        }
        catch (Exception failure) when (PinterestFailures.IsOf(failure, cancellationToken))
        {
            return PinterestFailures.Of(failure).As<T>();
        }
    }

    private async Task<AnswerFailure> RefusalOfAsync(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        string said = await WordsOfAsync(response, cancellationToken);

        if (response.StatusCode != HttpStatusCode.TooManyRequests)
            return PinterestFailures.Of(response.StatusCode, said);

        DateTimeOffset until = budget.Pause(response.Headers.RetryAfter);

        return PinterestFailures.RateLimited(said, until);
    }

    private static string Paged(string path, string? bookmark, int pageSize)
    {
        string size = pageSize.ToString(CultureInfo.InvariantCulture);

        return string.IsNullOrEmpty(bookmark) ? $"{path}?page_size={size}" : $"{path}?page_size={size}&bookmark={Uri.EscapeDataString(bookmark)}";
    }

    private static string Escaped(string id) => Uri.EscapeDataString(id);

    private static async Task<string> WordsOfAsync(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        string body = await response.Content.ReadAsStringAsync(cancellationToken);

        try
        {
            ErrorWire? error = JsonSerializer.Deserialize(body, PinterestJson.Default.ErrorWire);

            return error?.Message ?? body;
        }
        catch (JsonException)
        {
            return body.Length == 0 ? response.ReasonPhrase ?? "" : body;
        }
    }
}
