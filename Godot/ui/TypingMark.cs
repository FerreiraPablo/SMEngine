namespace Engine.Ui;

/// <summary>
/// Something written among words that is not shown but done as the typing comes to it: a tag, in square brackets, as
/// <c>[wait 30]</c>. What typing itself does about a tag, and what it leaves to whoever has it typed, is
/// <see cref="TypedText"/>'s to say.
/// </summary>
/// <param name="At">How many characters of the words shown stand before it.</param>
/// <param name="Tag">Its name, the first word in the brackets.</param>
/// <param name="Value">What follows its name, or empty.</param>
public readonly record struct TypingMark(int At, string Tag, string Value);
