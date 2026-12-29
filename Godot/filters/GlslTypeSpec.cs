namespace Engine.Filters;

/// <summary>A type as written: its name, a structure declared in place, and the sizes of any arrays it is.</summary>
public sealed class GlslTypeSpec : GlslNode
{
    /// <summary>The type's name: one of GLSL's, or a structure's.</summary>
    public required string Name { get; init; }

    /// <summary>A structure declared where the type is written.</summary>
    public GlslStruct? Struct { get; init; }

    /// <summary>The sizes of the arrays the type is, written with it; null for an array whose size is not written.</summary>
    public List<GlslExpr?> Sizes { get; init; } = [];

    /// <summary>The type it stands for, once checked.</summary>
    public GlslType? Resolved { get; set; }
}
