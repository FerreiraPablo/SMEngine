namespace Engine.Filters;

/// <summary>Variables declared inside a function.</summary>
public sealed class GlslDeclarationStatement : GlslStatement
{
    /// <summary>The variables' qualifiers, type and names, each with what it starts as.</summary>
    public required GlslDeclaration Declaration { get; init; }
}
