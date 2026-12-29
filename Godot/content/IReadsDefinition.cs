namespace Engine.Content;

/// <summary>A thing made from a definition, whose values it reads as it enters its room.</summary>
internal interface IReadsDefinition
{
    /// <summary>The definition, by its path in the assets tree; empty for a thing with none.</summary>
    string DataFile { get; }
}
