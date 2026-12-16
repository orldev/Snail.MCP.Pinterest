using System.Net;
using System.Text;
using Snail.MCP.Pinterest.Adapters.Api;
using Snail.MCP.Pinterest.Configuration;

namespace Snail.MCP.Pinterest.Tests;

/// <summary>A clock that stands still until a test moves it.</summary>
internal sealed class StandingClock(DateTimeOffset now) : TimeProvider
{
    public DateTimeOffset Now { get; set; } = now;

    public override DateTimeOffset GetUtcNow() => Now;
}

/// <summary>Pinterest as a test needs it: the answers it gives in turn, and the requests it was sent.</summary>
internal sealed class StandInPinterest(params HttpResponseMessage[] answers) : HttpMessageHandler
{
    private readonly Queue<HttpResponseMessage> _answers = new(answers);

    public List<HttpRequestMessage> Requests { get; } = [];

    public static HttpResponseMessage Json(HttpStatusCode status, string body) => new(status) { Content = new StringContent(body, Encoding.UTF8, "application/json") };

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        Requests.Add(request);

        return Task.FromResult(_answers.Dequeue());
    }
}

/// <summary>A client over a stand-in Pinterest, its ledger in a folder of its own that goes with it.</summary>
internal sealed class ClientOnStand : IDisposable
{
    private readonly string _folder = Path.Combine(Path.GetTempPath(), $"snail-pinterest-{Guid.NewGuid():N}");

    public ClientOnStand(StandInPinterest pinterest, StandingClock clock, string token = "pina_test", int budget = PinterestSettings.TrialBudget)
    {
        PinterestSettings settings = new(token, false, budget);

        Budget = new RequestBudget(settings, RequestBudget.FileIn(_folder), clock);
        Client = new PinterestClient(new HttpClient(pinterest) { BaseAddress = settings.Address }, settings, Budget);
    }

    public RequestBudget Budget { get; }

    public PinterestClient Client { get; }

    public void Dispose()
    {
        Client.Dispose();

        if (Directory.Exists(_folder))
            Directory.Delete(_folder, recursive: true);
    }
}
