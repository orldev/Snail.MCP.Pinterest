using System.Net;
using Snail.MCP.Pinterest.Domain;
using Snail.Sdk.Mcp.Hosting.Answers;

namespace Snail.MCP.Pinterest.Tests;

/// <summary>Boards, sections and pins as Pinterest writes them become the records the tools answer with.</summary>
public sealed class ReadingTests
{
    private const string BoardsBody = """
        {"items":[{"id":"549755885175","name":"Kitchen","description":"","privacy":"SECRET","pin_count":42,"follower_count":3,"collaborator_count":2,
        "created_at":"2024-01-02T10:00:00","board_pins_modified_at":"2026-12-01T09:00:00","media":{"image_cover_url":"https://i.pinimg.com/400x300/aa.jpg"}}],
        "bookmark":"Y2JVSG81V2sxcmNHRlpWM1J5"}
        """;

    private const string ImagePin = """
        {"id":"813744226420795884","title":"Oak shelf","board_id":"549755885175","board_section_id":null,"is_owner":false,"dominant_color":"#6E7874",
        "media":{"media_type":"image","images":{"150x150":{"url":"https://i.pinimg.com/150x150/a.jpg","width":150,"height":150},
        "600x":{"url":"https://i.pinimg.com/600x/a.jpg","width":600,"height":900},"1200x":{"url":"https://i.pinimg.com/1200x/a.jpg","width":1200,"height":1800}}}}
        """;

    private const string VideoPin = """{"id":"1","board_id":"2","media":{"media_type":"video","cover_image_url":"https://i.pinimg.com/videos/cover.jpg","width":720,"height":1280}}""";

    private const string CarouselPin = """{"id":"1","board_id":"2","media":{"media_type":"multiple_images","items":[{"item_type":"image","images":{"600x":{"url":"https://i.pinimg.com/600x/first.jpg","width":600,"height":600}}}]}}""";

    private static readonly DateTimeOffset Noon = new(2026, 12, 16, 12, 0, 0, TimeSpan.Zero);

    [Fact]
    public async Task ListBoards_WhenPinterestAnswers_ReadsTheBoardsAndTheNextBookmark()
    {
        using ClientOnStand stand = new(new StandInPinterest(StandInPinterest.Json(HttpStatusCode.OK, BoardsBody)), new StandingClock(Noon));

        Page<Board> page = (await stand.Client.ListBoardsAsync(null, 25, CancellationToken.None)).Value!;

        Assert.Equal(("Kitchen", "SECRET", 2, "Y2JVSG81V2sxcmNHRlpWM1J5"), (page.Items[0].Name, page.Items[0].Privacy, page.Items[0].Collaborators, page.Next));
    }

    [Fact]
    public async Task ListBoards_WithABookmark_AsksForThePageAfterIt()
    {
        StandInPinterest pinterest = new(StandInPinterest.Json(HttpStatusCode.OK, BoardsBody));
        using ClientOnStand stand = new(pinterest, new StandingClock(Noon));

        await stand.Client.ListBoardsAsync("abc=", 250, CancellationToken.None);

        Assert.Equal("/v5/boards?page_size=250&bookmark=abc%3D", pinterest.Requests[0].RequestUri!.PathAndQuery);
    }

    [Fact]
    public async Task ListBoards_OnTheLastPage_HasNoNext()
    {
        using ClientOnStand stand = new(new StandInPinterest(StandInPinterest.Json(HttpStatusCode.OK, """{"items":[],"bookmark":null}""")), new StandingClock(Noon));

        Page<Board> page = (await stand.Client.ListBoardsAsync(null, 25, CancellationToken.None)).Value!;

        Assert.Null(page.Next);
    }

    [Theory]
    [InlineData(null, null, "/v5/pins?page_size=25")]
    [InlineData("2", null, "/v5/boards/2/pins?page_size=25")]
    [InlineData("2", "3", "/v5/boards/2/sections/3/pins?page_size=25")]
    public async Task ListPins_ForWhatIsNamed_AsksItsOwnList(string? boardId, string? sectionId, string expected)
    {
        StandInPinterest pinterest = new(StandInPinterest.Json(HttpStatusCode.OK, """{"items":[]}"""));
        using ClientOnStand stand = new(pinterest, new StandingClock(Noon));

        await stand.Client.ListPinsAsync(boardId, sectionId, null, 25, CancellationToken.None);

        Assert.Equal(expected, pinterest.Requests[0].RequestUri!.PathAndQuery);
    }

    [Fact]
    public async Task GetPin_OfAPicture_TakesItsLargestSize()
    {
        Pin pin = await PinOfAsync(ImagePin);

        Assert.Equal(new Picture("https://i.pinimg.com/1200x/a.jpg", 1200, 1800), pin.Picture);
    }

    [Fact]
    public async Task GetPin_SavedFromSomeoneElse_IsNotTheAccountsOwn()
    {
        Pin pin = await PinOfAsync(ImagePin);

        Assert.False(pin.IsOwner);
    }

    [Fact]
    public async Task GetPin_OfAVideo_TakesItsCover()
    {
        Pin pin = await PinOfAsync(VideoPin);

        Assert.Equal("https://i.pinimg.com/videos/cover.jpg", pin.Picture!.Url);
    }

    [Fact]
    public async Task GetPin_OfSeveralPictures_TakesTheFirst()
    {
        Pin pin = await PinOfAsync(CarouselPin);

        Assert.Equal("https://i.pinimg.com/600x/first.jpg", pin.Picture!.Url);
    }

    /// <summary>Pinterest answers -1 for views it does not count; a model would read it as a number of views.</summary>
    [Fact]
    public async Task GetAccount_WithViewsPinterestDoesNotCount_HasNone()
    {
        using ClientOnStand stand = new(new StandInPinterest(StandInPinterest.Json(HttpStatusCode.OK, """{"username":"snail","monthly_views":-1}""")), new StandingClock(Noon));

        Answer<Account> account = await stand.Client.GetAccountAsync(CancellationToken.None);

        Assert.Null(account.Value!.MonthlyViews);
    }

    private static async Task<Pin> PinOfAsync(string body)
    {
        using ClientOnStand stand = new(new StandInPinterest(StandInPinterest.Json(HttpStatusCode.OK, body)), new StandingClock(Noon));

        return (await stand.Client.GetPinAsync("1", CancellationToken.None)).Value!;
    }
}
