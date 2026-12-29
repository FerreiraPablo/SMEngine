using Engine.Looks;
using Engine.Ui;
using Godot;

namespace Engine.World;

/// <summary>
/// Words a thing of a room says while play goes on (<see cref="Room.Say"/>): shown above the thing, following it, for a
/// count of updates, and then gone. It is shown and nothing more: nothing of play reads it, and it takes no control
/// from the player.
/// </summary>
public partial class SpokenLine : Node2D
{
    /// <summary>The words, drawn.</summary>
    private readonly PixelText _text = new() { Name = "Words" };

    /// <summary>How far above the speaker's place the foot of the words lies.</summary>
    private readonly int _rise;

    /// <summary>The words said by <paramref name="speaker"/>, for <paramref name="updates"/> updates.</summary>
    /// <param name="speaker">The thing of the room that says them.</param>
    /// <param name="words">The words, by their name in the game's languages.</param>
    /// <param name="written">The words written out in the language played.</param>
    /// <param name="updates">How many updates they are shown for.</param>
    /// <param name="font">The lettering they are in; null for none, which shows nothing.</param>
    /// <param name="rise">How far above the speaker's place their foot lies, in pixels.</param>
    internal SpokenLine(Node2D speaker, string words, string written, int updates, LetterFont? font, int rise)
    {
        (Speaker, Words, UpdatesLeft, _rise) = (speaker, words, updates, rise);
        Name = "SpokenLine";
        ZIndex = RoomDepth.InFrontOfRoom;
        ZAsRelative = false;
        string[] lines = written.Split('\n');
        _text.Font = font;
        _text.Text = written;
        _text.Position = font is null
            ? Vector2.Zero
            : new Vector2(-lines.Max(font.WidthOf) / 2, -font.LineHeight * lines.Length);
        AddChild(_text);
        Follow();
    }

    /// <summary>For the engine, which makes nodes with no arguments.</summary>
    public SpokenLine()
        : this(new Node2D(), "", "", 0, null, 0)
    {
    }

    /// <summary>The thing of the room that says the words.</summary>
    public Node2D Speaker { get; }

    /// <summary>The words, by their name in the game's languages.</summary>
    public string Words { get; }

    /// <summary>How many updates more they are shown for.</summary>
    public int UpdatesLeft { get; internal set; }

    /// <summary>Puts the words above the speaker where it is shown.</summary>
    internal void Follow() => Position = Speaker.Position + new Vector2(0, -_rise);
}

/// <summary>
/// A choice among several lines for a thing to say, so that it never says the same one twice running. It draws from a
/// chance of its own (<see cref="LookChance"/>), never from play's: what is said changes nothing of play.
/// </summary>
/// <param name="lines">The lines chosen among, each by its name in the game's languages; one at least.</param>
/// <param name="chance">The chance it draws from, as one begun from the room's name and the speaker's.</param>
public sealed class LineChoice(IReadOnlyList<string> lines, LookChance chance)
{
    /// <summary>The line chosen last; less than nought before any.</summary>
    private int _last = -1;

    /// <summary>The next line to say: any of them at first, and after that any but the one said last, where there is more than one.</summary>
    /// <returns>The line, by its name.</returns>
    /// <exception cref="InvalidOperationException">There are no lines to choose among.</exception>
    public string Next()
    {
        if (lines.Count == 0)
            throw new InvalidOperationException("A choice among lines to say has no lines.");
        if (lines.Count == 1)
            return lines[_last = 0];
        if (_last < 0)
            return lines[_last = chance.Below(lines.Count)];

        // One of the others, each as likely: a draw among one fewer, stepped past the one said last.
        int drawn = chance.Below(lines.Count - 1);
        return lines[_last = drawn >= _last ? drawn + 1 : drawn];
    }
}
