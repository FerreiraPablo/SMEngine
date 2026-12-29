using Engine.Values;

namespace Engine.Ui;

/// <summary>
/// The highlight a map's arrows go through while the map is in use: a round of looks, each lasting its own while.
/// A screen steps it once an update and shows its arrows in the look it is in.
/// </summary>
public sealed class MapHighlight
{
    /// <summary>How long each look lasts.</summary>
    private readonly MapHighlightData _data;

    /// <summary>How many more updates the look it is in lasts.</summary>
    private int _left;

    /// <summary>Begins the highlight at its first look.</summary>
    /// <param name="data">How long the first look lasts as it begins, and each look of the round after.</param>
    public MapHighlight(MapHighlightData data)
    {
        ArgumentNullException.ThrowIfNull(data);
        _data = data;
        _left = data.FirstUpdates;
    }

    /// <summary>Which of the looks it is in, counted from none.</summary>
    public int Look { get; private set; }

    /// <summary>Moves it on by an update.</summary>
    /// <param name="cameRound">Whether it came round to its first look again, which is when it sounds.</param>
    /// <returns>Whether it went on to another look.</returns>
    public bool Step(out bool cameRound)
    {
        cameRound = false;
        if (--_left > 0)
            return false;
        Look++;
        if (Look == _data.Updates.Count)
        {
            Look = 0;
            cameRound = true;
        }

        _left = _data.Updates[Look];
        return true;
    }
}
