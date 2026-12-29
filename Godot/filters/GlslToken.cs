namespace Engine.Filters;

/// <summary>One word of a shader's text: what kind it is, as written, and the file and line it was written on.</summary>
/// <param name="Kind">Whether it is a name, a number, a mark or a string, by which it is told how its text is read.</param>
/// <param name="Text">The word as written; for a string, what is between its quotes.</param>
/// <param name="File">The path of the file it was written in; for a word a macro gave, the file the macro was used in.</param>
/// <param name="Line">The line of that file, counted from one; 0 for a word written in no file.</param>
public sealed record GlslToken(GlslTokenKind Kind, string Text, string File, int Line)
{
    /// <summary>Whether it is the mark <paramref name="mark"/>.</summary>
    /// <param name="mark">The operator or punctuation asked about, whole, as "(" or "&lt;&lt;=".</param>
    public bool Is(string mark) => Kind == GlslTokenKind.Mark && Text == mark;

    /// <summary>Whether it is the name <paramref name="name"/>.</summary>
    /// <param name="name">The name, a keyword's too, in the letters it is written in.</param>
    public bool IsName(string name) => Kind == GlslTokenKind.Name && Text == name;

    /// <summary>Where it was written, for an error.</summary>
    public string Where => $"{File}:{Line}";
}
