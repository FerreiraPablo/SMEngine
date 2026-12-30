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
    /// Called for a projectile that meets terrain where each move ends, once it has moved the whole of
    /// <paramref name="distance"/> across or down and been tried against the terrain there, whether or not that ended
    /// it; not called for a move that something along its way cut short. A projectile of its own class that tries
    /// more of itself against the terrain than its settings say does so here (<see cref="StrikeTerrainAt"/>).
    /// </summary>
    /// <param name="room">The room it is in.</param>
    /// <param name="across">Whether the move was across; otherwise down.</param>
    /// <param name="distance">How far it moved; less than nothing for left or up.</param>
    protected virtual void OnMovedToMeetTerrain(Room room, bool across, Pixels distance)
    {
    }

    /// <summary>Whether it meets terrain where each move ends, by what it leads with or by its middle, and not along the way.</summary>
    protected virtual bool LeadsIntoTerrain =>
        _settings.MeetsTerrainBy is ProjectileTerrainBy.FrontEdge or ProjectileTerrainBy.LeadingSide
            or ProjectileTerrainBy.Middle;

    /// <summary>
    /// Tries the projectile's middle against the terrain where its move left it. Stopped, it ends there, inside what
    /// it met, and its hit lands on the terrain at that point. Returns whether it was stopped, and so has ended.
    /// </summary>
    /// <param name="room">The room whose terrain it is tried against.</param>
    /// <returns>True while it carries on.</returns>
    protected virtual bool MeetTerrainAtMiddle(Room room)
    {
        if (!StrikeTerrainAt(room, Position))
            return false;
        FeelTerrain(room);
        OnMetTerrain(room);
        End(room);
        return true;
    }

    /// <summary>
    /// Tries the point at <paramref name="point"/> against the terrain as the middle of a projectile that meets
    /// terrain by its middle is tried: the terrain there takes the projectile's hit if it stops the projectile there,
    /// or if the projectile passes through terrain and hits it. Nothing else comes of it here: the projectile neither
    /// moves nor ends, and nothing is told. Returns whether the terrain stops it at that point. For a projectile
    /// whose own class tries a point besides its middle, which says what being stopped there does.
    /// </summary>
    /// <param name="room">The room whose terrain, and what stands as part of it, take the hit.</param>
    /// <param name="point">The point, in the room; its whole pixel is what is tried.</param>
    /// <returns>True where the terrain stops it there.</returns>
    protected virtual bool StrikeTerrainAt(Room room, PixelPosition point)
    {
        ArgumentNullException.ThrowIfNull(room);
        var at = new PixelRect(point.X.Whole, point.Y.Whole, 1, 1);
        bool passes = _settings.MeetingTerrain is ProjectileTerrain.PassesThrough or ProjectileTerrain.PassesThroughAndHits;
        bool hitsTerrain = StrikesTerrainNow;
        // What stands as part of the room, a door's cap or a gate or its switch, is blocks to it: the square of the
        // room the point lies in stops it where such a thing lies over that square, and the thing takes its hit.
        PixelRect square = SquaresOf(room, at);
        bool stopped = !passes && (StopsWithin(room, at) || room.HasStandingSolidOver(square, _launcher));
        if (hitsTerrain && (passes || stopped))
            room.Terrain.TakeHit(Hit, at);
        HitStandingThings(room, square);
        return stopped;
    }

    /// <summary>The strip one pixel thick the projectile leads with, where it stands.</summary>
    /// <param name="across">Whether it goes across, and leads with a side; otherwise with its top or bottom.</param>
    /// <param name="backward">Whether it goes left, or up.</param>
    /// <returns>The strip, in the room's pixels.</returns>
    protected virtual PixelRect LeadingStrip(bool across, bool backward)
    {
        PixelRect area = Area;
        return across
            ? new PixelRect(backward ? area.Left : area.Right - 1, area.Top, 1, area.Height)
            : new PixelRect(area.Left, backward ? area.Top : area.Bottom - 1, area.Width, 1);
    }

    /// <summary>
    /// Tries the side the projectile leads with against the terrain, where its move from <paramref name="from"/> left
    /// it: any tile the side lies in that stops a body stops it, and it rests against that tile on whole pixels,
    /// unless that would put it back behind where the move began. Returns whether it was stopped, and so has ended.
    /// </summary>
    /// <param name="room">The room whose terrain it is tried against.</param>
    /// <param name="across">Whether the move was across; otherwise down.</param>
    /// <param name="backward">Whether it went left, or up.</param>
    /// <param name="from">Where the move began, which it is never put back behind.</param>
    /// <returns>True while it carries on.</returns>
    protected virtual bool MeetTerrainWithSide(Room room, bool across, bool backward, PixelPosition from)
    {
        PixelRect side = LeadingStrip(across, backward);
        int way = backward ? -1 : 1;
        bool passes = _settings.MeetingTerrain is ProjectileTerrain.PassesThrough or ProjectileTerrain.PassesThroughAndHits;
        bool hitsTerrain = StrikesTerrainNow;
        EdgeStop stop = passes ? EdgeStop.None : room.Terrain.StopsEdge(side, across ? way : 0, across ? 0 : way, SlopeTreatment.Wall);
        if (hitsTerrain && (passes || stop.Stopped))
            room.Terrain.TakeHit(Hit, side);
        if (!stop.Stopped)
            return false;

        RestAgainst(stop, across, way, from);
        FeelTerrain(room);
        OnMetTerrain(room);
        End(room);
        return true;
    }

    /// <summary>
    /// Puts the projectile where a tile that stopped its leading side leaves it: against that tile on whole pixels,
    /// its part of a pixel that way dropped, and no further back than where its move began.
    /// </summary>
    /// <param name="stop">What stopped it, with how many pixels back its side then lies, where it says.</param>
    /// <param name="across">Whether the move was across; otherwise down.</param>
    /// <param name="way">1 for a move right or down, -1 for one left or up.</param>
    /// <param name="from">Where the move began.</param>
    protected virtual void RestAgainst(EdgeStop stop, bool across, int way, PixelPosition from)
    {
        int whole = across ? Position.X.Whole : Position.Y.Whole, began = across ? from.X.Whole : from.Y.Whole;
        int rested = stop.Back is { } back ? whole - way * back : whole;
        if (way > 0 ? rested < began : rested > began)
            rested = began;
        Position = across
            ? new PixelPosition(Pixels.FromWhole(rested), Position.Y)
            : new PixelPosition(Position.X, Pixels.FromWhole(rested));
    }

    /// <summary>
    /// Tries a projectile that leads with its edge against the terrain where it was launched, before it has moved:
    /// across first, if it is launched across, then up or down if that did not stop it, each the way it will go. Where
    /// the game's rules say so (<see cref="Core.PlayRules.ShotAtLaunchTriedGoingRightAndDown"/>), not yet moving it is
    /// tried as one going right and down is, whichever way it will go, but for one launched straight left, which is
    /// tried going left. Returns whether the terrain stopped it.
    /// </summary>
    /// <param name="room">The room it was launched into.</param>
    /// <returns>True while it carries on.</returns>
    protected virtual bool MeetTerrainAtLaunch(Room room)
    {
        bool asRightAndDown = room.Definition.PlayRules.ShotAtLaunchTriedGoingRightAndDown;
        return (_launchedAcross != 0 && MeetTerrainWithEdge(room, across: true, backward: _launchedAcross < 0 && (!asRightAndDown || _launchedDown == 0)))
            || (!HasEnded && _launchedDown != 0 && MeetTerrainWithEdge(room, across: false, backward: !asRightAndDown && _launchedDown < 0));
    }

    /// <summary>
    /// Tries the edge the projectile leads with against the terrain, where it stands: its hit lands on every tile the
    /// edge reached, and the terrain stops it only if every one of them does. Returns whether it was stopped, and so
    /// has ended.
    /// </summary>
    /// <param name="room">The room.</param>
    /// <param name="across">Whether it is going across, and leads with a side; otherwise with its top or bottom.</param>
    /// <param name="backward">Whether it is going left, or up.</param>
    /// <returns>True while it carries on.</returns>
    protected virtual bool MeetTerrainWithEdge(Room room, bool across, bool backward)
    {
        PixelRect edge = LeadingStrip(across, backward);
        // A square of the room a way out lies over stops the edge, and so does one that something standing as part
        // of the room lies in, a door's cap or a gate: such a thing is blocks to the shot, like any others.
        ShotEdgeMeeting met = room.MeetShotEdge(edge, across, Position.X.Whole, Position.Y.Whole, _launcher);
        bool passes = _settings.MeetingTerrain is ProjectileTerrain.PassesThrough or ProjectileTerrain.PassesThroughAndHits;
        StrikeWithEdge(room, edge, across, met.Reached);
        if (passes || !met.Stops)
            return false;

        // It ends where its move left it: what it leaves is put at its front, if its settings say so.
        FeelTerrain(room);
        OnMetTerrain(room);
        End(room);
        return true;
    }

    /// <summary>
    /// Lands the projectile's hit where its front edge, <paramref name="edge"/>, met the terrain on a move across or not
    /// as <paramref name="across"/> says: on the tiles of <paramref name="reached"/>, the part of the edge the room's
    /// scan reached, where it strikes terrain (<see cref="StrikesTerrainNow"/>), and on whatever stands as part of the
    /// room in their squares, as on the tiles there. For a projectile whose own class reads the blocks its edge reaches
    /// some other way, as a game's scan of the blocks may.
    /// </summary>
    /// <param name="room">The room whose terrain, and what stands as part of it, take the hit.</param>
    /// <param name="edge">The whole strip it leads with, one pixel thick, in the room.</param>
    /// <param name="across">Whether the move was across; otherwise down.</param>
    /// <param name="reached">The part of <paramref name="edge"/> the scan reached; empty where it reached none, and nothing is hit.</param>
    protected virtual void StrikeWithEdge(Room room, PixelRect edge, bool across, PixelRect reached)
    {
        ArgumentNullException.ThrowIfNull(room);
        if (reached.IsEmpty)
            return;
        if (StrikesTerrainNow)
            room.Terrain.TakeHit(Hit, reached);
        HitStandingThings(room, SquaresOf(room, reached));
    }

    /// <summary>Whether its hit lands on the terrain it meets now: it harms now, and its settings have it hit what it meets.</summary>
    protected virtual bool StrikesTerrainNow => HarmsNow &&
        _settings.MeetingTerrain is ProjectileTerrain.EndsAndHits or ProjectileTerrain.PassesThroughAndHits;

    /// <summary>
    /// Whether the terrain stops the projectile where it stands, for one that meets it by its body or its middle: its
    /// body by anything solid in it and by the room's edge; its middle by what is solid at that point or a way out of
    /// the room there, and by nothing outside the room.
    /// </summary>
    /// <param name="room">The room it stands in.</param>
    /// <returns>True where it is stopped.</returns>
    protected virtual bool TerrainStops(Room room)
    {
        if (_settings.MeetsTerrainBy == ProjectileTerrainBy.Body)
            return room.Terrain.IsSolidIn(Area, SlopeTreatment.Wall);
        return StopsWithin(room, TerrainArea);
    }

    /// <summary>
    /// Whether the terrain stops within <paramref name="area"/> a projectile that does not meet it by its body: by
    /// what is solid there or a way out of the room there, and by nothing outside the room.
    /// </summary>
    /// <param name="room">The room whose terrain and ways out may stop it.</param>
    /// <param name="area">What of it is tried, in room pixels; one any part of which is outside the room is not stopped.</param>
    /// <returns>True where something there stops it.</returns>
    protected virtual bool StopsWithin(Room room, PixelRect area)
    {
        if (area.Left < 0 || area.Top < 0 || area.Right > room.Terrain.WidthInPixels || area.Bottom > room.Terrain.HeightInPixels)
            return false;
        return room.Terrain.IsSolidIn(area, SlopeTreatment.Wall) || room.HasExitOver(area);
    }

    /// <summary>
    /// Whether it meets the things that stand as part of the room, a door's cap or a gate, as it meets terrain: where
    /// each move ends, by the squares its edge reached or the square its middle lies in, and not at the first pixel
    /// its body touches them. One that leads with its edge does, and one tried by its middle: launched from within
    /// such a thing it flies on if its first move ends clear of it, as from within a block. One that leads with its
    /// side meets them as it moves.
    /// </summary>
    protected virtual bool MeetsStandingThingsAtEnd =>
        _settings.MeetsTerrainBy is ProjectileTerrainBy.FrontEdge or ProjectileTerrainBy.Middle;

    /// <summary>Whether <paramref name="target"/> is a thing that stands as part of the room: one with a solid that stands as terrain.</summary>
    /// <param name="target">Anything its hit may land on.</param>
    /// <returns>True for one that stands so.</returns>
    protected virtual bool StandsAsPartOfRoom(IHittable target) => World.Room.IsStandingThing(target);

    /// <summary>The whole squares of the room's tiles that <paramref name="area"/> lies in.</summary>
    /// <param name="room">The room, whose terrain gives the size of a tile.</param>
    /// <param name="area">What is widened to whole tiles, in room pixels.</param>
    /// <returns>The squares, as one rectangle of the room's pixels.</returns>
    protected virtual PixelRect SquaresOf(Room room, PixelRect area)
    {
        int size = room.Terrain.TileSize;
        int left = (int)Math.Floor(area.Left / (double)size) * size, top = (int)Math.Floor(area.Top / (double)size) * size;
        int right = (int)Math.Ceiling(area.Right / (double)size) * size, bottom = (int)Math.Ceiling(area.Bottom / (double)size) * size;
        return new PixelRect(left, top, right - left, bottom - top);
    }

    /// <summary>
    /// Lands the hit of a shot of the player's on the things standing as part of the room that lie in
    /// <paramref name="squares"/>, each once, but for one that only refused it: a door's cap or a gate's switch is shot
    /// so. What such a thing answers does not end the shot; the squares it lies in do, as blocks do. A projectile whose own
    /// class reads the squares its edge reaches its own way lands its hit on what stands on them so too
    /// (<see cref="StrikeWithEdge"/>).
    /// </summary>
    /// <param name="room">The room they stand in.</param>
    /// <param name="squares">The whole tiles the shot reached, in room pixels.</param>
    protected virtual void HitStandingThings(Room room, PixelRect squares)
    {
        if (!MeetsStandingThingsAtEnd || !_settings.MeetsRoomThings || !HarmsNow || Side == HitSide.Enemies)
            return;
        _alreadyHurt.Add(this);
        foreach ((IHittable target, Collider _, HitResult result) in room.DeliverHit(
            Hit with { At = Position }, squares, from: _launcher, skipping: _alreadyHurt, landsOn: StandsAsPartOfRoom).ToList())
        {
            OnMetTarget(room, target, result);
            if (result == HitResult.Ignored)
                continue;
            if (!_shookForTarget && _settings.TerrainShake is { } shake)
            {
                _shookForTarget = true;
                shake.Start(room);
            }

            // One that only refused the hit, as a door held shut does, is met again on a later update while the shot
            // lies in its squares, on every update it does.
            if (result != HitResult.Absorbed)
                _alreadyHurt.Add(target);
        }
    }

    /// <summary>What of the projectile meets terrain along its way: all it covers, or its middle point alone when its settings say so.</summary>
    protected virtual PixelRect TerrainArea =>
        _settings.MeetsTerrainBy == ProjectileTerrainBy.Middle ? new PixelRect(Position.X.Whole, Position.Y.Whole, 1, 1) : Area;

    /// <summary>
    /// Stops the projectile against terrain or something solid it has met in moving from <paramref name="previous"/>
    /// to <paramref name="next"/>: it bounces off, or it ends there. Always returns false: it travels no further this update.
    /// </summary>
    /// <param name="room">The room whose terrain takes the hit.</param>
    /// <param name="previous">Where it stood before the step, which it is put back to.</param>
    /// <param name="next">Where the step took it, into what stopped it.</param>
    /// <param name="hitsTerrain">Whether its hit lands on the terrain it met.</param>
    /// <returns>True while it carries on, as one that bounces does.</returns>
    protected virtual bool StopAgainst(Room room, PixelPosition previous, PixelPosition next, bool hitsTerrain)
    {
        // One that leads with its edge is stopped here only by something solid that is not terrain, which its
        // hit has already been tried against.
        if (hitsTerrain && !LeadsIntoTerrain)
            room.Terrain.TakeHit(Hit, TerrainArea);
        if (_settings.MeetingTerrain == ProjectileTerrain.Bounces)
        {
            bool acrossBlocked = room.Terrain.IsSolidIn(TerrainArea.MovedBy(0, previous.Y.Whole - next.Y.Whole), SlopeTreatment.Wall);
            Velocity = acrossBlocked ? Velocity.WithX(-Velocity.X) : Velocity.WithY(-Velocity.Y);
            Position = previous;
            return false;
        }

        Position = previous;
        FeelTerrain(room);
        OnMetTerrain(room);
        End(room);
        return false;
    }

    /// <summary>
    /// Whether a solid that stands as part of the room, as a door's cap does, lies in <paramref name="area"/>. Such a
    /// thing is a wall to a shot as the room's blocks are; the launcher's own is none to its shot.
    /// </summary>
    /// <param name="room">The room whose solids are looked through.</param>
    /// <param name="area">Where one is looked for, in room pixels.</param>
    /// <returns>True where there is one.</returns>
    protected virtual bool StandingSolidIn(Room room, PixelRect area) =>
        room.Collision.Overlapping(area, ColliderRole.Solid, except: _launcher).Any(solid => solid.StandsAsTerrain);

    /// <summary>Called as the projectile is stopped by terrain or a solid, before it ends.</summary>
    /// <param name="room">The room it is in.</param>
    protected virtual void OnMetTerrain(Room room)
    {
    }

    /// <summary>
    /// Has the projectile burst against terrain at <paramref name="at"/> while it goes on itself: the room shakes as
    /// its settings say terrain met shakes it, and what its ending leaves, its effect, its burst and its sound, is
    /// left there, counted with what it leaves as it ends (<see cref="LeftOnEnding"/>). For a projectile whose own
    /// class tries a point besides its middle (<see cref="StrikeTerrainAt"/>).
    /// </summary>
    /// <param name="room">The room it bursts in.</param>
    /// <param name="at">The point that met the terrain.</param>
    protected virtual void BurstAgainstTerrainAt(Room room, PixelPosition at)
    {
        ArgumentNullException.ThrowIfNull(room);
        FeelTerrain(room);
        LeaveEnding(room, at);
    }

    /// <summary>
    /// What meeting terrain does besides the hit, as its settings say: the room shakes as terrain shakes it, and the
    /// sound of meeting terrain is asked for. A projectile of its own class that strikes terrain at a point of its own
    /// (<see cref="StrikeTerrainAt"/>) feels it so here.
    /// </summary>
    /// <param name="room">The room that shakes, and whose session the sound is asked of.</param>
    protected virtual void FeelTerrain(Room room)
    {
        _settings.TerrainShake?.Start(room);
        if (_settings.TerrainSound.Length > 0)
            room.Sounds.Request(_settings.TerrainSound, from: this);
    }
}
