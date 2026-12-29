using Engine.Configuration;
using Engine.Content;
using Godot;
using Engine.Shared;
using Engine.Values;

namespace Engine.Input;

/// <summary>A control scheme of a mod's for a touch screen, with controls of its own laid over play (<see cref="ScriptedScheme"/>).</summary>
public sealed class ScriptedTouchScheme : TouchScheme
{
    /// <summary>The scheme's code, which each update is answered by.</summary>
    private readonly SchemeCode _code;

    /// <summary>The player's configuration, given to the code on each update.</summary>
    private readonly IConfiguration _configuration;

    /// <summary>The scheme named <paramref name="name"/>, of <paramref name="data"/> and <paramref name="code"/>, given the player's <paramref name="configuration"/>.</summary>
    /// <param name="name">The scheme's name, which is its file's without the ending.</param>
    /// <param name="data">The scheme's data (<see cref="ScriptedScheme.Read"/>).</param>
    /// <param name="code">The scheme's code, as the game has it run.</param>
    /// <param name="configuration">The player's configuration.</param>
    public ScriptedTouchScheme(string name, ControlSchemeData data, SchemeCode code, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(data);
        _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
        Name = name;
        Inputs = ScriptedScheme.InputsOf(data);
        Screen = [.. (data.Screen ?? []).Select(placed => new TouchPlace(
            placed.Key, data.Inputs[placed.Key].Name, data.Inputs[placed.Key].Kind == SchemeInputKind.Stick ? TouchShape.Stick : TouchShape.Round,
            placed.Value.Corner, new Vector2(placed.Value.At.X, placed.Value.At.Y), placed.Value.Size))];
        _code = code ?? throw new ArgumentNullException(nameof(code));
    }

    /// <inheritdoc/>
    public override string Name { get; }

    /// <inheritdoc/>
    public override IReadOnlyList<SchemeInput> Inputs { get; }

    /// <inheritdoc/>
    public override IReadOnlyList<TouchPlace> Screen { get; }

    /// <inheritdoc/>
    public override void Step(SchemeInputs inputs, SchemeSituation situation, SchemeIntents intents)
    {
        ArgumentNullException.ThrowIfNull(inputs);
        ArgumentNullException.ThrowIfNull(intents);
        _code.Step(Inputs, inputs, situation, _configuration, intents);
    }

    /// <summary>The scheme is left, and what its code kept with it.</summary>
    public void LetGo() => _code.LetGo();
}
