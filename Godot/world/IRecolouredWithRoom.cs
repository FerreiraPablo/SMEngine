namespace Engine.World;

/// <summary>Something placed in a room whose parts are shown in the room's colours, and change with them.</summary>
public interface IRecolouredWithRoom
{
    /// <summary>The parts of it a change of the room's colours is shown on.</summary>
    IEnumerable<Ui.IRecoloured> RecolouredParts { get; }
}
