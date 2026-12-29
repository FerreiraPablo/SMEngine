namespace Engine.Filters;

/// <summary>What a call turned out to call, once checked.</summary>
public enum GlslCallKind
{
    /// <summary>It has not been checked.</summary>
    Unresolved,

    /// <summary>One of the shader's own functions.</summary>
    Function,

    /// <summary>One of GLSL's built-in functions.</summary>
    Builtin,

    /// <summary>A type, constructed from the arguments.</summary>
    Constructor,
}
