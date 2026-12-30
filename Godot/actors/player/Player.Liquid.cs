using Engine.Actors.Components;
using Engine.Collision;
using Engine.Configuration;
using Engine.Content;
using Engine.Input;
using Engine.Mods;
using Engine.Shared;
using Engine.World;
using Godot;

namespace Engine.Actors;

public abstract partial class Player
{
    /// <summary>Whether the player's head is under the room's liquid, whatever their equipment makes of it.</summary>
    public virtual bool HeadIsInLiquid => Room.Liquid is { } liquid && IsIn(liquid, Head);

    /// <summary>Whether the player's feet are in the room's liquid, whatever their equipment makes of it.</summary>
    public virtual bool FeetAreInLiquid => Room.Liquid is { } liquid && IsIn(liquid, Feet);

    /// <summary>Whether a point of the player is in a liquid the player meets: one held back, as behind glass, is not met (<see cref="Liquid.IsMet"/>).</summary>
    /// <param name="liquid">The room's liquid.</param>
    /// <param name="point">The point, in the room, as the player's feet or head.</param>
    /// <returns>Whether it is.</returns>
    protected virtual bool IsIn(Liquid liquid, PixelPosition point) => liquid.IsMet && liquid.IsSubmerged(point);

    /// <summary>Whether the player's feet are in a liquid that hinders them.</summary>
    public virtual bool IsHinderedByLiquid => HinderingLiquid(Feet) is not null;

    /// <summary>Whether the top of the player's body is in a liquid that hinders them.</summary>
    public virtual bool IsWhollyInLiquid => HinderingLiquid(Head) is not null;

    /// <summary>Leaves the liquid's splash, and asks for its sound, as the player's feet cross its surface either way.</summary>
    protected virtual void Splash()
    {
        Liquid? liquid = Room.Liquid;
        bool inLiquid = liquid is not null && IsIn(liquid, Feet);
        bool crossed = _feetWereInLiquid is bool before && before != inLiquid;
        _feetWereInLiquid = inLiquid;
        if (!crossed || liquid is null)
            return;
        if (liquid.Type.SplashEffect.Length > 0)
            Room.Spawn(Effect.Of(FrameTimeline.Read(Room.Content, liquid.Type.SplashEffect), new PixelPosition(Position.X, liquid.Surface)));
        string sound = inLiquid ? liquid.Type.SplashSound : liquid.Type.SplashOutSound;
        if (sound.Length > 0)
            Room.Sounds.Request(sound, channel: "liquid");
        if (Room.TellsLooks)
            Room.Signal(inLiquid ? Engine.Looks.LookSignals.PlayerEnteredLiquid : Engine.Looks.LookSignals.PlayerLeftLiquid, new PixelPosition(Position.X, liquid.Surface), new Engine.Looks.LiquidFacts(liquid.TypeFile));
        OnSplashed(liquid, inLiquid);
    }

    /// <summary>
    /// Called as the player's feet have crossed a liquid's surface, once the splash is left and its sound asked for:
    /// what a game's player asks for here follows the splash's sound. The engine's player does nothing.
    /// </summary>
    /// <param name="liquid">The liquid whose surface was crossed.</param>
    /// <param name="entered">Whether the feet went into it; otherwise they came out.</param>
    protected virtual void OnSplashed(Liquid liquid, bool entered)
    {
    }

    /// <summary>The room's liquid, when <paramref name="point"/> is under it and the player's equipment does not let them move in it as in air.</summary>
    /// <param name="point">The point of the player asked about, in the room.</param>
    /// <returns>The liquid; null for none.</returns>
    protected virtual Liquid? HinderingLiquid(PixelPosition point)
    {
        Liquid? liquid = Room.Liquid;
        return liquid is not null && IsIn(liquid, point) && !Inventory.CanAny(liquid.Type.SlowingCancelledBy) ? liquid : null;
    }

    /// <summary>Works out the medium the player is in.</summary>
    /// <returns>The medium.</returns>
    protected virtual PlayerMedium FindMedium() => MediumAt(Feet);

    /// <summary>The medium a point of the player is in: the liquid it is under, when that hinders them and they have a medium of its name, and otherwise air.</summary>
    /// <param name="point">The point of the player asked about, in the room.</param>
    /// <returns>The medium.</returns>
    protected virtual PlayerMedium MediumAt(PixelPosition point)
    {
        Liquid? liquid = HinderingLiquid(point);
        IReadOnlyList<PlayerMedium> mediums = MediumsInForce;
        PlayerMedium? inLiquid = liquid is null ? null : mediums.FirstOrDefault(medium => medium.MediumName == liquid.Type.Name);
        return inLiquid ?? mediums.First(medium => medium.MediumName == PlayerMedium.Air);
    }

    /// <summary>
    /// The mediums the player moves in now: their own (<see cref="Mediums"/>), unless the game's rules of movement in
    /// force give them others of the same names.
    /// </summary>
    protected virtual IReadOnlyList<PlayerMedium> MediumsInForce => Mediums;

    /// <summary>
    /// How many times over the player's speed across is halved by things clinging to them. Whatever clings says how
    /// many (<see cref="BeSlowed"/>); it is never taken above <see cref="MostSpeedHalvings"/>.
    /// </summary>
    public virtual int SpeedHalvings { get; private set; }

    /// <summary>The most times the player's speed across can be halved.</summary>
    [Export]
    public virtual int MostSpeedHalvings { get; set; } = 4;

    /// <summary>
    /// A distance across moved this update, halved as many times as the player is slowed. Their own move across is
    /// (<see cref="MoveAcross"/>); a state that moves them across by a speed of its own asks it of that speed.
    /// </summary>
    /// <param name="distance">The distance, leftward when less than nothing.</param>
    /// <returns>The distance left.</returns>
    public virtual Pixels Slowed(Pixels distance)
    {
        int halvings = Math.Clamp(SpeedHalvings + Conditions.SpeedHalvings, 0, MostSpeedHalvings);
        return halvings == 0 ? distance : distance.Share(1, 1 << halvings);
    }

    /// <summary>
    /// A distance moved this update, slowed by the liquid the player is in when they have no medium of its name: such
    /// a player moves by air's values and the liquid's own share of them.
    /// </summary>
    /// <param name="distance">The distance along either axis, its sign kept.</param>
    /// <returns>The distance left.</returns>
    protected virtual Pixels InLiquid(Pixels distance)
    {
        Liquid? liquid = HinderingLiquid(Feet);
        if (liquid is null || Medium.MediumName == liquid.Type.Name)
            return distance;
        return distance.IsNegative
            ? -(-distance).Share(liquid.Type.SpeedTimes, liquid.Type.SpeedOver)
            : distance.Share(liquid.Type.SpeedTimes, liquid.Type.SpeedOver);
    }
}
