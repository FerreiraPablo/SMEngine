namespace Engine.Filters;

/// <summary>A block of uniforms: its qualifiers and layout, its name, its members, and the name it is used by if it has one.</summary>
public sealed class GlslBlock : GlslTopLevel
{
    /// <summary>The words and layout before its name; only one with the word "uniform" can be drawn.</summary>
    public required GlslQualifiers Qualifiers { get; init; }

    /// <summary>The block's own name, which the shader's code never uses.</summary>
    public required string Name { get; init; }

    /// <summary>Its members as written, each declaration of one type and one or more names.</summary>
    public required List<GlslDeclaration> Members { get; init; }

    /// <summary>The name its members are used through, as "params.x"; null for a block whose members are used by their names alone.</summary>
    public string? Instance { get; init; }
}
