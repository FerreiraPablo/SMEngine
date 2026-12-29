using Engine.Core;
using Godot;
using Engine.Shared;

namespace Engine.Input;

/// <summary>The eight ways a finger can push from a middle, each 45 degrees about its own (#4814).</summary>
public static class TouchWays
{
    /// <summary>The way <paramref name="push"/> points, counted round from right: 0 right, 1 up and right, 2 up, on to 7 down and right.</summary>
    /// <param name="push">How far it is pushed each way, right and down being more; only its direction counts.</param>
    public static int Of(Vector2 push) => ((int)Mathf.Round(Mathf.Atan2(-push.Y, push.X) / (Mathf.Pi / 4)) + 8) % 8;

    /// <summary>The player's directions a way holds, as a d-pad held that way does.</summary>
    /// <param name="way">The way, from 0 to 7, as <see cref="Of"/> counts them.</param>
    public static IEnumerable<GameAction> Directions(int way) => way switch
    {
        0 => [GameAction.Right],
        1 => [GameAction.Right, GameAction.Up],
        2 => [GameAction.Up],
        3 => [GameAction.Left, GameAction.Up],
        4 => [GameAction.Left],
        5 => [GameAction.Left, GameAction.Down],
        6 => [GameAction.Down],
        _ => [GameAction.Right, GameAction.Down],
    };
}
