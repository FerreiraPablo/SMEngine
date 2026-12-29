namespace Engine.Filters;

/// <summary>A value converted to another type, put in where GLSL converts on its own and Godot does not.</summary>
public sealed class GlslConvert : GlslExpr
{
    /// <summary>The value, of the type it had; the type it is converted to is this expression's own.</summary>
    public required GlslExpr Value { get; init; }
}
