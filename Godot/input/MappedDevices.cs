namespace Engine.Input;

/// <summary>The player's devices as a source of the control schemes' inputs: the buttons they hold (<see cref="DeviceInputSource"/>), by the player's buttons for each input (<see cref="InputMapping"/>).</summary>
/// <param name="devices">The devices, already told what to watch (<see cref="DeviceInputSource.Watch"/>) before they are first asked.</param>
public sealed class MappedDevices(DeviceInputSource devices) : IInputSource
{
    /// <inheritdoc/>
    public IReadOnlySet<string> TakeInputsDown(ControlSchemes schemes)
    {
        ArgumentNullException.ThrowIfNull(schemes);
        return schemes.InputsGivenBy(devices.TakeButtonsDown());
    }

    /// <inheritdoc/>
    /// <remarks>An input that another of its buttons held down all the while was never let go.</remarks>
    public IReadOnlySet<string> TakeInputsPressedAgain(ControlSchemes schemes)
    {
        ArgumentNullException.ThrowIfNull(schemes);
        return schemes.InputsGivenBy(devices.PressedAgain).Except(schemes.InputsGivenBy(devices.HeldOn)).ToHashSet();
    }

    /// <inheritdoc/>
    public IReadOnlyList<string> TakeButtonsPressed() => devices.TakeButtonsPressed();

    /// <inheritdoc/>
    public Pointer TakePointer() => devices.TakePointer();

    /// <inheritdoc/>
    public IReadOnlyList<Touch> TakeTouches() => devices.TakeTouches();

    /// <inheritdoc/>
    public IReadOnlyDictionary<string, Push> TakePushes(ControlSchemes schemes)
    {
        ArgumentNullException.ThrowIfNull(schemes);
        return schemes.PushesGivenBy(devices.TakeSticks());
    }

    /// <inheritdoc/>
    public void Feel(Rumble rumble) => devices.Feel(rumble);

    /// <inheritdoc/>
    public IReadOnlyList<int> CoopDevices => [-1, .. devices.ControllersRead];

    /// <inheritdoc/>
    public IReadOnlySet<string> TakeInputsDownOf(int device, ControlSchemes schemes)
    {
        ArgumentNullException.ThrowIfNull(schemes);
        return schemes.InputsGivenBy(devices.TakeButtonsDownOf(device));
    }

    /// <inheritdoc/>
    public IReadOnlySet<string> TakeInputsPressedAgainOf(int device, ControlSchemes schemes)
    {
        ArgumentNullException.ThrowIfNull(schemes);
        return schemes.InputsGivenBy(devices.PressedAgainFor(device)).Except(schemes.InputsGivenBy(devices.HeldOnFor(device))).ToHashSet();
    }

    /// <inheritdoc/>
    public IReadOnlyList<string> TakeButtonsPressedOf(int device) => device < 0 ? devices.TakeButtonsPressed() : [];

    /// <inheritdoc/>
    public IReadOnlyDictionary<string, Push> TakePushesOf(int device, ControlSchemes schemes)
    {
        ArgumentNullException.ThrowIfNull(schemes);
        return schemes.PushesGivenBy(devices.TakeSticksOf(device));
    }

    /// <inheritdoc/>
    public void FeelOn(int device, Rumble rumble) => devices.FeelOn(device, rumble);

    /// <inheritdoc/>
    public void DrainUnionPressed()
    {
        devices.TakeButtonsDown();
        devices.TakeButtonsPressed();
    }
}
