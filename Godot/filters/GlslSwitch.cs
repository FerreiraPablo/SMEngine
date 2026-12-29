namespace Engine.Filters;

/// <summary>A switch, which goes on from the case of its value, or from its default.</summary>
public sealed class GlslSwitch : GlslStatement
{
    /// <summary>The whole number it chooses by.</summary>
    public required GlslExpr Value { get; set; }

    /// <summary>All between its braces, in order: its cases, each a statement of its own (<see cref="GlslCase"/>), and what stands after each.</summary>
    public required List<GlslStatement> Body { get; init; }
}
