namespace Engine.Values;

/// <summary>What a shop sells: each ware by a name, in the order they are offered.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class ShopData
{
    /// <summary>The wares, each by its name.</summary>
    public Dictionary<string, WareData> Wares { get; set; } = [];
}
