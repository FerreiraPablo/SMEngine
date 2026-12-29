namespace Engine.Filters;

/// <summary>A structure declared inside a function.</summary>
public sealed class GlslStructStatement : GlslStatement
{
    /// <summary>What is declared; in Godot's shader it stands at the top level with the rest.</summary>
    public required GlslStruct Struct { get; init; }
}
