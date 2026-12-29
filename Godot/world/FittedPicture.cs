using Godot;

namespace Engine.World;

/// <summary>
/// A light's picture cut to what of it is lit (<see cref="LightPictures.Fitted"/>, #4714): its pixels (<see cref="Picture"/>),
/// where in the whole picture they were cut from (<see cref="Within"/>), and where the light stands in the whole picture
/// (<see cref="Point"/>). <see cref="LightPictures.Cast"/> hands it to a light.
/// </summary>
public sealed class FittedPicture
{
    /// <summary>What was cut from a whole picture, made into a texture for a light.</summary>
    /// <param name="picture">The pixels kept.</param>
    /// <param name="within">Where in the whole picture they were cut from, in its pixels.</param>
    /// <param name="point">Where the light stands in the whole picture, in its pixels.</param>
    public FittedPicture(Image picture, Rect2I within, Vector2 point)
    {
        Picture = picture;
        Within = within;
        Point = point;
        Texture = ImageTexture.CreateFromImage(picture);
    }

    /// <summary>The pixels kept, as they were in the whole picture.</summary>
    public Image Picture { get; }

    /// <summary>Where in the whole picture <see cref="Picture"/> was cut from.</summary>
    public Rect2I Within { get; }

    /// <summary>Where the light stands in the whole picture.</summary>
    public Vector2 Point { get; }

    /// <summary>The picture as a light is handed it.</summary>
    public ImageTexture Texture { get; }

    /// <summary>
    /// Whether the light's point lies within what was kept or on its edge. Godot casts a light's shadows from where it
    /// stands out across its picture, so a light that casts shadows must; one that casts none, as a heat glow's, need not.
    /// </summary>
    public bool HoldsPoint => Point.X >= Within.Position.X && Point.X <= Within.End.X && Point.Y >= Within.Position.Y && Point.Y <= Within.End.Y;

    /// <summary>How far the middle of what was kept lies from the light's point, in the whole picture's pixels.</summary>
    public Vector2 MiddleFromPoint => Within.Position + (Vector2)Within.Size / 2 - Point;
}
