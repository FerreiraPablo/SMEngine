namespace Engine.Values;

/// <summary>
/// A look (#5311): a folder of a mod, <c>looks/&lt;name&gt;/</c>, whose <c>look.json</c> this is. It says what the look is a
/// look of, the pens it draws with, each at a depth and with a shader of its own, and the file of its code, where it has
/// any. A look sees the game and never changes it, so it stays on while play is held to the game's own.
/// </summary>
[Engine.Json.JsonSerializable]
public sealed partial class LookData
{
    /// <summary>What it is a look of.</summary>
    public LookOf Of { get; set; }

    /// <summary>For a look of the HUD, what it is as a style of the HUD; none for a look of anything else.</summary>
    public LookHudData? Hud { get; set; }

    /// <summary>The rooms it is a look of, each by its file's path; none for every room of the areas it names, or every room.</summary>
    public List<string>? Rooms { get; set; }

    /// <summary>The areas of whose rooms it is a look, each by its name; none for every area.</summary>
    public List<string>? Areas { get; set; }

    /// <summary>
    /// What the display must be for it to be shown: each of [the display's conditions](names.md#display-conditions) by its
    /// name, with whether it must be so or must not. None for whatever the display is.
    /// </summary>
    public Dictionary<string, bool>? Display { get; set; }

    /// <summary>The pens it draws with, each by a name of its own, which its code asks for it by.</summary>
    public Dictionary<string, LookPenData> Pens { get; set; } = [];

    /// <summary>
    /// Its passes, each by a name of its own: pictures of its own that a shader draws anew from what it drew the frame
    /// before, as a surface's waves or a trail are worked out, which its pens' shaders read. None for a look with none.
    /// </summary>
    public Dictionary<string, LookPassData>? Passes { get; set; }

    /// <summary>The file of its code, by its path: one in its own folder, under <c>looks/</c>. None for a look that is data and shaders alone.</summary>
    public string? Code { get; set; }
}
