namespace Engine.Filters;

/// <summary>A structure declared at the top level with no variable of it.</summary>
public sealed class GlslStructDeclaration : GlslTopLevel
{
    /// <summary>What is declared: its name and its fields, which all after it may use.</summary>
    public required GlslStruct Struct { get; init; }
}
