namespace Engine.Content;

/// <summary>What a mod's list gives of a name (<see cref="PictureNameData"/>): any of it, the rest the lists' beneath.</summary>
[Engine.Json.JsonSerializable]
[Engine.Shared.NotForMods("A name in a mod's list is the list's own form (PictureNameData), every part of it given or not; this is how a part of one is read, to lay it over the lists beneath.")]
internal sealed partial class PictureNameLayer
{
    /// <summary>The id of its file, where it is stored in one.</summary>
    public string? Id { get; set; }

    /// <summary>The turns of its file it is shown by.</summary>
    public int? Turn { get; set; }

    /// <summary>Its width and height.</summary>
    public List<int>? Size { get; set; }

    /// <summary>The parts it is drawn from, where it is drawn from parts.</summary>
    public List<PicturePartData>? Parts { get; set; }
}
