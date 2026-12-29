namespace Engine.Filters;

/// <summary>The kind of value a scalar, or each component of a vector, is.</summary>
public enum GlslScalar
{
    /// <summary>True or false.</summary>
    Bool,

    /// <summary>A whole number, below nothing or not.</summary>
    Int,

    /// <summary>A whole number never below nothing.</summary>
    Uint,

    /// <summary>A number with a fraction: GLSL's float.</summary>
    Float,
}
