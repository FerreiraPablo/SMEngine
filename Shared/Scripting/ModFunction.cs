namespace Engine.Scripting;

/// <summary>One of the game's functions, as a mod's code calls it: the thing it is called on is the first argument. Gives how many results it wrote.</summary>
/// <param name="arguments">What the code gave, the thing first; it may give fewer or more than the function wants.</param>
/// <param name="results">Where what it gives back is written, from the first on, with room for <see cref="LuauMod.MostValues"/>.</param>
public delegate int ModFunction(ReadOnlySpan<ModValue> arguments, Span<ModValue> results);
