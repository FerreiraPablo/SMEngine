namespace Engine.Filters;

/// <summary>Variables declared together: their qualifiers, their type and each name.</summary>
public sealed class GlslDeclaration : GlslTopLevel
{
    /// <summary>The words and layout before the type, which hold for every name.</summary>
    public required GlslQualifiers Qualifiers { get; init; }

    /// <summary>The type, with any array sizes written with it, which hold for every name.</summary>
    public required GlslTypeSpec Type { get; init; }

    /// <summary>The names declared, in order; none for a type written alone.</summary>
    public required List<GlslDeclarator> Names { get; init; }
}
