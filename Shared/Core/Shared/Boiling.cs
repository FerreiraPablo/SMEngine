namespace Engine.Shared;

/// <summary>How a hot liquid is drawn where it is drawn boiling: which of the two looks of one it has.</summary>
public enum Boiling
{
    /// <summary>Thick and molten, as lava: its own colour added over what lies behind it, slow heavy bubbles, a low splash that cools as it falls.</summary>
    Thick,

    /// <summary>Thin and caustic, as acid: what lies behind it seen through it, quick bubbles all through it, fumes, and a splash nearly water's.</summary>
    Thin,
}
