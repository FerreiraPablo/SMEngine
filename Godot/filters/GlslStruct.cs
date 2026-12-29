namespace Engine.Filters;

/// <summary>A structure's declaration: its name and its fields.</summary>
public sealed class GlslStruct : GlslNode
{
    /// <summary>Its name; for one written without, a name made up from where it stands.</summary>
    public required string Name { get; init; }

    /// <summary>Its fields as written, each declaration of one type and one or more names.</summary>
    public required List<GlslDeclaration> Fields { get; init; }
}
