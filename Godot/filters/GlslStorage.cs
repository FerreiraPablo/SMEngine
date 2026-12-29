namespace Engine.Filters;

/// <summary>Where a variable lives, which decides how the Godot shader holds it.</summary>
public enum GlslStorage
{
    /// <summary>A variable of a function, or one of its parameters.</summary>
    Local,

    /// <summary>A constant declared at the top level.</summary>
    GlobalConstant,

    /// <summary>A variable declared at the top level that is not constant: Godot has none, so it is passed to what uses it.</summary>
    Global,

    /// <summary>A uniform, plain or a member of a block.</summary>
    Uniform,

    /// <summary>A vertex stage's input: the vertex's position, its texture coordinate or another of RetroArch's attributes.</summary>
    Attribute,

    /// <summary>A value the vertex stage hands the fragment stage.</summary>
    Varying,

    /// <summary>The fragment stage's colour.</summary>
    Output,

    /// <summary>One of GLSL's own variables: the vertex's position out, or the fragment's place on the target.</summary>
    Builtin,
}
