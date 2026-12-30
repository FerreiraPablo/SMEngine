using Engine.Collision;
using Engine.Content;
using Engine.Shared;
using Godot;

namespace Engine.World;

public partial class Terrain
{
    /// <summary>Puts a named patch of the layout in place. Applying one already applied changes nothing.</summary>
    /// <param name="name">What the layout calls the patch, which also keeps the tiles it replaces for taking it back.</param>
    /// <exception cref="ArgumentException">The layout has no patch of that name.</exception>
    public void ApplyPatch(string name)
    {
        TerrainPatch patch = PatchNamed(name);
        if (_replacedBy.ContainsKey(name))
            return;
        var replaced = new TileDefinition[patch.Tiles.Length][];
        for (int row = 0; row < patch.Tiles.Length; row++)
        {
            replaced[row] = new TileDefinition[patch.Tiles[row].Length];
            for (int column = 0; column < patch.Tiles[row].Length; column++)
            {
                TileDefinition under = _tiles[patch.Row + row][patch.Column + column], laid = patch.Tiles[row][column];
                replaced[row][column] = under;
                _tiles[patch.Row + row][patch.Column + column] = laid;
                if (laid.Kind == TileKind.Solid && under.Kind == TileKind.Empty && (laid.Picture == under.Picture || !DrawnAsRock(laid)))
                    _openMadeSolid.Add((patch.Row + row, patch.Column + column));
            }
        }

        _replacedBy[name] = replaced;
        ShowTilesInPlace();
    }

    /// <summary>
    /// Walls up <paramref name="region"/>, in tiles, with the tile beyond one side of it, as a doorway the world's
    /// layout leads nowhere is walled up (#4886): a region taller than it is wide takes the tile above it, cloned down
    /// through it; any other the tile to its left, cloned across. It stays so while the layout is loaded.
    /// </summary>
    /// <param name="region">The doorway's tiles: its first column and row, and how many of each.</param>
    /// <exception cref="ArgumentException">The region is empty, or lies against the layout's edge on the side its tile is taken from, or past an edge.</exception>
    public void WallUp(Rect2I region)
    {
        bool down = region.Size.Y > region.Size.X;
        Vector2I from = down ? new Vector2I(region.Position.X, region.Position.Y - 1) : new Vector2I(region.Position.X - 1, region.Position.Y);
        if (region.Size.X <= 0 || region.Size.Y <= 0 || from.X < 0 || from.Y < 0 || region.End.X > Layout.Columns || region.End.Y > Layout.Rows)
            throw new ArgumentException($"The tiles {region} of the layout {LayoutFile} cannot be walled up with the tile at {from}.", nameof(region));
        for (int row = region.Position.Y; row < region.End.Y; row++)
        {
            for (int column = region.Position.X; column < region.End.X; column++)
                _tiles[row][column] = down ? _tiles[from.Y][column] : _tiles[row][from.X];
        }

        ShowTilesInPlace();
    }

    /// <summary>
    /// Makes <paramref name="region"/>, in tiles, empty air, as the head of a doorway walled up is (#4886). It stays so
    /// while the layout is loaded.
    /// </summary>
    /// <param name="region">The head's tiles: its first column and row, and how many of each.</param>
    /// <exception cref="ArgumentException">The region is empty or lies past an edge of the layout.</exception>
    public void ClearToAir(Rect2I region)
    {
        if (region.Size.X <= 0 || region.Size.Y <= 0 || region.Position.X < 0 || region.Position.Y < 0 || region.End.X > Layout.Columns || region.End.Y > Layout.Rows)
            throw new ArgumentException($"The tiles {region} of the layout {LayoutFile} are not all within it.", nameof(region));
        var air = new TileDefinition(TileKind.Empty, null, "", 0, 0, "");
        for (int row = region.Position.Y; row < region.End.Y; row++)
        {
            for (int column = region.Position.X; column < region.End.X; column++)
                _tiles[row][column] = air;
        }

        ShowTilesInPlace();
    }

    /// <summary>Takes a named patch back, restoring the tiles it replaced. Taking back one not applied changes nothing.</summary>
    /// <param name="name">What the layout calls the patch, whether or not it is applied now.</param>
    /// <exception cref="ArgumentException">The layout has no patch of that name.</exception>
    public void RevertPatch(string name)
    {
        TerrainPatch patch = PatchNamed(name);
        if (!_replacedBy.Remove(name, out TileDefinition[][]? replaced))
            return;
        for (int row = 0; row < replaced.Length; row++)
        {
            for (int column = 0; column < replaced[row].Length; column++)
            {
                _tiles[patch.Row + row][patch.Column + column] = replaced[row][column];
                _openMadeSolid.Remove((patch.Row + row, patch.Column + column));
            }
        }

        ShowTilesInPlace();
    }

    /// <summary>Whether the layout has a patch of a name.</summary>
    /// <param name="name">What a patch may be called, compared to the letter.</param>
    public bool HasPatch(string name) => Layout.Patches.ContainsKey(name);

    /// <summary>The layout's patches by name, for play begun in a room under way, which applies those it finds applied.</summary>
    internal IReadOnlyDictionary<string, TerrainPatch> Patches => Layout.Patches;

    /// <summary>Whether a named patch is in place.</summary>
    /// <param name="name">What the layout calls the patch; one the layout has not is not in place, and is no error.</param>
    public bool IsPatchApplied(string name) => _replacedBy.ContainsKey(name);

    /// <summary>The patch of the given name.</summary>
    /// <param name="name">What the layout calls it, to the letter.</param>
    /// <exception cref="ArgumentException">The layout has no patch of that name.</exception>
    private TerrainPatch PatchNamed(string name) =>
        Layout.Patches.TryGetValue(name, out TerrainPatch? patch)
            ? patch
            : throw new ArgumentException($"The layout {LayoutFile} has no patch named \"{name}\".", nameof(name));
}
