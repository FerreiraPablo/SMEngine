using Engine.Mods;

namespace Engine.Looks;

/// <summary>Which of a message's words a line of them is of (<see cref="MessageLine"/>).</summary>
public enum MessagePart
{
    /// <summary>An item's name.</summary>
    Title,

    /// <summary>How an item is used, or what a notice says.</summary>
    Use,

    /// <summary>What an item is, smaller, under the rule.</summary>
    Description,

    /// <summary>The answers of a question.</summary>
    Answers,
}
