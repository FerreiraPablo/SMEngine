using Engine.Actors;
using Engine.Collision;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Mods;
using Engine.Shared;
using Engine.Ui;
using Godot;

namespace Engine.World;

public partial class Room
{
    /// <summary>How hard the room is shaking right now; zero when it is still.</summary>
    public int ShakeStrength => _quakes.FirstOrDefault(quake => quake.IsShaking)?.Strength ?? 0;

    /// <summary>
    /// Whether the room has just begun to shake as <paramref name="shake"/> says: a shake of that strength, length,
    /// way and reach was started on this update and has not yet taken an update of its own. For what answers one kind of
    /// shake, as it starts, and no other.
    /// </summary>
    /// <param name="shake">The one kind of shake asked about, which must agree in all four.</param>
    public bool HasJustBegunShaking(RoomShake shake)
    {
        ArgumentNullException.ThrowIfNull(shake);
        return _quakes.Any(quake =>
            quake.HasJustBegun && quake.Strength == shake.Strength && quake.Updates == shake.Updates && quake.Way == shake.Way
            && quake.Reach == shake.Reach);
    }

    /// <summary>
    /// Starts the room shaking: so hard, for so long, thrown which way, and what of it is thrown (its tiles, its
    /// backdrops, what its enemies have launched and left). A room with no earthquake of its own is given one.
    /// </summary>
    /// <param name="strength">How hard, in pixels it is thrown.</param>
    /// <param name="updates">For how many updates, sixty to a second.</param>
    /// <param name="way">Which way it is thrown.</param>
    /// <param name="reach">What of the room is thrown.</param>
    [ForMods]
    public void Shake(int strength, int updates, ShakeWay way, ShakeReach reach) => OwnEarthquake().Shake(strength, updates, way, reach);

    /// <summary>
    /// Keeps the room shaking for at least so many updates more without starting its shake over
    /// (<see cref="Earthquake.Sustain"/>). A room with no earthquake of its own is given one.
    /// </summary>
    /// <param name="strength">How many pixels to either side what it reaches is thrown.</param>
    /// <param name="atLeast">The least updates it goes on after this one is asked, a power of two.</param>
    /// <param name="way">Whether things are thrown across, down or both.</param>
    /// <param name="reach">What of the room is thrown.</param>
    public void SustainShake(int strength, int atLeast, ShakeWay way, ShakeReach reach) =>
        OwnEarthquake().Sustain(strength, atLeast, way, reach, Session.Definition.PlayRules.ShakeSustainedInRounds);

    /// <summary>
    /// Changes the look of the room's shake, leaving its run (<see cref="Earthquake.Change"/>): what is running goes
    /// on with it, and a still room keeps it for whatever next runs its shake. A room with no earthquake of its own
    /// is given one.
    /// </summary>
    /// <param name="strength">How many pixels to either side what it reaches is thrown.</param>
    /// <param name="way">Whether things are thrown across, down or both.</param>
    /// <param name="reach">What of the room is thrown.</param>
    public void ChangeShake(int strength, ShakeWay way, ShakeReach reach) => OwnEarthquake().Change(strength, way, reach);

    /// <summary>
    /// Runs the room's shake for so many updates with the look it has (<see cref="Earthquake.RunFor"/>); none stills
    /// the room, its look kept. A room with no earthquake of its own is given one.
    /// </summary>
    /// <param name="updates">How long it goes on from now, in place of whatever was left of it; zero stills the room.</param>
    public void RunShake(int updates) => OwnEarthquake().RunFor(updates);

    /// <summary>
    /// Runs the room's shake with the look it has and no length, until something gives it one
    /// (<see cref="Earthquake.RunOn"/>). A room with no earthquake of its own is given one.
    /// </summary>
    public void RunShakeOn() => OwnEarthquake().RunOn();

    /// <summary>
    /// Takes its length from the room's shake, which goes on from where it is until something gives it one
    /// (<see cref="Earthquake.KeepOn"/>). A room with no earthquake of its own is given one.
    /// </summary>
    public void KeepShakeOn() => OwnEarthquake().KeepOn();

    /// <summary>The room's earthquake, made where it has none.</summary>
    private Earthquake OwnEarthquake()
    {
        Earthquake? quake = _quakes.FirstOrDefault();
        if (quake is null)
        {
            quake = new Earthquake { Name = "Earthquake", EffectName = "earthquake", StartsActive = false };
            AddChild(quake);
            quake.Setup(this);
            Keep(quake);
        }

        return quake;
    }
}
