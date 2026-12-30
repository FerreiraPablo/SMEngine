namespace Engine.Input;

/// <summary>
/// Makes each update's <see cref="InputSample"/>. It asks its source once per update, and from what was down in the
/// update before, and what was let go and pressed again since, works out what is newly pressed. Nothing else reads the player's devices.
/// In co-operative play it asks once per device instead (<see cref="SampleByDevice"/>), and keeps what was down on
/// each apart, so every player's presses are their own device's alone.
/// </summary>
public sealed class InputSampler
{
    /// <summary>Where the inputs come from.</summary>
    private readonly IInputSource _source;

    /// <summary>The inputs that were down in the update before.</summary>
    private IReadOnlySet<string> _downLastUpdate = new HashSet<string>();

    /// <summary>The inputs that were down on each device in the update before, by the device.</summary>
    private readonly Dictionary<int, IReadOnlySet<string>> _downByDevice = [];

    /// <summary>Whether the update before was sampled device by device: where the way of sampling changes, what was
    /// down is carried over as it was down, so nothing held is pressed afresh and nothing pressed between is lost
    /// or played twice.</summary>
    private bool _wasCoop;

    /// <summary>A sampler reading <paramref name="source"/>.</summary>
    /// <param name="source">Where the inputs come from: the player's devices or a recording.</param>
    public InputSampler(IInputSource source)
    {
        ArgumentNullException.ThrowIfNull(source);
        _source = source;
    }

    /// <summary>What the player does in this update with the inputs of <paramref name="schemes"/>. Called once per update, by the game loop.</summary>
    /// <param name="schemes">The schemes the session is played with, which say what the inputs are.</param>
    public InputSample Sample(ControlSchemes schemes)
    {
        if (_wasCoop)
        {
            _downLastUpdate = new HashSet<string>(_downByDevice.Values.SelectMany(down => down));
            _wasCoop = false;
        }

        IReadOnlySet<string> down = _source.TakeInputsDown(schemes);
        IReadOnlySet<string> again = _source.TakeInputsPressedAgain(schemes);
        var pressed = down.Where(input => !_downLastUpdate.Contains(input) || again.Contains(input)).ToHashSet();
        _downLastUpdate = new HashSet<string>(down);
        return new InputSample(down, pressed, _source.TakeButtonsPressed(), _source.TakePointer(), _source.TakeTouches(), _source.TakePushes(schemes))
        {
            PressedAgain = again,
        };
    }

    /// <summary>What each device does in this update with the inputs of <paramref name="schemes"/>, by the device:
    /// every device the source reads (<see cref="IInputSource.CoopDevices"/>), each asked once and kept apart from
    /// the others, the keys' carrying the pointer and fingers as they always do. Called once per update in
    /// co-operative play, in place of <see cref="Sample"/>, by the game loop.</summary>
    /// <param name="schemes">The schemes the session is played with, which say what the inputs are.</param>
    public IReadOnlyDictionary<int, InputSample> SampleByDevice(ControlSchemes schemes)
    {
        ArgumentNullException.ThrowIfNull(schemes);
        if (!_wasCoop)
        {
            _source.DrainUnionPressed();
            if (!_downByDevice.ContainsKey(-1))
                _downByDevice[-1] = _downLastUpdate;
            _wasCoop = true;
        }

        var samples = new Dictionary<int, InputSample>();
        foreach (int device in _source.CoopDevices)
        {
            IReadOnlySet<string> down = _source.TakeInputsDownOf(device, schemes);
            IReadOnlySet<string> again = _source.TakeInputsPressedAgainOf(device, schemes);
            var last = _downByDevice.GetValueOrDefault(device) ?? new HashSet<string>();
            var pressed = down.Where(input => !last.Contains(input) || again.Contains(input)).ToHashSet();
            _downByDevice[device] = new HashSet<string>(down);
            bool keys = device < 0;
            samples[device] = new InputSample(down, pressed, _source.TakeButtonsPressedOf(device),
                keys ? _source.TakePointer() : Pointer.None, keys ? _source.TakeTouches() : [],
                _source.TakePushesOf(device, schemes))
            {
                PressedAgain = again,
            };
        }

        return samples;
    }

    /// <summary>The source this sampler reads, for feeling rumble on one of its devices.</summary>
    public IInputSource Source => _source;
}
