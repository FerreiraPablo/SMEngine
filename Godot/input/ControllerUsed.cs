namespace Engine.Input;

/// <summary>
/// A controller as an update's input tells of it (<see cref="DevicesUsed"/>): all that says what is printed on its face buttons,
/// with nothing of Godot's number for it, so that a recording played again shows what was shown.
/// </summary>
/// <param name="Kind">The id of its kind, which the labels the player chose for it are kept by (<see cref="ControllerInput.IdOf"/>).</param>
/// <param name="Suggested">The family its name and the platform suggest for its face buttons, where the player has chosen none (<see cref="FaceButtons.Resolve"/>); never <see cref="FaceLabels.Default"/>.</param>
public sealed record ControllerUsed(string Kind, FaceLabels Suggested);
