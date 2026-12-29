namespace Engine.Filters;

/// <summary>An assignment, whose value is what was assigned.</summary>
public sealed class GlslAssign : GlslExpr
{
    /// <summary>"=" or a compound assignment such as "+=".</summary>
    public required string Operator { get; init; }

    /// <summary>What is assigned to: a variable, or an element, a field or a swizzle of one.</summary>
    public required GlslExpr Target { get; set; }

    /// <summary>What is assigned, or worked into what the target holds.</summary>
    public required GlslExpr Value { get; set; }
}
