namespace Engine.Filters;

/// <summary>A structure's type: its name and its fields' names and types, in order.</summary>
/// <param name="name">The name it was declared with, or the one it was given for having none.</param>
/// <param name="fields">Its fields, in the order they were declared.</param>
public sealed class GlslStructType(string name, IReadOnlyList<(string Name, GlslType Type)> fields)
{
    /// <summary>Its name in the shader as it was read.</summary>
    public string Name { get; } = name;

    /// <summary>Its fields, in the order they were declared, which is the order its constructor takes them in.</summary>
    public IReadOnlyList<(string Name, GlslType Type)> Fields { get; } = fields;

    /// <summary>The name the structure is written by in Godot's shader, set as it is written.</summary>
    public string? WrittenAs { get; set; }
}
