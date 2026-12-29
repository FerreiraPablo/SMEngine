namespace Engine.Actors.Components;

/// <summary>Something that may show a frozen look, asked by a part of it that is dark while it does.</summary>
public interface IShowsFrozen
{
    /// <summary>Whether the picture of this update shows the frozen look.</summary>
    bool ShowsFrozenLook { get; }
}
