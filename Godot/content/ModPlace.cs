namespace Engine.Content;

/// <summary>A place in a mod's files.</summary>
/// <param name="Folder">The folder laid over the assets that holds the file, as an absolute path: the mod's, or one of its options'.</param>
/// <param name="File">The file, by its path in that folder.</param>
/// <param name="Line">The line, counting from 1; 0 for the file as a whole.</param>
public sealed record ModPlace(string Folder, string File, int Line);
