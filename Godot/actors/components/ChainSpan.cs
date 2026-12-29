using Engine.Shared;

namespace Engine.Actors.Components;

/// <summary>
/// The rule of a chain stretched between two ends: its links spread evenly from <see cref="From"/> toward
/// <see cref="To"/>, none on either end, each on a whole pixel.
/// </summary>
public sealed class ChainSpan : IChainRule
{
    /// <summary>The end link 0 is nearest.</summary>
    public PixelPosition From { get; set; }

    /// <summary>The end the last link is nearest.</summary>
    public PixelPosition To { get; set; }

    /// <inheritdoc/>
    public void Place(IReadOnlyList<ChainLink> links)
    {
        ArgumentNullException.ThrowIfNull(links);
        int across = To.X.Whole - From.X.Whole, down = To.Y.Whole - From.Y.Whole;
        foreach (ChainLink link in links)
        {
            int share = link.Index + 1, shares = links.Count + 1;
            link.Position = PixelPosition.FromWhole(From.X.Whole + across * share / shares, From.Y.Whole + down * share / shares);
        }
    }
}
