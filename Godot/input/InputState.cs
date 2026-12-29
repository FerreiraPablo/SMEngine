namespace Engine.Input;

/// <summary>What one input of a control scheme is doing in an update: whether it is held, whether it was newly pressed, and, for a stick, how far it is pulled each way as a share of its reach, from -1 to 1, right and down being more.</summary>
/// <param name="Held">Whether it is held.</param>
/// <param name="Pressed">Whether it went down since the update before, even if it has been let go again.</param>
/// <param name="X">How far a stick is pulled across, from -1, all the way left, to 1; 0 for what is no stick.</param>
/// <param name="Y">How far a stick is pulled down, from -1, all the way up, to 1; 0 for what is no stick.</param>
public readonly record struct InputState(bool Held, bool Pressed, float X = 0, float Y = 0);
