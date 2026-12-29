using Engine.Actors;
using Engine.Content;
using Engine.Shared;
using Engine.Values;

namespace Engine.Core;

/// <summary>A scaling of a whole amount: so many times it, over so many, what is left over cut off or rounding it up.</summary>
public readonly record struct Scaling(int Times, int Over, bool RoundsUp = false)
{
    /// <summary>The scaling that leaves an amount as it is.</summary>
    public static Scaling AsItIs { get; } = new(1, 1);

    /// <summary>The scaling <paramref name="data"/> gives in <paramref name="file"/>; none for as it is.</summary>
    internal static Scaling Of(string file, ScalingData? data)
    {
        if (data is null)
            return AsItIs;
        int over = data.Over ?? 1;
        if (data.Times < 0 || over <= 0)
            throw new ContentException(file, $"scales an amount by {data.Times} over {over}, which is no scaling.");
        return new Scaling(data.Times, over, data.RoundsUp ?? false);
    }

    /// <summary><paramref name="amount"/> scaled.</summary>
    public int Of(int amount) => checked(RoundsUp ? (amount * Times + Over - 1) / Over : amount * Times / Over);
}
