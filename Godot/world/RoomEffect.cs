using Godot;

namespace Engine.World;

/// <summary>
/// A room-wide condition: something true of the whole room, such as heat. It owns its look, and reports that it is
/// active and any ongoing damage it does. It never reaches into the player or enemies; they ask the room and apply
/// what it reports to themselves. It can be told to "start" and "stop". A kind with a step to take says in which
/// part of the room's update it takes it: as the update opens, before anyone acts (<see cref="IStepsAsUpdateOpens"/>), or as it
/// ends (<see cref="IStepsAsUpdateEnds"/>).
/// </summary>
public abstract partial class RoomEffect : Node2D, IPlaced, ITriggerTarget
{
    /// <summary>The effect's name, which is also the name of its ongoing damage.</summary>
    [Export]
    public string EffectName { get; set; } = "";

    /// <summary>The ongoing damage it does each update while active, in hundredths of a point.</summary>
    [Export]
    public int DamageHundredths { get; set; }

    /// <summary>Whether the effect is active when the room is set up.</summary>
    [Export]
    public bool StartsActive { get; set; } = true;

    /// <summary>
    /// Whether it runs among the room's colour effects though it is not one: held still with their colours, as a heat
    /// whose burn is one of its colour effects is.
    /// </summary>
    [Export]
    public bool AmongColours { get; set; }

    /// <summary>
    /// The group of the room that holds it still (<see cref="Stopped"/>): its colours for a colour effect and one
    /// among them, the rest of the room otherwise. Held still, it neither steps nor does its ongoing damage.
    /// </summary>
    public virtual Stopped HeldBy => AmongColours ? Stopped.Colours : Stopped.Surroundings;

    /// <inheritdoc/>
    [Export]
    public Condition? PresentWhen { get; set; }

    /// <summary>Whether the effect is active right now.</summary>
    public bool IsActive { get; private set; }

    /// <summary>Puts the effect in its starting state.</summary>
    /// <param name="room">The room it is a condition of, which is being set up or has just been given it in play.</param>
    internal void Setup(Room room)
    {
        IsActive = StartsActive;
        OnSetup(room);
    }

    /// <summary>Called once as the room is set up.</summary>
    /// <param name="room">The room it is a condition of, whose terrain and player are there already.</param>
    protected virtual void OnSetup(Room room)
    {
    }

    /// <summary>Starts or stops the effect.</summary>
    /// <param name="active">Whether it is active from now on; an inactive one neither steps nor hurts.</param>
    protected void SetActive(bool active) => IsActive = active;

    /// <inheritdoc/>
    public virtual void Triggered(string what)
    {
        IsActive = what switch
        {
            "start" => true,
            "stop" => false,
            _ => throw new ArgumentException($"A room effect can be told to \"start\" or \"stop\", not \"{what}\".", nameof(what)),
        };
    }
}
