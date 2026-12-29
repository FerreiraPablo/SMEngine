using Engine.Mods;

namespace Engine.Looks;

/// <summary>A button's key drawn among a message's words (<see cref="MessageLine"/>), which the band goes on drawing beneath what a look draws.</summary>
/// <param name="Letter">The one letter it shows; nil for one that shows a shape, an arrow or a word.</param>
/// <param name="X">How far across its left edge is.</param>
/// <param name="Y">How far down its top edge is.</param>
/// <param name="Width">How wide it is.</param>
/// <param name="Height">How high it is.</param>
[ModRecord("message_key")]
public sealed record MessageKey(string? Letter, double X, double Y, double Width, double Height);
