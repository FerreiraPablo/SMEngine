using System.Diagnostics.CodeAnalysis;
using Engine.Collision;
using Engine.Content;
using Engine.Scripting;
using Engine.Shared;
using Godot;

namespace Engine.Mods;

/// <summary>What a thing of a generated class has of its mod's code, and how each of its members asks it.</summary>
internal struct ModSide
{
    /// <summary>Whether the code is being opened, which asks the thing for its data: what it asks is the game's own.</summary>
    private bool _opens;

    /// <summary>Whether the thing's data is known to name no code, so that none is looked for until it is let go of.</summary>
    private bool _none;

    /// <summary>The code; null until it is first asked for once the thing knows its data, and once the thing has left the tree.</summary>
    public ModPart? Part { get; private set; }

    /// <summary>Whether the code of <paramref name="thing"/> has a function <paramref name="name"/>, by which it answers the member of that name.</summary>
    /// <param name="thing">The thing.</param>
    /// <param name="name">The member's name to code.</param>
    /// <param name="part">The code, where it has the function.</param>
    /// <param name="asked">The function's number in it.</param>
    public bool Asks(object thing, string name, [NotNullWhen(true)] out ModPart? part, out int asked)
    {
        if (Part is null && !_opens && !_none)
        {
            _opens = true;
            try
            {
                (Part, _none) = ModClass.Open(thing);
            }
            finally
            {
                _opens = false;
            }
        }

        part = Part;
        int? found = part is null || part.IsToAnswerItself(name) ? null : part.Find(name);
        asked = found ?? 0;
        return found is not null;
    }

    /// <summary>Has the code forget the thing.</summary>
    public void LetGo()
    {
        Part?.LetGo();
        (Part, _none) = (null, false);
    }
}
