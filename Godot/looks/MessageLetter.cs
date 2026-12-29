using Engine.Mods;

namespace Engine.Looks;

/// <summary>A letter of a message's words, as the band writes it (<see cref="MessageLine"/>): <c>pen:words(letter.text, letter.x, letter.y, letter.lettering)</c> writes it where the band does.</summary>
/// <param name="Text">The letter.</param>
/// <param name="X">How far across its cell begins.</param>
/// <param name="Y">How far down its cell begins.</param>
/// <param name="Width">How far from it the next letter begins.</param>
/// <param name="Top">How far down the capitals of its lettering begin.</param>
/// <param name="Height">How tall the capitals are.</param>
/// <param name="Lettering">The lettering it is written in, by its data file.</param>
/// <param name="Colour">The one colour all of it is written in, before the band turns it to its own light.</param>
[ModRecord("message_letter")]
public sealed record MessageLetter(string Text, double X, double Y, double Width, double Top, double Height, string Lettering, LookColour Colour);
