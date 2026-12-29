namespace Engine.Content;

/// <summary>An asset or a value in it is missing, misspelt or of the wrong kind. The message names the file and what is wrong.</summary>
/// <param name="file">The file, by its path in the assets.</param>
/// <param name="problem">What is wrong, as the rest of a sentence the file's name begins.</param>
/// <param name="cause">What was thrown as it was found; null for nothing.</param>
public sealed class ContentException(string file, string problem, Exception? cause = null) : Exception($"{file}: {problem}", cause)
{
    /// <summary>The file, by its path in the assets.</summary>
    public string File { get; } = file;

    /// <summary>What is wrong, without the file's name.</summary>
    public string Problem { get; } = problem;

    /// <summary>Where the mod laid over the assets gives what is wrong; null where that is not known, or the game's own files give it.</summary>
    public ModPlace? InMod { get; init; }
}
