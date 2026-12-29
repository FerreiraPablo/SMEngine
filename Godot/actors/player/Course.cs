namespace Engine.Actors;

/// <summary>
/// The player's course up or down, kept apart from their speed: gravity slowing a rise to rest, or past it, does not
/// end the rise, and one falling from rest is falling with no speed.
/// </summary>
public enum Course
{
    /// <summary>At rest up and down: standing, or carried by something that is neither a rise nor a fall.</summary>
    AtRest,

    /// <summary>On the way up, until the state the player is in turns it into a fall at the top, or something stops them.</summary>
    Rising,

    /// <summary>
    /// Adrift: left in the air neither rising nor falling. Gravity draws them down as it wears a rise away, with no
    /// fastest fall, until they land or something gives them a rise, a fall or a speed up or down of its own.
    /// </summary>
    Adrift,

    /// <summary>On the way down, at rest too: from a fall from rest until they land, drift or rise.</summary>
    Falling,

    /// <summary>
    /// Thrown upward out of a fall by a speed set outright: a rise, and a fall still to whatever asks whether they
    /// fall. A speed set downward again leaves them falling.
    /// </summary>
    RisingOutOfAFall,
}
