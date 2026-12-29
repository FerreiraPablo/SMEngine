using Engine.Ui;
using Godot;

namespace Engine.Core;

/// <summary>
/// What is asked of the notice: to show <paramref name="Message"/>, or to put it away if it is the one up.
/// </summary>
/// <param name="Message">The message, by name.</param>
/// <param name="Shows">True to show it, false to put it away.</param>
public readonly record struct NoticeRequest(string Message, bool Shows);
