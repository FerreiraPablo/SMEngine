using Engine.Shared;

namespace Engine.World;

/// <summary>
/// A thing whose solid body is the room's own terrain, laid once where the thing rests, though the thing itself comes and goes:
/// a ship that lands. Play meets the terrain where it is laid; what is only seen (the rain, <see cref="Effects.ParticleRain"/>) meets
/// it where the thing is shown.
/// </summary>
public interface ICarriesGround
{
    /// <summary>The part of the room, in its pixels, whose terrain is the thing's body and nothing else's, where the thing rests.</summary>
    PixelRect GroundAtRest { get; }

    /// <summary>How far the thing is now from where it rests, in whole pixels right and down.</summary>
    (int Right, int Down) FromRest { get; }
}
