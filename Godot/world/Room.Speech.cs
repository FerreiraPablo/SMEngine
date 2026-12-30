using Engine.Actors;
using Engine.Collision;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Mods;
using Engine.Shared;
using Engine.Ui;
using Godot;

namespace Engine.World;

public partial class Room
{
    /// <summary>The words things of the room are saying over play, in the order they began.</summary>
    private readonly List<SpokenLine> _spoken = [];

    /// <summary>
    /// Has <paramref name="speaker"/>, a thing of the room, say <paramref name="words"/> while play goes on: they are
    /// shown above it, following it, for <paramref name="updates"/> updates of the room, as the game says such words
    /// are shown (<see cref="GameDefinition.SpokenLineFile"/>). Words it was already saying give way to these. It is
    /// shown and nothing more: nothing of play reads it, and the player keeps control.
    /// </summary>
    /// <param name="speaker">The thing that says them, which stands in the room itself.</param>
    /// <param name="words">The words, by their name in the game's languages.</param>
    /// <param name="updates">How many updates they are shown for, more than nothing.</param>
    /// <exception cref="InvalidOperationException">The game names no file that says how such words are shown, or the speaker does not stand in the room.</exception>
    public void Say(Node2D speaker, string words, int updates)
    {
        ArgumentNullException.ThrowIfNull(speaker);
        ArgumentException.ThrowIfNullOrWhiteSpace(words);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(updates);
        if (speaker.GetParent() != this)
            throw new InvalidOperationException($"\"{speaker.Name}\" is to say \"{words}\" in the room \"{Name}\", but does not stand in it.");
        string file = Session.Definition.SpokenLineFile;
        if (file.Length == 0)
            throw new InvalidOperationException("The game's definition names no file that says how the words a thing says over play are shown.");
        SpokenLineStyleData style = Session.Content.Data<SpokenLineStyleData>(file);
        StopSaying(speaker);
        var line = new SpokenLine(speaker, words, Session.Text.Get(words), updates,
            style.Font.Length > 0 ? Ui.LetterFont.Read(Session.Content, style.Font) : null, style.Rise);
        _spoken.Add(line);
        AddChild(line);
    }

    /// <summary>The words <paramref name="speaker"/> is saying over play, by their name; null while it says none.</summary>
    /// <param name="speaker">A thing of the room.</param>
    public string? SaidBy(Node2D speaker) => _spoken.Find(line => line.Speaker == speaker)?.Words;

    /// <summary>Takes away the words <paramref name="speaker"/> is saying over play, if it says any.</summary>
    /// <param name="speaker">A thing of the room.</param>
    public void StopSaying(Node2D speaker)
    {
        foreach (SpokenLine line in _spoken.Where(line => line.Speaker == speaker).ToArray())
            Unsay(line);
    }

    /// <summary>Takes <paramref name="line"/> off the room.</summary>
    private void Unsay(SpokenLine line)
    {
        _spoken.Remove(line);
        RemoveChild(line);
        line.QueueFree();
    }

    /// <summary>Counts an update of the words said over play: those whose time is up are gone, and those whose speaker has left the room.</summary>
    private void StepSpoken()
    {
        foreach (SpokenLine line in _spoken.ToArray())
        {
            bool gone = !IsInstanceValid(line.Speaker) || line.Speaker.GetParent() != this || (line.Speaker is IRoomEntity entity && _leaving.Contains(entity));
            if (gone || --line.UpdatesLeft <= 0)
                Unsay(line);
        }
    }
}
