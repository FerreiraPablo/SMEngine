namespace Engine.Scripting;

/// <summary>The number a mod's code knows one of the game's things by.</summary>
/// <param name="Number">The number Luau gave the thing as the code's side of it was made, never 0; it is of that one mod's code alone.</param>
public readonly record struct ModHandle(int Number);
