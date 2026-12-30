namespace Engine.Input;

/// <summary>
/// The controllers the player has in one update, as its input tells of them (<see cref="GameInput.Devices"/>): what a menu or a
/// message marks its buttons by. The device source says it (<see cref="DeviceInputSource.TakeDevices"/>), a recording holds it,
/// and nothing past them asks which controllers there are.
/// </summary>
/// <param name="Held">The controller the player holds: the one a button was last pressed on, or else the first read; none with none read.</param>
/// <param name="Played">The controller the player plays on: the one a button was last pressed on; none before one is, and once a key, the mouse or a finger is used after it.</param>
public readonly record struct DevicesUsed(ControllerUsed? Held, ControllerUsed? Played)
{
    /// <summary>No controller held, and none played on.</summary>
    public static DevicesUsed None => default;
}
