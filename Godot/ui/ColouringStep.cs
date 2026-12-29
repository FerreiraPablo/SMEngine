namespace Engine.Ui;

/// <summary>One step of colourings shown in turn: the colouring it shows, by name, and how many updates it shows for.</summary>
/// <param name="Colouring">The colouring shown.</param>
/// <param name="Updates">How many updates it shows for.</param>
public readonly record struct ColouringStep(string Colouring, int Updates);
