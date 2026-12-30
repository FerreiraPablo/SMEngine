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
    /// <summary>
    /// Tries each of the player's shots against this one of the enemies' shots, in its turn of the room's pass.
    /// Whether it stops shots at all is asked once, as its turn begins: the first of the player's shots to strike it
    /// shoots it down, and the rest that stand in its square on the same update are spent on it all the same, each
    /// starting its end over.
    /// </summary>
    /// <param name="shots">The player's shots in the room, in the order they are tried.</param>
    internal virtual void MeetShots(IEnumerable<Projectile> shots)
    {
        if (!IsHitBy(HitSide.Player))
            return;
        _meetingShots = true;
        foreach (Projectile shot in shots)
            shot.MeetShot(this);
        _meetingShots = false;
    }

    /// <summary>
    /// Tries the player's shot against one of the enemies' shots, where each stands. The room does this for every
    /// pair once all have moved and the enemies' shots have been tried against the player. The two meet when their
    /// areas overlap; or, where the game gives squares for shots to meet in
    /// (<see cref="Engine.Core.PlayRules.ShotMeetingSquare"/>), when they stand in the same square of the room,
    /// whatever their sizes.
    /// </summary>
    /// <param name="enemyShot">The enemies' shot it is tried against.</param>
    protected virtual void MeetShot(Projectile enemyShot)
    {
        // One an enemy's answer has spent still meets their shots on that update, unless its class says it does not.
        // One spent on a shot of theirs in this same pass is only marked, and shoots down every other of their shots
        // that stands in its square all the same.
        if (HasEnded || enemyShot.HasEnded || !HarmsNow || !MeetsShots || Side != HitSide.Player
            || (_fate?.Current is BeingSpent { OnTheirShots: false } && !MeetsShotsWhenSpent))
        {
            return;
        }
        int square = Room.Definition.PlayRules.ShotMeetingSquare;
        bool meet = square <= 0
            ? Area.Overlaps(enemyShot.Area)
            : SquareOf(Position.X.Whole, square) == SquareOf(enemyShot.Position.X.Whole, square)
                && SquareOf(Position.Y.Whole, square) == SquareOf(enemyShot.Position.Y.Whole, square);
        if (meet)
        {
            // It lands on the other where the other stands, whether their shapes or the squares decided that they met.
            // What the other makes of the hit is the other's own. The shot itself is only marked: it goes on its own
            // next step, with nothing left behind. One that passes through what it meets is not even marked.
            _alreadyHurt.Add(this);
            bool landed = false;
            foreach ((IHittable _, Collider _, HitResult result) in Room.DeliverHit(
                         Hit with { At = Position }, enemyShot.Area, from: _launcher, skipping: _alreadyHurt,
                         landsOn: target => ReferenceEquals(target, enemyShot)).ToList())
            {
                landed |= result != HitResult.Ignored;
            }

            if (landed && MeetsTargetAs == ProjectileTarget.Ends)
            {
                bool unspent = !IsSpent;
                Spend(Spent.LeavingNothing);
                if (unspent && _fate?.Current is BeingSpent spent)
                    spent.OnTheirShots = true;
            }
        }
    }

    /// <summary>
    /// Whether the projectile is tried against the other side's shots at all. A projectile of its own class that
    /// never meets them, as a bomb does not, says so here.
    /// </summary>
    protected virtual bool MeetsShots => true;

    /// <summary>
    /// Whether, spent by an enemy's answer, it is still tried against the enemies' shots in the room's pass of that
    /// update. It is: the answer only marks it, and it lies where it is until its own next update takes it away,
    /// shooting down what of theirs stands in its square meanwhile. A class whose shot the answer does take away
    /// says when it is not.
    /// </summary>
    protected virtual bool MeetsShotsWhenSpent => true;

    /// <summary>The square along one axis that holds a whole pixel, counted from the room's corner.</summary>
    /// <param name="pixel">The pixel, along that axis of the room.</param>
    /// <param name="square">The side of a square, in pixels.</param>
    /// <returns>The square's number, less than nothing for one left of or above the room.</returns>
    protected virtual int SquareOf(int pixel, int square) => (int)Math.Floor(pixel / (double)square);

    /// <summary>
    /// Ends a projectile that was shot down, once its end has played out: what it drops is rolled and left where it
    /// lies, and it is gone with nothing else left behind. Its drop is a thing of its own among what the room's
    /// enemies launch and leave: it takes a free place while the projectile still holds its own, and where the room
    /// has none free nothing is rolled and nothing is left. A roll of nothing takes that place all the same, for the
    /// pause of a spent drop.
    /// </summary>
    /// <param name="room">The room its drop is left in.</param>
    protected virtual void FinishShotDown(Room room)
    {
        bool holdsPlace = room.Launched.Has(this);
        if (_settings.Drops is { } drops && (!holdsPlace || room.HasFreePlace))
        {
            if (Pickups.Roll(room, drops) is { } drop)
            {
                Pickup left = Pickups.Of(drop, Position);
                if (room.Spawn(left) && room.TellsLooks)
                    left.TellMade(room, null);
            }
            else if (holdsPlace)
                room.HoldFreePlace(Position);
        }

        OnEnded(room);
        Leave(room);
    }
}
