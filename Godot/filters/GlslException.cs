namespace Engine.Filters;

/// <summary>A shader's text that cannot be read or drawn: where, and why.</summary>
/// <param name="message">The file and line, and what is wrong there.</param>
public sealed class GlslException(string message) : Exception(message)
{
    /// <summary>An error at <paramref name="token"/>.</summary>
    /// <param name="token">The word it is at, whose file, line and text the error tells.</param>
    /// <param name="message">What is wrong, with no full stop.</param>
    public static GlslException At(GlslToken token, string message) => new($"{token.Where}: {message} (at \"{token.Text}\")");
}
