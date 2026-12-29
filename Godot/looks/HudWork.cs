using Engine.Mods;

namespace Engine.Looks;

/// <summary>What a station of the room is at (<see cref="HudFacts"/>).</summary>
/// <param name="Message">The message that says its work is done, by its name, as <c>save_completed</c>: which work it is.</param>
/// <param name="Done">How far along it is, from 0 to 1, which it is on the update it finishes.</param>
/// <param name="Tells">Whether the game leaves that message out, for the look to tell of it.</param>
[ModRecord("hud_work")]
public sealed record HudWork(string Message, double Done, bool Tells);
