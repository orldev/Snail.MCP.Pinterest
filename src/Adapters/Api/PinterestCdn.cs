using System.Net.Http.Headers;
using Snail.MCP.Pinterest.Application.Ports;
using Snail.MCP.Pinterest.Domain;
using Snail.Sdk.Mcp.Hosting.Answers;

namespace Snail.MCP.Pinterest.Adapters.Api;

/// <summary><see cref="IPictures"/> over a client of its own, which never carries the token and asks only Pinterest's CDN.</summary>
/// <remarks>
/// The address of a picture comes from Pinterest's answer, which this server does not control: a client sharing the API's
/// default headers would hand the token to any host an address named, so the CDN gets a client without them.
/// </remarks>
internal sealed class PinterestCdn(HttpClient http) : IPictures, IDisposable
{
    /// <summary>The most bytes a picture may have to be shown: a model's client refuses pictures of more than about 5 MB.</summary>
    public const int MostBytes = 5_000_000;

    private const string CdnDomain = ".pinimg.com";

    private static readonly TimeSpan LongestConnecting = TimeSpan.FromSeconds(10);

    private static readonly TimeSpan LifeOfAConnection = TimeSpan.FromMinutes(5);

    private static readonly TimeSpan LongestAnswer = TimeSpan.FromSeconds(30);

    private static readonly string[] ShownTypes = ["image/jpeg", "image/png", "image/webp", "image/gif"];

    /// <summary>The client this server fetches pictures with: no token, no address of its own.</summary>
    public static HttpClient HttpOf()
    {
        SocketsHttpHandler transport = new() { ConnectTimeout = LongestConnecting, PooledConnectionLifetime = LifeOfAConnection, AllowAutoRedirect = false };
        HttpClient client = new(transport) { Timeout = LongestAnswer, MaxResponseContentBufferSize = MostBytes };

        client.DefaultRequestHeaders.UserAgent.Add(new ProductInfoHeaderValue("Snail.MCP.Pinterest", typeof(PinterestCdn).Assembly.GetName().Version?.ToString(3)));

        return client;
    }

    /// <summary>Whether <paramref name="address"/> is a picture on Pinterest's CDN, asked over HTTPS.</summary>
    public static bool IsOnCdn(string address) =>
        Uri.TryCreate(address, UriKind.Absolute, out Uri? uri)
        && string.Equals(uri.Scheme, Uri.UriSchemeHttps, StringComparison.Ordinal)
        && uri.Host.EndsWith(CdnDomain, StringComparison.OrdinalIgnoreCase);

    /// <inheritdoc/>
    public async Task<Answer<PictureContent>> GetAsync(Picture picture, CancellationToken cancellationToken)
    {
        if (!IsOnCdn(picture.Url))
            return Answer.Failed($"The picture is at {picture.Url}, not on Pinterest's CDN.", $"Only pictures on https://*{CdnDomain} are fetched; open the address yourself if you trust it.", "refused");

        try
        {
            using HttpResponseMessage response = await http.GetAsync(picture.Url, HttpCompletionOption.ResponseHeadersRead, cancellationToken);

            if (!response.IsSuccessStatusCode)
                return PinterestFailures.Of(response.StatusCode, response.ReasonPhrase ?? "");

            string? type = response.Content.Headers.ContentType?.MediaType;

            if (type is null || !ShownTypes.Contains(type, StringComparer.OrdinalIgnoreCase))
                return Answer.Failed($"The CDN answered with {type ?? "no type"}, not a picture a model can be shown.", "Open the pin's link instead.", "unreadable");

            if (response.Content.Headers.ContentLength > MostBytes)
                return TooBig(response.Content.Headers.ContentLength.Value);

            byte[] bytes = await response.Content.ReadAsByteArrayAsync(cancellationToken);

            return Answer.Ok(new PictureContent(bytes, type.ToLowerInvariant()));
        }
        catch (HttpRequestException failure) when (failure.HttpRequestError == HttpRequestError.ConfigurationLimitExceeded)
        {
            return TooBig(null);
        }
        catch (Exception failure) when (PinterestFailures.IsOf(failure, cancellationToken))
        {
            return PinterestFailures.Of(failure);
        }
    }

    /// <inheritdoc/>
    public void Dispose() => http.Dispose();

    private static AnswerFailure TooBig(long? bytes) =>
        Answer.Failed($"The picture is {(bytes is { } size ? $"{size} bytes" : "bigger than allowed")}; at most {MostBytes} are shown.", "Read the pin's fields instead; the picture address is in them.", "refused");
}
