using Engine.Collision;
using Engine.Shared;
using Godot;

namespace Engine.Actors.Components;

/// <summary>What places a chain's links each update.</summary>
public interface IChainRule
{
    /// <summary>Puts each of <paramref name="links"/> where it is on this update.</summary>
    void Place(IReadOnlyList<ChainLink> links);
}
