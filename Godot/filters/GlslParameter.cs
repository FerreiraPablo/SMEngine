namespace Engine.Filters;

/// <summary>A function's parameter: its qualifiers, type and name.</summary>
public sealed class GlslParameter : GlslNode
{
    /// <summary>The words before its type, "out" and "inout" among them, which say whether it is written.</summary>
    public required GlslQualifiers Qualifiers { get; init; }

    /// <summary>Its type, with any array sizes written with it.</summary>
    public required GlslTypeSpec Type { get; init; }

    /// <summary>Its name; null for one written with a type alone, which the body cannot use.</summary>
    public string? Name { get; init; }

    /// <summary>The sizes of the arrays it is, written after its name, outermost first; null for one whose size is not written.</summary>
    public List<GlslExpr?> Sizes { get; init; } = [];

    /// <summary>The variable it declares, once checked.</summary>
    public GlslVariable? Variable { get; set; }
}
