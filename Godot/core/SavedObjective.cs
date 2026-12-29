using Engine.World;
using Engine.Json;

namespace Engine.Core;

/// <summary>An objective as a save keeps it with its layout (<see cref="LayoutObjective"/>).</summary>
[JsonSerializable]
[JsonNaming(JsonCase.Pascal)]
[Engine.Shared.NotForMods("A saved game holds it.")]
public sealed partial class SavedObjective
{
    /// <summary>The fact play records as it is done.</summary>
    public string Done { get; set; } = "";

    /// <summary>The words that name it.</summary>
    public string Words { get; set; } = "";

    /// <summary>The words that name its kind.</summary>
    public string Kind { get; set; } = "";

    /// <summary>The scene of the room the map marks for it.</summary>
    public string Room { get; set; } = "";

    /// <summary>The cells of that room the map marks, as <see cref="RoomCells"/> writes them.</summary>
    public string Cells { get; set; } = "";
}
