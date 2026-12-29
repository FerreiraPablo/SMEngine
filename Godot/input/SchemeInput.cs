namespace Engine.Input;

/// <summary>
/// One input of a control scheme: what the player puts buttons on, or a control on the screen gives. The scheme says which
/// it has, and is told of no others.
/// </summary>
/// <param name="Name">Its name, which the player's buttons for it are kept by, and a recording writes.</param>
/// <param name="Words">What the player knows it by: the name of some of the game's words, or the words themselves.</param>
/// <param name="Buttons">The buttons it has until the player chooses others, each as a binding writes it (<see cref="Core.Options.Bindings"/>).</param>
/// <param name="Fixed">
/// Whether it is always on <paramref name="Buttons"/>, which no player's binding changes: a button a controller has one of,
/// as the menus' L, R and SELECT are the controller's own (#5227). A controller that reports it wrongly is set right by its
/// layout (<see cref="ControllerInput"/>).
/// </param>
/// <param name="Kind">What it is put on: a button, or a whole stick, by which it is told how far it is pushed (<see cref="Sticks.Binding"/>).</param>
public sealed record SchemeInput(string Name, string Words, IReadOnlyList<string> Buttons, bool Fixed = false, Engine.Shared.SchemeInputKind Kind = Engine.Shared.SchemeInputKind.Button);
