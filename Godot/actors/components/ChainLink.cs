using Engine.Collision;
using Engine.Shared;
using Godot;

namespace Engine.Actors.Components;

/// <summary>One link of a <see cref="Chain"/>.</summary>
public sealed class ChainLink
{
    internal ChainLink(int index) => Index = index;

    /// <summary>Whether it was hidden when its visual was last shown or hidden for it; null before the first time.</summary>
    internal bool? SettledHidden { get; set; }

    /// <summary>Which link of its chain it is, from 0.</summary>
    public int Index { get; }

    /// <summary>Where it is, in the room.</summary>
    public PixelPosition Position { get; set; }

    /// <summary>The way it points, in 256ths of a turn, where its rule says one.</summary>
    public int Pointing { get; set; }

    /// <summary>Whether it is not to be seen.</summary>
    public bool Hidden { get; set; }

    /// <summary>The visual of its owner's that shows it; none for a link shown another way.</summary>
    public ActorVisual? Visual { get; set; }

    /// <summary>The collider of its owner's that is met where it is; none for a link nothing meets.</summary>
    public Collider? Collider { get; private set; }

    /// <summary>How far its collider reaches each way from its place, in pixels.</summary>
    public int ColliderReach { get; private set; }

    /// <summary>Gives it <paramref name="collider"/>, a square reaching <paramref name="reach"/> pixels each way from its place.</summary>
    public void Meet(Collider collider, int reach)
    {
        ArgumentNullException.ThrowIfNull(collider);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(reach);
        (Collider, ColliderReach) = (collider, reach);
    }
}
