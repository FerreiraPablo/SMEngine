using Engine.Actors.Components;
using Engine.Collision;
using Engine.Content;
using Engine.Core;
using Engine.Mods;
using Engine.Shared;
using Engine.World;
using Godot;

namespace Engine.Actors;

public abstract partial class Enemy
{
    /// <summary>The shot of the given name from its data file.</summary>
    /// <param name="name">The shot, by its name among the definition's <c>shots</c>.</param>
    /// <returns>The shot, ready to be launched; a name its data has none of is an error.</returns>
    /// <exception cref="InvalidOperationException">The enemy's data gives it no shot of that name.</exception>
    protected virtual ShotType Shot(string name) =>
        _shots.TryGetValue(name, out ShotType? shot) ? shot : throw new InvalidOperationException($"The enemy \"{Name}\" has no shot named \"{name}\".");

    /// <summary>
    /// Launches one of its shots from <paramref name="at"/> at <paramref name="velocity"/>, and returns the
    /// projectile. The shot begins on the whole pixels of the place given, whatever part of a pixel the enemy's own
    /// place lends it, which keeps a shot's path the same wherever the enemy stands within its pixel; with
    /// <paramref name="keepsPartPixel"/> it begins exactly there, part of a pixel and all, for a kind that asks it.
    /// </summary>
    /// <param name="shot">The shot, by its name among the definition's <c>shots</c>.</param>
    /// <param name="at">Where in the room it is launched from.</param>
    /// <param name="velocity">Its speed across and down, in pixels an update.</param>
    /// <param name="keepsPartPixel">Whether it begins exactly there, and not on the whole pixel; on the whole pixel when not given.</param>
    /// <returns>The shot launched. One the room had no place for is in no room: it has ended.</returns>
    protected virtual Projectile Fire(string shot, PixelPosition at, PixelVelocity velocity, bool keepsPartPixel = false)
    {
        ShotType type = Shot(shot);
        Projectile projectile = type.Launch(keepsPartPixel ? at : PixelPosition.FromWhole(at.X.Whole, at.Y.Whole), velocity, HitSide.Enemies, this, this);

        // With no place free in the room the shot is not fired: what is returned is in no room, and is done with.
        if (Room.Spawn(projectile) && type.Sound.Length > 0)
            Room.Sounds.Request(type.Sound, channel: "enemies", from: this);
        return projectile;
    }

    /// <summary>Launches one of its shots from <paramref name="at"/> straight toward <paramref name="target"/> at <paramref name="speed"/>.</summary>
    /// <param name="shot">The shot, by its name among the definition's <c>shots</c>.</param>
    /// <param name="at">Where in the room it is launched from.</param>
    /// <param name="target">Where in the room it is aimed.</param>
    /// <param name="speed">How fast it flies, in pixels an update.</param>
    /// <returns>The shot launched.</returns>
    protected virtual Projectile FireAt(string shot, PixelPosition at, PixelPosition target, Pixels speed) =>
        Fire(shot, at, Heading.Toward(at, target).Velocity(speed));

    /// <summary>
    /// Launches a volley of one of its shots from <paramref name="at"/>, one along each of <paramref name="headings"/>
    /// in the order given, each at <paramref name="speed"/>. Returns the shots launched, in that order.
    /// </summary>
    /// <param name="shot">The shot, by its name among the definition's <c>shots</c>.</param>
    /// <param name="at">Where in the room they are launched from.</param>
    /// <param name="speed">How fast each flies, in pixels an update.</param>
    /// <param name="headings">The way each flies, in the order they are launched.</param>
    /// <returns>The shots launched, in that order.</returns>
    protected virtual IReadOnlyList<Projectile> FireVolley(string shot, PixelPosition at, Pixels speed, IEnumerable<Heading> headings)
    {
        ArgumentNullException.ThrowIfNull(headings);
        return [.. headings.Select(heading => Fire(shot, at, heading.Velocity(speed)))];
    }

    /// <summary>
    /// Launches a fan of <paramref name="count"/> of one of its shots from <paramref name="at"/>, spread evenly about
    /// <paramref name="middle"/> with <paramref name="between"/> of a turn from each to the next
    /// (<see cref="Heading.PerTurn"/> to a whole turn), from the one furthest back round to the one furthest on.
    /// </summary>
    /// <param name="shot">The shot, by its name among the definition's <c>shots</c>.</param>
    /// <param name="at">Where in the room they are launched from.</param>
    /// <param name="speed">How fast each flies, in pixels an update.</param>
    /// <param name="middle">The way the middle of the fan points.</param>
    /// <param name="count">How many shots.</param>
    /// <param name="between">The angle between one and the next, in steps of a turn of 65536.</param>
    /// <returns>The shots launched, from one edge of the fan to the other.</returns>
    protected virtual IReadOnlyList<Projectile> FireFan(string shot, PixelPosition at, Pixels speed, Heading middle, int count, int between)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(count);
        Heading first = middle.Turned(-between * (count - 1) / 2);
        return FireVolley(shot, at, speed, Enumerable.Range(0, count).Select(index => first.Turned(between * index)));
    }

    /// <summary>
    /// Launches a ring of <paramref name="count"/> of one of its shots from <paramref name="at"/>, evenly all the way
    /// round, the first along <paramref name="from"/>.
    /// </summary>
    /// <param name="shot">The shot, by its name among the definition's <c>shots</c>.</param>
    /// <param name="at">Where in the room they are launched from.</param>
    /// <param name="speed">How fast each flies, in pixels an update.</param>
    /// <param name="count">How many shots.</param>
    /// <param name="from">The way the first flies; straight right where none is given.</param>
    /// <returns>The shots launched, in turn round the ring.</returns>
    protected virtual IReadOnlyList<Projectile> FireRing(string shot, PixelPosition at, Pixels speed, int count, Heading from = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(count);
        return FireVolley(shot, at, speed, Enumerable.Range(0, count).Select(index => from.Turned(Heading.PerTurn / count * index)));
    }
}
