using Engine.Actors;
using Engine.Actors.Components;
using Engine.Content;
using Engine.World;
using Godot;
using Engine.Json;

namespace Engine.Editor;

/// <summary>
/// The picture a thing placed in a room is seen by in the editor, where nothing plays: the first its definition gives,
/// which is the first step of its first timeline, as it looks in the room it is placed in.
/// </summary>
internal static class FirstPicture
{
    /// <summary>The first picture of what <paramref name="visual"/> is the first visual of, where it lies, and the library its name is read by; null where its definition gives none.</summary>
    /// <param name="visual">A visual of a thing placed in the room; one that is not its thing's first has no picture here.</param>
    /// <param name="content">The library the thing's definition is read from.</param>
    /// <returns>The picture's name, where it is drawn from the thing's place, in pixels, and the library, drawn with the room's own graphics where the thing lies in a room.</returns>
    public static (string Picture, Vector2I At, ContentLibrary Content)? Of(ActorVisual visual, ContentLibrary content)
    {
        if (visual.GetParent() is not { } thing || thing.GetChildren().OfType<ActorVisual>().First() != visual)
            return null;
        string definition = RoomBuilder.DefinedBy.Select(setting => thing.Get(PlacedKind.PascalCase(setting)).AsString()).FirstOrDefault(file => file.Length > 0) ?? "";
        if (definition.Length == 0 || !content.Has(definition))
            return null;
        if (thing.GetParent()?.GetChildren().OfType<Terrain>().FirstOrDefault() is { } terrain && content.Has(terrain.LayoutFile))
            content = content.DrawnWith(terrain.Graphics);
        FirstPictureData values = content.Data<FirstPictureData>(definition);
        List<FirstPictureStep>? steps = values.Timelines?.Values.Select(timeline => timeline.Steps).FirstOrDefault()
            ?? (values.Timeline is { } file && content.Has(file) ? content.Data<FirstPictureData>(file).Steps : null);
        string picture = (steps?.FirstOrDefault()?.Picture ?? values.Picture) ?? "";
        picture = picture.Replace(Enemy.LookPlaceholder, thing.Get("Look").AsString(), StringComparison.Ordinal);
        if (picture.Length == 0 || !content.Has(picture))
            return null;
        Vector2I at = values.PictureOffset is { } offset ? new((int)offset.X, (int)offset.Y) : Vector2I.Zero;
        return (picture, at, content);
    }
}
