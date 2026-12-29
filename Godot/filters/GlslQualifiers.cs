namespace Engine.Filters;

/// <summary>The words that qualify a declaration, and its layout's settings by name, each with its value if it has one.</summary>
public sealed class GlslQualifiers
{
    /// <summary>The qualifying words: storage, interpolation, precision and the like.</summary>
    public HashSet<string> Words { get; } = [];

    /// <summary>Its layout's settings, such as a location or a binding.</summary>
    public Dictionary<string, string?> Layout { get; } = [];

    /// <summary>Whether it has the word <paramref name="word"/>.</summary>
    /// <param name="word">A qualifying word, as "uniform"; a layout's setting is none.</param>
    public bool Has(string word) => Words.Contains(word);
}
