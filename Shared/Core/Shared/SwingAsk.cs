namespace Engine.Shared;

/// <summary>How the press of a swing's action asks for the swing.</summary>
public enum SwingAsk
{
    /// <summary>At the press itself.</summary>
    Pressed,

    /// <summary>As the action is let go, having been held for fewer updates than the swing says.</summary>
    Tapped,

    /// <summary>As the action has been held for as many updates as the swing says.</summary>
    Held,
}
