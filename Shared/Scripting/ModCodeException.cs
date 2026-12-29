namespace Engine.Scripting;

/// <summary>An error in a mod's code, or one of the game's that the code brought about: its message names the file and line.</summary>
/// <param name="mod">What the mod is called, as its code was opened.</param>
/// <param name="message">What went wrong, the file and line first where the code has one.</param>
/// <param name="inner">What one of the game's functions threw as the code called it; null where the fault is the code's own.</param>
public sealed class ModCodeException(string mod, string message, Exception? inner = null) : Exception($"{mod}: {message}", inner)
{
    /// <summary>The mod whose code it is, as its code was opened.</summary>
    public string Mod { get; } = mod;

    /// <summary>What went wrong, without the mod's name: the file and line first, where the code has one.</summary>
    public string Problem { get; } = message;
}
