namespace Engine.Filters;

/// <summary>What kind of word of a shader's text a token is.</summary>
public enum GlslTokenKind
{
    /// <summary>A name: of a type, a variable, a function, a macro or a keyword.</summary>
    Name,

    /// <summary>A number, as written.</summary>
    Number,

    /// <summary>An operator or a mark of punctuation.</summary>
    Mark,

    /// <summary>A string in quotes, met only in the preprocessor's lines.</summary>
    Text,
}
