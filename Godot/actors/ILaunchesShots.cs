namespace Engine.Actors;

/// <summary>What launches shots as an enemy does, and says how what it launches is in the room.</summary>
public interface ILaunchesShots
{
    /// <summary>
    /// Whether what it launches takes the room's places for what enemies launch and leave, and is not launched with none
    /// free.
    /// </summary>
    bool ShotsTakePlaces { get; }

    /// <summary>Whether what it launches glows, and lights the room about it, by its pictures' maps.</summary>
    bool ShotsGlow { get; }
}
