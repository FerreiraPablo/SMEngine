using Engine.Mods;
using Engine.Shared;
using Godot;

namespace Engine.World.Objects;

/// <summary>
/// A region of the room that keeps the player in a condition (<see cref="Actors.PlayerConditions"/>) for as long as
/// their body is in it, and lets it go as they leave it or the room.
/// </summary>
/// <remarks>
/// <code>
/// "Spores": { "kind": "condition_region", "at": [320, 96], "size": [64, 48], "condition": "drowsy" }
/// </code>
/// </remarks>
[ModOverridable]
public partial class ConditionRegion : RoomObject
{
    /// <summary>The region's width and height, in pixels; its top-left is where this node stands.</summary>
    [Export]
    public virtual Vector2I Size { get; set; } = new(16, 16);

    /// <summary>The condition it keeps the player in, by its name in the player's values.</summary>
    [Export]
    public virtual string Condition { get; set; } = "";

    /// <summary>
    /// Whether a condition that steers toward a place steers toward the region's middle
    /// (<see cref="Engine.Values.PlayerConditionData.SteersToward"/>).
    /// </summary>
    [Export]
    public virtual bool SteersToMiddle { get; set; }

    /// <summary>The region of the room it covers.</summary>
    public virtual PixelRect Area => Region.Of(this, Size);

    /// <summary>Whether it keeps the player in its condition now.</summary>
    public virtual bool Keeps { get; private set; }

    /// <inheritdoc/>
    protected override void OnMeetPlayer()
    {
        PixelRect area = Area;
        bool inside = Condition.Length > 0 && area.Overlaps(Room.Player.BodyRect);
        if (inside)
            Room.Player.Conditions.Hold(Condition, this, SteersToMiddle ? PixelPosition.FromWhole(area.Left + area.Width / 2, area.Top + area.Height / 2) : null);
        else if (Keeps)
            Room.Player.Conditions.LetGo(Condition, this);
        Keeps = inside;
    }
}
