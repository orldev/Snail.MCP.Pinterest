using Snail.MCP.Pinterest.Domain;
using Snail.Sdk.Mcp.Hosting.Answers;

namespace Snail.MCP.Pinterest.Application.Ports;

/// <summary>The pictures of pins as Pinterest's CDN keeps them: no token goes with them and no request of the day's quota is spent.</summary>
public interface IPictures
{
    /// <summary>The bytes of <paramref name="picture"/>; refused when it is not on Pinterest's CDN or is too big to show.</summary>
    Task<Answer<PictureContent>> GetAsync(Picture picture, CancellationToken cancellationToken);
}
