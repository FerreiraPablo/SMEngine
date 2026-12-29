using Engine.Core;
using Engine.Json;

namespace Engine.Input;

/// <summary>
/// What gives one control of a laid-out controller (#4753): a button of the controller as Godot gives it
/// (<c>pad:10</c>), one that comes by the controller's own number alone (<c>raw:7</c>, <see cref="RawButtons"/>), or one of
/// its axes pushed one way (<c>axis:5+</c>) from where it rests.
/// </summary>
[JsonSerializable]
[JsonNaming(JsonCase.Pascal)]
[Engine.Shared.NotForMods("The player's options hold it.")]
public sealed partial record PadSource
{
    /// <summary>A source read from a file, filled by <c>Deserialize</c>.</summary>
    public PadSource()
    {
    }

    /// <summary>The source <paramref name="input"/>, at rest at <paramref name="rest"/>.</summary>
    /// <param name="input">The controller's input, as a binding writes it, such as "pad:3" or "axis:2+".</param>
    /// <param name="rest">Where an axis rests, from -1 to 1; 0 for a button.</param>
    public PadSource(string input, float rest = 0)
    {
        Input = input;
        Rest = rest;
    }

    /// <summary>The controller's input read, as a binding writes it, such as "pad:3" or "axis:2+".</summary>
    public string Input { get; set; } = "";

    /// <summary>Where the input rests, as the controller reports it untouched.</summary>
    public float Rest { get; set; }
}
