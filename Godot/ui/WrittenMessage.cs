using Godot;

namespace Engine.Ui;

/// <summary>
/// A message the game writes, in place of a picture of it: a title, and lines of words and pictures under it, each line
/// a paragraph that the box breaks where its width needs. A message box draws it in its style's lettering
/// (<see cref="MessageLettering"/>), sized to it.
/// </summary>
/// <param name="Title">The title, in the title's lettering.</param>
/// <param name="Lines">Each paragraph under the title: its pieces in order, words and pictures.</param>
public sealed record WrittenMessage(string Title, IReadOnlyList<IReadOnlyList<WrittenPiece>> Lines);
