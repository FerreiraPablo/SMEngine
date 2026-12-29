namespace Engine.Content;

/// <summary>A mod's list of the pictures' names, laid over the tree's (<see cref="PictureNames.LaidOver"/>): each name with what of it the mod gives.</summary>
[Engine.Json.JsonSerializable]
[Engine.Shared.NotForMods("A mod's list of names is the list's own form (PictureNamesData), every part of it given or not; this is how a part of one is read, to lay it over the lists beneath.")]
internal sealed partial class PictureNamesLayer
{
    /// <summary>The names it gives, each with what of it it gives.</summary>
    public Dictionary<string, PictureNameLayer>? Pictures { get; set; }
}
