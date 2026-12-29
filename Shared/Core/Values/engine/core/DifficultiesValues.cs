namespace Engine.Values;

/// <summary>What a game's data file of its difficulties gives: each difficulty a file may be played on, by its name.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class DifficultiesValues
{
    /// <summary>Each difficulty, by its name. A game on none of them is played as the game is.</summary>
    public Dictionary<string, DifficultyData> Difficulties { get; set; } = [];
}
