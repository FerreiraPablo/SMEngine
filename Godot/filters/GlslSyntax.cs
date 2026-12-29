namespace Engine.Filters;

/// <summary>
/// The parts of a GLSL shader as it is read: each part where it was written, and once checked, each expression's
/// type and each name's meaning (<see cref="GlslChecker"/>), from which its Godot shader is written
/// (<see cref="GodotShaderWriter"/>).
/// </summary>
public abstract class GlslNode
{
    /// <summary>The first word of the part, for its errors.</summary>
    public required GlslToken At { get; init; }
}
