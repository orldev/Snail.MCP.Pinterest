namespace Snail.MCP.Pinterest.Domain;

/// <summary>A pin of the account.</summary>
/// <param name="Id">Pinterest's id of the pin.</param>
/// <param name="Title">Its title; empty when it has none.</param>
/// <param name="Description">Its description; empty when it has none.</param>
/// <param name="AltText">The words that describe its picture; empty when it has none.</param>
/// <param name="Link">The page it leads to; null when it leads nowhere.</param>
/// <param name="BoardId">The board it is on.</param>
/// <param name="SectionId">The section of the board it is in; null when it is in none.</param>
/// <param name="CreatedAt">When it was saved, as Pinterest writes it.</param>
/// <param name="MediaType">image, video, multiple_images, multiple_videos or multiple_mixed, as Pinterest names what it shows.</param>
/// <param name="DominantColor">The colour its picture is mostly, such as #6E7874; null when Pinterest does not say.</param>
/// <param name="Picture">Its largest picture, or the cover of a video, or the first of several; null when it has none.</param>
/// <param name="Preview">The same picture 600 pixels wide, to look at; the largest when there is no such size, null when it has none.</param>
/// <param name="IsOwner">Whether the account made the pin rather than saved someone else's.</param>
public sealed record Pin(
    string Id,
    string Title,
    string Description,
    string AltText,
    string? Link,
    string BoardId,
    string? SectionId,
    string? CreatedAt,
    string MediaType,
    string? DominantColor,
    Picture? Picture,
    Picture? Preview,
    bool IsOwner);

/// <summary>A picture's bytes as they came from the CDN.</summary>
/// <param name="Bytes">The file.</param>
/// <param name="MimeType">What it is, such as image/jpeg.</param>
public sealed record PictureContent(ReadOnlyMemory<byte> Bytes, string MimeType);

/// <summary>A picture on Pinterest's CDN.</summary>
/// <param name="Url">Its address.</param>
/// <param name="Width">Its width in pixels; 0 when Pinterest does not say.</param>
/// <param name="Height">Its height in pixels; 0 when Pinterest does not say.</param>
public sealed record Picture(string Url, int Width, int Height);
