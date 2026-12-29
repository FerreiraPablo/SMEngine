namespace Engine.Filters;

/// <summary>A call: of a function by name, or of a type, to construct it.</summary>
public sealed class GlslCall : GlslExpr
{
    /// <summary>The function's name, or the type's.</summary>
    public required string Callee { get; init; }

    /// <summary>The type constructed, when the callee is a type: with array sizes, for an array's constructor.</summary>
    public GlslTypeSpec? Constructs { get; init; }

    /// <summary>What it is given, in order, once checked converted to what the callee takes.</summary>
    public required List<GlslExpr> Arguments { get; init; }

    /// <summary>What it calls: a constructor, or a function of one sort or the other.</summary>
    public GlslCallKind Kind { get; set; }

    /// <summary>The function called, for a call of one of the shader's own.</summary>
    public GlslFunctionSymbol? Function { get; set; }

    /// <summary>The built-in signature called, for a call of a built-in.</summary>
    public GlslBuiltin? Builtin { get; set; }
}
