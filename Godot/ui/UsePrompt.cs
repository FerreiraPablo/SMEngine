using Engine.Core;
using Engine.World;
using Godot;

namespace Engine.Ui;

/// <summary>
/// A part of what is shown over play: the prompt of the thing the player can use where they stand
/// (<see cref="Room.PromptedBy"/>), beside that thing, with the picture of the button its action is on for the device
/// played with (<see cref="MessageLettering.GlyphOfInput"/>) and its words. It shows only while the player is in reach
/// of such a thing. A game's own display over play (<see cref="GameHud"/>) holds one and has it told of the room on
/// every update (<see cref="Refresh"/>).
/// </summary>
public partial class UsePrompt : Node2D
{
    /// <summary>The button's picture.</summary>
    private readonly TextureRect _button = new() { Name = "Button" };

    /// <summary>The words.</summary>
    private readonly PixelText _text = new() { Name = "Words" };

    /// <summary>A prompt, showing nothing.</summary>
    public UsePrompt()
    {
        AddChild(_button);
        AddChild(_text);
        Visible = false;
    }

    /// <summary>The lettering the words are in; null for none, which shows no words.</summary>
    public LetterFont? Font
    {
        get => _text.Font;
        set => _text.Font = value;
    }

    /// <summary>How far above the top of the thing's region the prompt's foot lies, in pixels.</summary>
    [Export]
    public int Rise { get; set; } = 4;

    /// <summary>How far the words stand from the button's picture, in pixels.</summary>
    [Export]
    public int Gap { get; set; } = 2;

    /// <summary>
    /// Gives the picture drawn for an action where no controller's button names one, as a keyboard's key, by the
    /// action's name; null, or an answer of null, for none.
    /// </summary>
    public Func<string, string?>? WithoutController { get; set; }

    /// <summary>The thing whose prompt is shown; null while none is.</summary>
    public Trigger? Shown { get; private set; }

    /// <summary>The picture of the button shown, by its path in the assets tree; empty while none is.</summary>
    public string Glyph { get; private set; } = "";

    /// <summary>The words shown, by their name in the game's languages; empty while none are.</summary>
    public string Words { get; private set; } = "";

    /// <summary>Shows the prompt of the thing the player can use in <paramref name="room"/> now, or nothing where there is none.</summary>
    /// <param name="session">The game, whose bindings say which button the action is on, and whose words are shown.</param>
    /// <param name="room">The room being played.</param>
    /// <param name="lettering">The lettering of the game's messages, which has the buttons' pictures.</param>
    public void Refresh(GameSession session, Room room, MessageLettering lettering)
    {
        ArgumentNullException.ThrowIfNull(session);
        ArgumentNullException.ThrowIfNull(room);
        ArgumentNullException.ThrowIfNull(lettering);
        Trigger? prompted = room.PromptedBy;
        Visible = prompted is not null;
        if (prompted is null)
        {
            (Shown, Glyph, Words) = (null, "", "");
            return;
        }

        string glyph = lettering.GlyphOfInput(session, prompted.UsedBy, () => WithoutController?.Invoke(prompted.UsedBy)) ?? "";
        if (!ReferenceEquals(prompted, Shown) || glyph != Glyph)
        {
            (Shown, Glyph, Words) = (prompted, glyph, prompted.Prompt);
            _button.Texture = glyph.Length > 0 ? session.Content.LoadTexture(glyph) : null;
            _text.Text = session.Text.Get(prompted.Prompt);
        }

        // The button, then the words, their middle over the middle of the thing's region and their foot above its top.
        Vector2 button = _button.Texture?.GetSize() ?? Vector2.Zero;
        int words = Font is { } font ? font.WidthOf(_text.Text) : 0, tall = Math.Max((int)button.Y, Font?.LineHeight ?? 0);
        int wide = (int)button.X + (button.X > 0 && words > 0 ? Gap : 0) + words;
        Engine.Shared.PixelRect area = prompted.Area;
        Position = room.Position + new Vector2(area.Left + area.Width / 2 - wide / 2, area.Top - Rise - tall);
        _button.Position = new Vector2(0, tall - button.Y);
        _text.Position = new Vector2(wide - words, tall - (Font?.LineHeight ?? 0));
    }
}
