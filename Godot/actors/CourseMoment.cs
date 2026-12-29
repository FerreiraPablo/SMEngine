using Engine.Shared;

namespace Engine.Actors;

/// <summary>What a course is told of a projectile as it is asked for its speed.</summary>
/// <param name="Flown">How many updates it has travelled on its course before this one.</param>
/// <param name="Position">Where it is.</param>
/// <param name="Velocity">Its speed as the last update left it.</param>
/// <param name="LaunchedAt">Where it was launched from.</param>
/// <param name="LaunchedWith">The speed it was launched with.</param>
/// <param name="Launcher">Where whatever launched it stands now; null for one with no launcher.</param>
public readonly record struct CourseMoment(
    int Flown, PixelPosition Position, PixelVelocity Velocity, PixelPosition LaunchedAt, PixelVelocity LaunchedWith, PixelPosition? Launcher);
