namespace Engine.Actors;

/// <summary>
/// How the player's own speed across is driven. The speed is signed, as every speed is; this says whether what the
/// player is doing drives it the way they face, leaves it to run, or is slowing it against a turn they have made.
/// </summary>
public enum Steering
{
    /// <summary>Steered: the speed carries the player the way they face and gains up to the top speed of what they are doing.</summary>
    Steered,

    /// <summary>
    /// Unsteered: the speed carries the player the way they face with nothing driving it. On the ground it slows to
    /// rest and is then steered again; in the air it carries on as if steered.
    /// </summary>
    Unsteered,

    /// <summary>
    /// Reversing: the player has turned and still moves the old way, against the way they now face, slowing to rest;
    /// they are then steered again.
    /// </summary>
    Reversing,
}
