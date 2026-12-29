namespace Engine.Filters;

/// <summary>Statements in braces, with a scope of their own.</summary>
public sealed class GlslBlockStatement : GlslStatement
{
    /// <summary>The statements, in order.</summary>
    public required List<GlslStatement> Statements { get; init; }
}
