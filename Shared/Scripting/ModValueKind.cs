namespace Engine.Scripting;

/// <summary>What kind of value crosses between the game and a mod's code. There are no others, whatever the language.</summary>
public enum ModValueKind
{
    /// <summary>No value.</summary>
    Nil,

    /// <summary>True or false.</summary>
    Boolean,

    /// <summary>A number.</summary>
    Number,

    /// <summary>Text.</summary>
    Text,

    /// <summary>One of the game's things, by its handle.</summary>
    Thing,

    /// <summary>A table of values, each by a key that is text or a number (#5242): how the game's typed values cross, field by field.</summary>
    Table,

    /// <summary>A function of the code, by the file it is in and its name there (#5242): what a job runs. Only code gives one.</summary>
    Function,
}
