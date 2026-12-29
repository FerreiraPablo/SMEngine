using Godot;

namespace Engine.Actors;

/// <summary>
/// What of a pool's count one firing holds, or one projectile: for as long as a projectile of it is out, and after
/// for as long as what they left on ending is still there.
/// </summary>
public class ShotHolding
{
    private readonly int _count;
    private readonly int? _countLeft;

    /// <summary>
    /// A holding of <paramref name="count"/> of <paramref name="pool"/>'s count, of which what its projectiles leave
    /// goes on holding <paramref name="countLeft"/>, or all of it where none is given.
    /// </summary>
    public ShotHolding(string pool, int count, int? countLeft = null)
    {
        Pool = pool;
        _count = count;
        _countLeft = countLeft;
    }

    /// <summary>The pool it holds of.</summary>
    public string Pool { get; }

    /// <summary>The name of the weapon whose firing it is; empty for a projectile no weapon fired.</summary>
    public string Weapon { get; init; } = "";

    /// <summary>The projectiles it holds for.</summary>
    public List<Projectile> Shots { get; } = [];

    /// <summary>What its projectiles left as they ended.</summary>
    public List<Node> Left { get; } = [];

    /// <summary>Whether a projectile it holds for is still out, one that counts for nothing (<see cref="ProjectileSettings.HoldsNoPlace"/>) aside.</summary>
    public bool ShotsOut => Shots.Any(Holds);

    /// <summary>Whether <paramref name="shot"/> counts: it is still out, and its settings do not give its count up.</summary>
    private static bool Holds(Projectile shot) => GodotObject.IsInstanceValid(shot) && !shot.HasEnded && !shot.Settings.HoldsNoPlace;

    /// <summary>How many of the pool's count it holds: all it took while a projectile is out, and what is left holds after.</summary>
    public int Count => ShotsOut ? _count : Math.Min(_count, _countLeft ?? _count);

    /// <summary>Whether it holds anything yet: a projectile of it is out, or something one left is still there.</summary>
    public virtual bool StillHolds => ShotsOut || Left.Any(GodotObject.IsInstanceValid);
}
