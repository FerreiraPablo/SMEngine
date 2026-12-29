namespace Engine.Filters;

/// <summary>What kind of value one written out is.</summary>
public enum GlslLiteralKind
{
    /// <summary>A whole number with no suffix.</summary>
    Int,

    /// <summary>A whole number with the suffix u.</summary>
    Uint,

    /// <summary>A fraction: a number with a point, an exponent or the suffix f.</summary>
    Float,

    /// <summary>True or false.</summary>
    Bool,
}
