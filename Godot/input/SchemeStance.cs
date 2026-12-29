using Engine.Actors;
using Engine.Shared;

namespace Engine.Input;

/// <summary>How a player stands, as the rules of a scheme go by it (<see cref="SchemeRules"/>).</summary>
public enum SchemeStance
{
    /// <summary>Doing anything else, in which the player is asked as ever.</summary>
    Other,

    /// <summary>On their feet and not going anywhere: standing, or turning about.</summary>
    Standing,

    /// <summary>Running.</summary>
    Running,

    /// <summary>Crouched.</summary>
    Crouching,

    /// <summary>In the air and upright: a jump, a fall, a turn in the air.</summary>
    Airborne,

    /// <summary>In the air and spinning, which a shot straightens out.</summary>
    Spinning,
}
