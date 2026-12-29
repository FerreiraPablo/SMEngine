using Engine.Mods;

namespace Engine.Looks;

/// <summary>A line of a message's words (<see cref="SeenMessage"/>).</summary>
/// <param name="Part">Which of the message's words it is of.</param>
/// <param name="X">How far across its left edge is.</param>
/// <param name="Y">How far down its top edge is.</param>
/// <param name="Width">How wide it is.</param>
/// <param name="Height">How high it is.</param>
/// <param name="Letters">Its letters, from its left, the spaces between its words left out.</param>
/// <param name="Keys">The keys of buttons drawn among its words, from its left; none where it has none.</param>
[ModRecord("message_line")]
public sealed record MessageLine(MessagePart Part, double X, double Y, double Width, double Height, IReadOnlyList<MessageLetter> Letters, IReadOnlyList<MessageKey> Keys);
