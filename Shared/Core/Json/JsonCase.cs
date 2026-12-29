namespace Engine.Json;

/// <summary>How a serializable class's property names and enum values are written.</summary>
public enum JsonCase
{
    /// <summary>In snake case: <c>PadClosingSound</c> is <c>pad_closing_sound</c>. What a class is written in unless it says otherwise.</summary>
    Snake,

    /// <summary>As the code declares them, <c>PadClosingSound</c>: for files players already hold that were written so.</summary>
    Pascal,
}
