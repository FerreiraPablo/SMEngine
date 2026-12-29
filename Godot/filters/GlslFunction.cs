namespace Engine.Filters;

/// <summary>A function: declared only, or defined with its body.</summary>
public sealed class GlslFunction : GlslTopLevel
{
    /// <summary>The type it returns, "void" for nothing.</summary>
    public required GlslTypeSpec Returns { get; init; }

    /// <summary>Its name, which others with other parameters may have too.</summary>
    public required string Name { get; init; }

    /// <summary>Its parameters, in order.</summary>
    public required List<GlslParameter> Parameters { get; init; }

    /// <summary>What it does; null for one declared only.</summary>
    public GlslBlockStatement? Body { get; init; }

    /// <summary>What it is, once checked: the one function every declaration of the same signature stands for.</summary>
    public GlslFunctionSymbol? Symbol { get; set; }
}
