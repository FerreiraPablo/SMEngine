using Engine.Input;
using Godot;

namespace Engine.Ui;

/// <summary>A control laid over play that fingers hold (#4814). It says what each input it stands for is doing, and shows what holds it.</summary>
public abstract partial class TouchControl : Control
{
    /// <summary>A control <paramref name="size"/> in size, which Godot's own handling of fingers reaches through.</summary>
    /// <param name="size">How wide and tall it is to begin with, in the display's pixels, before the player resizes it.</param>
    protected TouchControl(Vector2 size)
    {
        Size = size;
        MouseFilter = MouseFilterEnum.Ignore;
    }

    /// <summary>
    /// What it is doing by the fingers on the screen, each by its number and where it stands in this control's own
    /// coordinates, any or none on it: the names of what it gives, each with whether it is held. It is asked once an update,
    /// with no fingers too, so that it may keep a finger that went down on it for as long as it stays down (#4846).
    /// </summary>
    /// <param name="fingers">Every finger now on the screen; a finger keeps its number until it is lifted.</param>
    public abstract IEnumerable<(string Name, InputState State)> Read(IReadOnlyList<(int Finger, Vector2 At)> fingers);
}
