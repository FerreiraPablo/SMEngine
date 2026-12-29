namespace Engine.Shared;

/// <summary>One of the pieces a step shows together: a sprite of its own, shown where the step puts it.</summary>
/// <param name="Picture">The piece's picture, as a path within the assets tree.</param>
/// <param name="At">Where its top-left corner lies from the step's own offset, in whole pixels across and down.</param>
/// <param name="Turn">The turn it is shown by in itself, its corner staying where it lies.</param>
public sealed record TimelinePiece(string Picture, (int X, int Y) At, Engine.Content.PictureTurn Turn)
{
    /// <summary>
    /// The piece of the picture that is shown, as where its corner lies in the picture and its size, in whole pixels;
    /// null for all of it. A bar of which more shows at each step is one picture, and each step a piece of it.
    /// </summary>
    public (int X, int Y, int Width, int Height)? From { get; init; }
}
