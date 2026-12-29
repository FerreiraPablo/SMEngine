using Godot;

namespace Engine.Ui;

/// <summary>
/// A message as a band shows it: an item's, with its <paramref name="Title"/>, the item's
/// <paramref name="Picture"/>, if it has one, how it is used and its description; or, with no title, a station's or the ship's
/// notice, its lines as <paramref name="Use"/>, and the words of its <paramref name="Answers"/> where it asks.
/// </summary>
/// <param name="Title">What the item is called; empty for a notice, which is how one is told.</param>
/// <param name="Use">How the item is used, or the notice's lines: paragraphs, each its pieces.</param>
/// <param name="Description">What the item is, in paragraphs likewise.</param>
/// <param name="Picture">What the item looks like; null where it has no picture, and for a notice.</param>
/// <param name="Answers">What its two answers say; null for a message that asks nothing.</param>
public sealed record BandMessage(
    string Title, IReadOnlyList<IReadOnlyList<BandPiece>> Use, IReadOnlyList<IReadOnlyList<BandPiece>> Description, Texture2D? Picture = null, (string Yes, string No)? Answers = null)
{
    /// <summary>Whether it is a notice, not an item's.</summary>
    public bool IsNotice => Title.Length == 0;
}
