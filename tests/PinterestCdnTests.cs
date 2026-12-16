using System.Net;
using System.Net.Http.Headers;
using Snail.MCP.Pinterest.Adapters.Api;
using Snail.MCP.Pinterest.Domain;
using Snail.Sdk.Mcp.Hosting.Answers;

namespace Snail.MCP.Pinterest.Tests;

/// <summary>Pictures come from Pinterest's CDN alone, without the token, and only when a model can be shown them.</summary>
public sealed class PinterestCdnTests
{
    private static readonly Picture OnCdn = new("https://i.pinimg.com/600x/a.jpg", 600, 900);

    [Fact]
    public async Task Get_OfAPictureOnTheCdn_GivesItsBytesAndType()
    {
        byte[] jpeg = [0xFF, 0xD8, 0xFF, 0xD9];
        using PinterestCdn cdn = new(new HttpClient(new StandInPinterest(Image(jpeg, "image/jpeg"))));

        PictureContent picture = (await cdn.GetAsync(OnCdn, CancellationToken.None)).Value!;

        Assert.Equal($"image/jpeg {Convert.ToHexString(jpeg)}", $"{picture.MimeType} {Convert.ToHexString(picture.Bytes.Span)}");
    }

    /// <summary>The address comes from Pinterest's answer; a host this server does not know is never asked.</summary>
    [Theory]
    [InlineData("https://example.com/a.jpg")]
    [InlineData("https://i.pinimg.com.example.com/a.jpg")]
    [InlineData("http://i.pinimg.com/600x/a.jpg")]
    [InlineData("file:///etc/passwd")]
    public async Task Get_OfAPictureElsewhere_IsRefusedUnasked(string address)
    {
        StandInPinterest stand = new();
        using PinterestCdn cdn = new(new HttpClient(stand));

        Answer<PictureContent> refused = await cdn.GetAsync(new Picture(address, 1, 1), CancellationToken.None);

        Assert.Equal(("refused", 0), (refused.Type, stand.Requests.Count));
    }

    [Fact]
    public async Task Get_OfWhatIsNotAPicture_IsUnreadable()
    {
        using PinterestCdn cdn = new(new HttpClient(new StandInPinterest(StandInPinterest.Json(HttpStatusCode.OK, "{}"))));

        Answer<PictureContent> refused = await cdn.GetAsync(OnCdn, CancellationToken.None);

        Assert.Equal("unreadable", refused.Type);
    }

    [Fact]
    public async Task Get_OfAPictureTooBigToShow_IsRefused()
    {
        HttpResponseMessage big = Image([1, 2, 3], "image/png");
        big.Content.Headers.ContentLength = PinterestCdn.MostBytes + 1L;
        using PinterestCdn cdn = new(new HttpClient(new StandInPinterest(big)));

        Answer<PictureContent> refused = await cdn.GetAsync(OnCdn, CancellationToken.None);

        Assert.Equal("refused", refused.Type);
    }

    [Fact]
    public async Task Get_OfAPictureTheCdnHasNot_IsNotFound()
    {
        using PinterestCdn cdn = new(new HttpClient(new StandInPinterest(new HttpResponseMessage(HttpStatusCode.NotFound))));

        Answer<PictureContent> missing = await cdn.GetAsync(OnCdn, CancellationToken.None);

        Assert.Equal("notFound", missing.Type);
    }

    /// <summary>The token belongs to the API alone: a client that carried it would hand it to whatever host a picture names.</summary>
    [Fact]
    public void HttpOf_CarriesNoToken()
    {
        using HttpClient client = PinterestCdn.HttpOf();

        Assert.Null(client.DefaultRequestHeaders.Authorization);
    }

    private static HttpResponseMessage Image(byte[] bytes, string type)
    {
        ByteArrayContent content = new(bytes);
        content.Headers.ContentType = new MediaTypeHeaderValue(type);

        return new HttpResponseMessage(HttpStatusCode.OK) { Content = content };
    }
}
