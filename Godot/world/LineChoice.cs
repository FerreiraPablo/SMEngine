using Engine.Looks;
using Engine.Ui;
using Godot;

namespace Engine.World;

/// <summary>
/// A choice among several lines for a thing to say, so that it never says the same one twice running. It draws from a
/// chance of its own (<see cref="LookChance"/>), never from play's: what is said changes nothing of play.
/// </summary>
/// <param name="lines">The lines chosen among, each by its name in the game's languages; one at least.</param>
/// <param name="chance">The chance it draws from, as one begun from the room's name and the speaker's.</param>
public sealed class LineChoice(IReadOnlyList<string> lines, LookChance chance)
{
    /// <summary>The line chosen last; less than nought before any.</summary>
    private int _last = -1;

    /// <summary>The next line to say: any of them at first, and after that any but the one said last, where there is more than one.</summary>
    /// <returns>The line, by its name.</returns>
    /// <exception cref="InvalidOperationException">There are no lines to choose among.</exception>
    public string Next()
    {
        if (lines.Count == 0)
            throw new InvalidOperationException("A choice among lines to say has no lines.");
        if (lines.Count == 1)
            return lines[_last = 0];
        if (_last < 0)
            return lines[_last = chance.Below(lines.Count)];

        // One of the others, each as likely: a draw among one fewer, stepped past the one said last.
        int drawn = chance.Below(lines.Count - 1);
        return lines[_last = drawn >= _last ? drawn + 1 : drawn];
    }
}
