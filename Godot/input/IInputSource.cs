namespace Engine.Input;

/// <summary>
/// Where the inputs of the control schemes come from (<see cref="ControlSchemes"/>): the player's devices, or a recording.
/// The <see cref="InputSampler"/> asks it once per update.
/// </summary>
public interface IInputSource
{
    /// <summary>
    /// The inputs of <paramref name="schemes"/> down right now, by name, together with every one that went down since the last
    /// call even if it has come up again, so a tap that begins and ends between two updates is still seen once.
    /// </summary>
    /// <param name="schemes">The schemes the session is played with; a source that holds the inputs by name already does not read them.</param>
    IReadOnlySet<string> TakeInputsDown(ControlSchemes schemes);

    /// <summary>
    /// The inputs of <paramref name="schemes"/>, by name, of those last given as down (<see cref="TakeInputsDown"/>), that were down
    /// the time before too but were let go and went down again between, so that the second press is not lost (#5740); none for
    /// a source that has no more to say than what is down.
    /// </summary>
    /// <param name="schemes">The schemes the session is played with; a source that holds the inputs by name already does not read them.</param>
    IReadOnlySet<string> TakeInputsPressedAgain(ControlSchemes schemes) => new HashSet<string>();

    /// <summary>
    /// The devices' buttons that went down since the last call, in the order they went down, each as a binding writes
    /// it (<see cref="Core.Options.Bindings"/>); none for a source that gives inputs alone.
    /// </summary>
    IReadOnlyList<string> TakeButtonsPressed();

    /// <summary>
    /// The pointer as it stands now, with what was asked of it since the last call (<see cref="Pointer"/>); a pointer
    /// never seen for a source that gives no pointer, as a demo or a scripted run gives none.
    /// </summary>
    Pointer TakePointer() => Pointer.None;

    /// <summary>
    /// Each finger on a touch screen now, by its number, where it stands in the game's pixels across the whole display,
    /// together with each that went down since the last call and has come up again, where it came up, so that a tap between
    /// two updates is still seen once (#4814, #4846); none for a source that gives no fingers.
    /// </summary>
    IReadOnlyList<Touch> TakeTouches() => [];

    /// <summary>
    /// How far each input of <paramref name="schemes"/> that a whole stick is on is pushed now, by its name, one let go left out;
    /// none for a source that gives no sticks.
    /// </summary>
    /// <param name="schemes">The schemes the session is played with; a source that holds the inputs by name already does not read them.</param>
    IReadOnlyDictionary<string, Push> TakePushes(ControlSchemes schemes) => InputSample.NoPushes;

    /// <summary>
    /// Has the player feel <paramref name="rumble"/> on the device their inputs come from, in place of whatever rumble
    /// is felt there; nothing for a source with no device in the player's hands, as a recording played has none.
    /// </summary>
    /// <param name="rumble">How hard it is and how many updates it lasts.</param>
    void Feel(Rumble rumble)
    {
    }

    /// <summary>The devices this source may give inputs from, one player to each in co-operative play: -1 for the keys,
    /// mouse and touch, which every source has, and a controller's number for each controller read, where the source
    /// reads devices at all. A recording and a check read none beyond the keys, and are one player's.</summary>
    IReadOnlyList<int> CoopDevices => [-1];

    /// <summary>The inputs of <paramref name="schemes"/> down on <paramref name="device"/> alone right now, as
    /// <see cref="TakeInputsDown"/> is for every device together: asked once per device per update in co-operative
    /// play, and plainly what <see cref="TakeInputsDown"/> gives for the keys, and nothing for another device, where
    /// the source does not read devices apart.</summary>
    /// <param name="device">Godot's number for the controller, or -1 for the keys.</param>
    /// <param name="schemes">The schemes the session is played with.</param>
    IReadOnlySet<string> TakeInputsDownOf(int device, ControlSchemes schemes) =>
        device < 0 ? TakeInputsDown(schemes) : new HashSet<string>();

    /// <summary>The inputs of <paramref name="schemes"/> on <paramref name="device"/> alone, of those last given as down
    /// there, that were down the time before too but were let go and went down again between, as
    /// <see cref="TakeInputsPressedAgain"/> is for every device together.</summary>
    /// <param name="device">Godot's number for the controller, or -1 for the keys.</param>
    /// <param name="schemes">The schemes the session is played with.</param>
    IReadOnlySet<string> TakeInputsPressedAgainOf(int device, ControlSchemes schemes) =>
        device < 0 ? TakeInputsPressedAgain(schemes) : new HashSet<string>();

    /// <summary>How far each input of <paramref name="schemes"/> on <paramref name="device"/> alone is pushed by its sticks.</summary>
    /// <param name="device">Godot's number for the controller, or -1 for the keys.</param>
    /// <param name="schemes">The schemes the session is played with.</param>
    IReadOnlyDictionary<string, Push> TakePushesOf(int device, ControlSchemes schemes) =>
        device < 0 ? TakePushes(schemes) : InputSample.NoPushes;

    /// <summary>The devices' buttons that went down on <paramref name="device"/> since the last call for it, in the order
    /// they went down; plainly <see cref="TakeButtonsPressed"/> for the keys, and none where the source does not read
    /// devices apart.</summary>
    /// <param name="device">Godot's number for the controller, or -1 for the keys.</param>
    IReadOnlyList<string> TakeButtonsPressedOf(int device) => device < 0 ? TakeButtonsPressed() : [];

    /// <summary>Has <paramref name="device"/> feel <paramref name="rumble"/> in co-operative play, as <see cref="Feel"/>
    /// does for the one device.</summary>
    /// <param name="device">Godot's number for the controller, or -1 for the keys.</param>
    /// <param name="rumble">How hard it is and how many updates it lasts.</param>
    void FeelOn(int device, Rumble rumble) => Feel(rumble);

    /// <summary>Lets go of every press taken for no device in particular since the last call, where a source keeps
    /// devices' presses together as well as apart: asked as co-operative sampling begins, so no press from before
    /// it is played twice, once together and once by its device.</summary>
    void DrainUnionPressed()
    {
    }
}
