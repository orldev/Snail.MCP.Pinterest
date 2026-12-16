namespace Snail.MCP.Pinterest.Tools;

/// <summary>What a model reads about the tools: instructions it acts on, changed with care, apart from the words a person reads.</summary>
/// <remarks>Attributes take constants, so every description is static and a guard test can hold its words to the code.</remarks>
internal static class ToolDescriptions
{
    public const string Diagnose = "Say what state this server is in: its version, which Pinterest it asks (the account or the sandbox), the day's request quota, and the account the token belongs to, or what to set when there is no token or Pinterest refuses it. Asking for the account spends one request of the quota. Changes nothing.";

    public const string ListBoards = "List a page of the account's boards: id, name, description, privacy (PUBLIC, PROTECTED or SECRET), pins, followers, collaborators (more than 0 is a group board, where other people's pins live too) and cover. Spends one request of the quota per page. Changes nothing.";

    public const string GetBoard = "Read one board of the account by its id, with the same fields pinterest_list_boards gives. Spends one request of the quota. Changes nothing.";

    public const string ListSections = "List a page of the sections of one board: id and name. Spends one request of the quota per page. Changes nothing.";

    public const string ListPins = "List a page of pins: of one section when boardId and sectionId are given, of one board when only boardId is, of the whole account when neither is. Each pin has id, title, description, altText, link, boardId, sectionId, createdAt, mediaType, dominantColor, the address of its largest picture, and isOwner (false for a pin saved from someone else). Spends one request of the quota per page. Changes nothing.";

    public const string GetPin = "Read one pin by its id, with the same fields pinterest_list_pins gives. Spends one request of the quota. Changes nothing.";

    public const string ViewPin = "Show one pin by its id: the fields pinterest_get_pin gives and its picture 600 pixels wide (the cover of a video, the first of several), to look at its style or contents. Spends one request of the quota; the picture comes from Pinterest's CDN and spends none. Changes nothing.";

    /// <summary>The limit is <see cref="ToolArguments.MostPageSize"/>; a guard test holds the words to it.</summary>
    public const string PageSize = "How many items the page holds, 1 to 250; 25 when not given. A bigger page spends the quota on fewer requests.";

    public const string Bookmark = "The next value of the page before, to read the page after it; leave it out for the first page.";

    public const string BoardId = "The id of a board, as pinterest_list_boards gives it: digits only.";

    public const string PinsBoardId = "The id of the board whose pins to list, as pinterest_list_boards gives it; leave it out for the pins of the whole account.";

    public const string SectionId = "The id of a section of that board, as pinterest_list_sections gives it; needs boardId.";

    public const string PinId = "The id of a pin, as pinterest_list_pins gives it: digits only.";
}
