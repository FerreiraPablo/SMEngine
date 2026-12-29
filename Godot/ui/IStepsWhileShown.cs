namespace Engine.Ui;

/// <summary>A shown message (<see cref="ShownMessage"/>) with something of its own to play on each update it shows.</summary>
public interface IStepsWhileShown
{
    /// <summary>One update has passed while it shows.</summary>
    void Step();
}
