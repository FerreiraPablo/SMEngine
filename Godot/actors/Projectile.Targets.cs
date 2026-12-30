using Engine.Content;
using Engine.Actors.Components;
using Engine.Collision;
using Engine.Mods;
using Engine.Shared;
using Engine.World;
using Godot;

namespace Engine.Actors;

public partial class Projectile
{
    /// <summary>Whether hits of a side can land on it now, as one that can be shot down is hit by the player's.</summary>
    /// <param name="side">Whose hit it is: the player's, the enemies' or the room's.</param>
    /// <returns>True where one can.</returns>
    public virtual bool IsHitBy(HitSide side) =>
        _settings.MetByShot != ProjectileMetBy.Ignored && side != Side && !HasEnded && (!IsShotDown || _meetingShots)
        && !IsSpent;

    /// <summary>
    /// Whether the projectile delivers its hit at the moment. Its settings say whether it ever does; a projectile of
    /// its own class that is harmless for part of its life says when here.
    /// </summary>
    protected virtual bool DeliversHitNow => _settings.DeliversHit;

    /// <summary>Whether it harms what it meets now: shot down, it does, whatever its settings said of it.</summary>
    protected virtual bool HarmsNow => IsShotDown || DeliversHitNow;

    /// <summary>
    /// Whether it stays through every touch of its target from here on, whatever its settings say and though it was
    /// shot down: it harms the one it touches again each time that one can be harmed. A kind whose pictures say when
    /// it becomes so sets it, as a cued projectile does on its timeline's cue.
    /// </summary>
    protected virtual bool OutlastsTouch { get; set; }

    /// <summary>How it meets its target now: one that outlasts a touch stays; else, shot down, it ends on it, whatever its settings said of it.</summary>
    protected virtual ProjectileTarget MeetsTargetAs =>
        OutlastsTouch ? ProjectileTarget.PassesThroughAndRehits
        : IsShotDown ? ProjectileTarget.Ends
        : _settings.MeetingTarget;

    /// <summary>Takes a hit that landed on it, which shoots it down, is turned back by it or does nothing, as its settings say.</summary>
    /// <param name="hit">The hit.</param>
    /// <param name="part">The part of it the hit landed on.</param>
    /// <returns>What became of the hit.</returns>
    public virtual HitResult TakeHit(Hit hit, Collider part)
    {
        Room room = Room;
        switch (_settings.MetByShot)
        {
            case ProjectileMetBy.Destroyed:
                // Shot down, it stays where it is: it holds still, stops shots no longer, harms what it touches and
                // ends on it. One with an end of its own plays it, from the start again for each shot that strikes
                // it, and leaves what it drops as that end is over, in the place it held; one with none goes on its
                // next update (Step).
                Components.StateMachine<Projectile> stage = Stage.Of(this);
                if (stage.Current is BeingSpent spent)
                    spent.WasShotDown = true;
                else if (stage.Current is not ShotDown)
                    stage.ChangeTo(new ShotDown());
                Velocity = PixelVelocity.Zero;
                if (_settings.ShotTimeline.Length > 0)
                    PlayTimeline(_settings.ShotTimeline);
                return HitResult.Destroyed;
            case ProjectileMetBy.Stops:
                return HitResult.Absorbed;
            default:
                return HitResult.Ignored;
        }
    }

    /// <summary>
    /// Tries the player's shot against one enemy, where the shot stands. The enemy asks, through the room, in its
    /// own turn. An enemy that takes its turn with the room's objects is reached there as it is reached while the
    /// shot moves: by what of the shot meets terrain, for one that meets the room's things as it moves. One that
    /// stands as part of the room (<see cref="World.Room.IsStandingThing"/>) is not reached here at all. Returns
    /// whether the enemy answered the shot at all, by ignoring it too.
    /// </summary>
    /// <param name="enemy">The enemy whose turn it is.</param>
    /// <returns>True where the enemy answered it.</returns>
    internal virtual bool MeetEnemy(Enemy enemy)
    {
        if (HasEnded || !HarmsNow || Side != HitSide.Player)
            return false;

        // An enemy that stands as part of the room is blocks to a shot: the shot's hit lands on it as the shot
        // moves, by the squares it reached, and its squares stop the shot or let it by as blocks do. It is not
        // tried again here, by the shot's body.
        if (StandsAsPartOfRoom(enemy))
            return false;
        PixelRect area = enemy.ActsWithObjects && _settings.MeetsTerrainBy != ProjectileTerrainBy.FrontEdge ? TerrainArea : Area;
        (_, bool answered) = MeetTargets(Room, area, target => ReferenceEquals(target, enemy), spends: true);
        return answered;
    }

    /// <summary>
    /// Tries an enemy's shot against what it harms, where it stands. The room does this for each once all have moved
    /// and the room's objects have played.
    /// </summary>
    internal virtual void MeetTargetsWhereItStands()
    {
        if (!HasEnded && HarmsNow)
            MeetTargets(Room, Area, landsOn: null);
    }

    /// <summary>
    /// Called when what its hit landed on turned it another way (<see cref="ITurnsShots"/>): -1, 0 or 1 across and
    /// down. A shot of the player's weapons is launched anew that way by them; a projectile of its own class that is
    /// no weapon's shot says here what becomes of it.
    /// </summary>
    /// <param name="player">The player whose shot it is.</param>
    /// <param name="across">-1 for left, 1 for right, 0 for neither.</param>
    /// <param name="down">-1 for up, 1 for down, 0 for neither.</param>
    protected internal virtual void OnTurned(Player player, int across, int down)
    {
        ArgumentNullException.ThrowIfNull(player);
        player.Weapons.LaunchAnew(player, this, across, down);
    }

    /// <summary>Called for each target the projectile's hit landed on, with what the hit did.</summary>
    /// <param name="room">The room it is in.</param>
    /// <param name="target">What the hit landed on.</param>
    /// <param name="result">What the target made of it, ignoring it among the answers.</param>
    protected virtual void OnMetTarget(Room room, IHittable target, HitResult result)
    {
    }

    /// <summary>Where the nearest live enemy is, or null when there is none.</summary>
    /// <param name="room">The room whose enemies are looked through.</param>
    /// <returns>The place; none where no enemy is alive.</returns>
    protected virtual PixelPosition? NearestEnemy(Room room)
    {
        Enemy? nearest = null;
        long best = long.MaxValue;
        foreach (Enemy enemy in room.Enemies)
        {
            if (enemy.IsDead)
                continue;
            long across = enemy.Position.X.Whole - Position.X.Whole, down = enemy.Position.Y.Whole - Position.Y.Whole;
            long distance = across * across + down * down;
            if (distance < best)
            {
                best = distance;
                nearest = enemy;
            }
        }

        return nearest?.Position;
    }
}
