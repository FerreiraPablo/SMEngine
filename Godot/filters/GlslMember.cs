namespace Engine.Filters;

/// <summary>A field of a structure, or a swizzle of a vector or a scalar.</summary>
public sealed class GlslMember : GlslExpr
{
    /// <summary>What it is a member of; as read, a block's own name may stand here, which checking takes away.</summary>
    public required GlslExpr Base { get; set; }

    /// <summary>The field's name, or the swizzle's letters, as "xy" or "rgb".</summary>
    public required string Name { get; init; }
}
