namespace Engine.Content;

/// <summary>How a font file's letters are drawn (<see cref="ContentLibrary.LoadFont(string, FontDrawing)"/>).</summary>
public enum FontDrawing
{
    /// <summary>With hard edges, on whole pixels, and never helped out by a font of the system's: a font drawn on a grid of pixels, which stays on it.</summary>
    Hard,

    /// <summary>Smoothed, hinted lightly and placed between pixels where it is small, a font of the system's drawing what it lacks: a font of curves, at any size.</summary>
    Smooth,

    /// <summary>The pictures the file holds, in their own colours and on whole pixels, a font of the system's drawing what it lacks: a font of pictures, as one of emoji is.</summary>
    Pictures,
}
