using Engine.Actors;
using Engine.World;
using Godot;

namespace Engine.Ui;

/// <summary>
/// A part of what is shown over play: the bar of the health of the boss being fought (<see cref="Room.BossFought"/>),
/// with a mark where each of its stages begins (<see cref="Boss.StageMarks"/>). It shows from the fight's start to its
/// end and at no other time. A game's own display over play (<see cref="GameHud"/>) holds one, places it, and has it
/// told of the room on every update (<see cref="Refresh"/>).
/// </summary>
public partial class BossBar : Node2D
{
    /// <summary>How wide and how tall the bar is, in pixels.</summary>
    [Export]
    public Vector2I Size { get; set; } = new(96, 6);

    /// <summary>The colour of the bar where the health is gone.</summary>
    [Export]
    public Color Ground { get; set; } = Colors.Black;

    /// <summary>The colour of the health left.</summary>
    [Export]
    public Color Fill { get; set; } = Colors.White;

    /// <summary>The colour of a stage's mark.</summary>
    [Export]
    public Color Mark { get; set; } = Colors.Gray;

    /// <summary>The boss it shows the health of; null while none is fought, and it shows nothing.</summary>
    public Boss? Shown { get; private set; }

    /// <summary>How many of the bar's pixels across the health left fills: all of them at full health, and one at least while any is left.</summary>
    public int FilledPixels { get; private set; }

    /// <summary>How far across the bar each stage's mark stands, in pixels from its left, in the order the boss gives them.</summary>
    public IReadOnlyList<int> MarkPixels { get; private set; } = [];

    /// <summary>Shows the health of the boss being fought in <paramref name="room"/> as it is now, or nothing where none is.</summary>
    /// <param name="room">The room being played.</param>
    public void Refresh(Room room)
    {
        ArgumentNullException.ThrowIfNull(room);
        Shown = room.BossFought;
        Visible = Shown is not null;
        if (Shown is { } boss)
        {
            int most = boss.Health.Maximum;
            FilledPixels = (int)(((long)boss.Health.Current * Size.X + most - 1) / most);
            MarkPixels = [.. boss.StageMarks.Select(health => (int)((long)health * Size.X / most))];
        }

        QueueRedraw();
    }

    /// <inheritdoc/>
    public override void _Draw()
    {
        if (Shown is null)
            return;
        DrawRect(new Rect2(Vector2.Zero, Size), Ground);
        DrawRect(new Rect2(0, 0, FilledPixels, Size.Y), Fill);
        foreach (int mark in MarkPixels)
            DrawRect(new Rect2(mark, 0, 1, Size.Y), Mark);
    }
}
