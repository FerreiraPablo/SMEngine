using Engine.Collision;
using Engine.Content;
using Engine.Shared;
using Godot;

namespace Engine.World;

public partial class Terrain
{
    /// <summary>
    /// The shadows its solid tiles cast and the light on its tiles and on the solid part in front, made as it first
    /// enters play on the main canvas; none in the editor. While they are, the tiles themselves take no light.
    /// </summary>
    private TerrainShadows? _shadows;

    /// <summary>Whether light meets its rock: it is lit (in play on the main canvas) and its shadows are built.</summary>
    internal bool HasShadows => _shadows is { IsBuilt: true };

    /// <summary>
    /// Whether light meets rock at <paramref name="at"/>, a point on the canvas (<see cref="TerrainShadows.StopsLightAt"/>).
    /// Asked only of a terrain whose light meets its rock (<see cref="HasShadows"/>).
    /// </summary>
    /// <param name="at">The point, on the canvas and not in the room's own pixels.</param>
    /// <exception cref="InvalidOperationException">The terrain is not lit.</exception>
    internal bool StopsLightAt(Vector2 at) =>
        (_shadows ?? throw new InvalidOperationException($"The terrain of \"{GetParent()?.Name}\" is not lit: nothing asks where light meets its rock.")).StopsLightAt(at);

    /// <summary>
    /// Whether the room's pixel at <paramref name="x"/>, <paramref name="y"/> stops light going on past it as the terrain is
    /// now (<see cref="BlockingPixels"/>), as its shadows are built from: past the room's edges is rock. Asked of any terrain,
    /// lit or not, as a look asks it (<see cref="Engine.Looks.SeenRoom"/>).
    /// </summary>
    /// <param name="x">How many of the room's pixels from its left edge.</param>
    /// <param name="y">How many of the room's pixels from its top.</param>
    internal bool StopsLightAtPixel(int x, int y)
    {
        if (x < 0 || y < 0 || x >= WidthInPixels || y >= HeightInPixels)
            return true;
        int size = TileSize;
        return BlockingShapeAt(y / size, x / size) is { } shape && shape[y % size * size + x % size];
    }

    /// <summary>The ways it looks for the open from a point in rock: up first, as a surface set in a floor faces up.</summary>
    private static readonly Vector2[] Ways = [Vector2.Up, Vector2.Left, Vector2.Right, Vector2.Down];

    /// <summary>
    /// The point nearest <paramref name="at"/>, a point in the place <paramref name="canvas"/> lays on the canvas (where a
    /// glow's light stands), straight up, left, right or down where light does not meet rock: <paramref name="at"/> itself
    /// when it is open. A glow set in rock casts its light from there (an elevator's pad and platform over the blocks they
    /// rest on): from inside the rock, the rock's own shadow would swallow it all. Looked for as far as the room reaches.
    /// </summary>
    /// <param name="canvas">From the place's own pixels to the canvas's.</param>
    /// <param name="at">The point, in the place's own pixels, as what is given back is.</param>
    /// <param name="glowing">The name of what glows, for the error.</param>
    /// <exception cref="InvalidOperationException">The room is all rock about the point: <paramref name="glowing"/>, what glows there, has no open to light from.</exception>
    internal Vector2 OpenNear(Transform2D canvas, Vector2 at, string glowing)
    {
        if (!StopsLightAt(canvas * at))
            return at;

        // Past the room's edges is rock with no open about it: a surface out there (a shot flown past the room's corner)
        // looks for the open from the nearest point of the room.
        Vector2 from = canvas.AffineInverse() * NearestWithin(canvas * at);
        int across = Math.Max(WidthInPixels, HeightInPixels);
        for (int apart = 0; apart <= across; apart++)
        {
            foreach (Vector2 way in Ways)
            {
                Vector2 point = from + way * apart;
                if (!StopsLightAt(canvas * point))
                    return point;
            }
        }

        // No straight way meets the open (a part of a boss past the room's edge, beside the wall's foot): the open
        // nearest it any way, ring by ring about it.
        for (int apart = 1; apart <= across; apart++)
        {
            for (int along = -apart; along <= apart; along++)
            {
                foreach (Vector2 point in (Vector2[])[from + new Vector2(along, -apart), from + new Vector2(along, apart), from + new Vector2(-apart, along), from + new Vector2(apart, along)])
                {
                    if (!StopsLightAt(canvas * point))
                        return point;
                }
            }
        }

        throw new InvalidOperationException($"The glow of \"{glowing}\" at {canvas * at} lies in rock with no open about it, in {GetParent()?.Name}.");
    }

    /// <summary>The point of the room nearest <paramref name="at"/>, a point on the canvas: itself where it lies within the room.</summary>
    /// <param name="at">The point on the canvas, which may lie past the room's edges.</param>
    /// <returns>The point found, on the canvas too.</returns>
    internal Vector2 NearestWithin(Vector2 at)
    {
        Vector2 local = ToLocal(at);
        return ToGlobal(new Vector2(Math.Clamp(local.X, 0, WidthInPixels - 1), Math.Clamp(local.Y, 0, HeightInPixels - 1)));
    }

    /// <summary>
    /// The light on its wall tiles, on the rock drawn in front of the room's things, on the cave wall's open pixels in the
    /// parts drawn in front, and on its mid-ground; null for a terrain not lit.
    /// </summary>
    private TerrainLight? _light, _frontLight, _frontWallLight, _midLight;

    /// <summary>The light in the room's air, over its tiles and behind what stands in it; null for a terrain not lit.</summary>
    private AirLight? _air;

    /// <summary>The air over the open pixels of the tiles' pieces drawn in front, as over the wall beside them.</summary>
    private FrontAirLight? _frontAir;

    /// <summary>The light on the room's pictures of its rock other than its tiles: a turning floor's (<see cref="LightAlso"/>).</summary>
    private readonly List<TerrainLight> _alsoLit = [];

    /// <summary>
    /// Has <paramref name="light"/> read how deep in rock each pixel of the room lies, as its tiles' light does: the
    /// light on a picture of the room's rock that is not its tiles. Where the terrain is not lit, it reads none, and
    /// lights nothing.
    /// </summary>
    /// <param name="light">What lights the picture; it is kept, and told again as the rock changes.</param>
    internal void LightAlso(TerrainLight light)
    {
        _alsoLit.Add(light);
        FollowLight();
    }

    /// <summary>
    /// Turns its shadows, and the air's reading of the rock, with the room as it is shown turned
    /// (<see cref="Room.ShownTurn"/>): the room's rock is drawn turned, so where light stops turns with it.
    /// </summary>
    /// <param name="turn">From the room's pixels as it is level to where they are shown; the identity while it is level.</param>
    internal void TurnLight(Transform2D turn)
    {
        if (_shadows is null || _shadows.Transform == turn)
            return;
        _shadows.Transform = turn;
        _air?.Turn(turn);
        _frontAir?.Turn(turn);
    }

    /// <summary>
    /// Draws on <paramref name="glow"/> the emission maps of the pictures, as they are now, of the tiles in
    /// <paramref name="tiles"/> (rows and columns) whose picture has one (<see cref="TerrainGlow"/>).
    /// </summary>
    /// <param name="glow">The piece of the glow drawing itself, whose first pixel lies at the room's.</param>
    /// <param name="tiles">The tiles of the piece: the first column and row, and how many of each.</param>
    private void DrawGlow(CanvasItem glow, Rect2I tiles)
    {
        if (_layout is null || _content is null)
            return;
        int size = TileSize;
        for (int row = tiles.Position.Y; row < Math.Min(tiles.End.Y, _tiles.Length); row++)
        {
            for (int column = tiles.Position.X; column < Math.Min(tiles.End.X, _tiles[row].Length); column++)
            {
                string picture = PictureShownAt(row, column);
                if (picture.Length > 0 && _content.LoadMapOf(picture, ContentLibrary.EmissionMap) is { } map)
                    glow.DrawTextureRect(map, new Rect2(column * size, row * size, size, size), tile: false);
            }
        }
    }

    /// <summary>
    /// Lit, the solid part in front takes its light as the tiles do, faded into the rock, and the open part in front
    /// (grass, a machine the player passes behind) about its outline only (<see cref="EdgeLight"/>): once both the
    /// light and the parts in front are made, whichever is made first (a layout is loaded before the terrain enters
    /// play).
    /// </summary>
    private void LightFront()
    {
        if (_shadows is null || _frontLight is not null)
            return;
        // The rock in front is the room's walls, most of its rock, its slopes and partial blocks by their rock too
        // (#4520), and every light falls on its face, the player's visor's too (#4465): kept off it with what the
        // player stands inside (#4099), no wall showed an edge where the player's light met it.
        _frontLight = new TerrainLight { Name = "FrontLight", ZAsRelative = false, ZIndex = RoomDepth.TilesInFront };
        AddChild(_frontLight, forceReadableName: false, InternalMode.Back);
        TileChunks.DrawFor(this, _frontLight, (on, tiles) => DrawFront(on, FrontTiles.Rock, tiles));
        // A tile's picture goes on into the next tile's: its edge is no outline. Its pictures lie in the atlas's cells.
        _frontOpenLight = new EdgeLight
        {
            Name = "FrontOpenLight", PastEdgeCovered = true, ZAsRelative = false, ZIndex = RoomDepth.TilesInFront,
        };
        AddChild(_frontOpenLight, forceReadableName: false, InternalMode.Back);
        ShowCells();
        TileChunks.DrawFor(this, _frontOpenLight, (on, tiles) => DrawFront(on, FrontTiles.NotRock, tiles));
        // The tiles' pieces drawn in front (a slope's and a block's, eight pixels square) hold some of the cave wall's
        // open pixels beside the rock. Those are the wall, lit as the wall beside them is, by every light, the player's
        // too: lit only about the rock's outline, a piece drawn whole showed a dark square in the lit wall about a
        // rough ledge (#4334). The air glows over them as over the wall beside them, and nowhere in rock. An open
        // tile's part in front (a sheet of falling sand, grass) is no wall: it is lit about its outline alone, as all
        // light lies behind it; lit through, the sand took the light of the player's visor and showed every tile's edge
        // (#4416).
        _frontWallLight = new TerrainLight
        {
            Name = "FrontWallLight", Lights = TerrainLight.Part.Open, RoomPlace = this, ZAsRelative = false,
            ZIndex = RoomDepth.TilesInFront,
        };
        AddChild(_frontWallLight, forceReadableName: false, InternalMode.Back);
        TileChunks.DrawFor(this, _frontWallLight, (on, tiles) => DrawFront(on, FrontTiles.Shaped, tiles));
        _frontAir = new FrontAirLight { Name = "FrontAir" };
        AddChild(_frontAir, forceReadableName: false, InternalMode.Back);
        // What of its tiles glows, over everything of the tiles, their parts in front too: the one lamp that glows is
        // on a housing drawn in front of the player (#4393); drawn at the tiles' own depth, the housing's part in front
        // hid it.
        var glow = new TerrainGlow { Name = "Glow", ZAsRelative = false, ZIndex = RoomDepth.TilesInFront };
        AddChild(glow, forceReadableName: false, InternalMode.Back);
        TileChunks.DrawFor(this, glow, DrawGlow);
        // Its tiles' lamps light the room about them (#4570), where any of its tiles lights.
        if (_content is not null && TilesThatLight().Any())
            AddChild(new TileLamps { Name = "Lamps", Of = this, Content = _content }, forceReadableName: false, InternalMode.Back);
        TileChunks.DrawFor(this, _frontAir, (on, tiles) => DrawFront(on, FrontTiles.All, tiles));
    }

    /// <summary>The light about the outline of what is drawn in front and is no rock; null for a terrain not lit.</summary>
    private EdgeLight? _frontOpenLight;

    /// <summary>
    /// Tells the light on the open part in front where its pictures lie in the atlas, once both are made, whichever is
    /// made first: a terrain may enter play before its layout loads, and its atlas is made as the layout loads.
    /// </summary>
    private void ShowCells()
    {
        if (_frontOpenLight is not null && _atlas is not null && _layout is not null)
            _frontOpenLight.Cells = (_layout.TileSize, TileAtlas.Inset, _atlas.Cell);
    }

    /// <summary>
    /// Has the shadows and the light on its tiles follow the tiles as they are now: those of <paramref name="only"/>
    /// alone changed, or any of them for null.
    /// </summary>
    /// <param name="only">The row and column of each tile that changed; null to work out every tile's again.</param>
    private void FollowLight(IReadOnlyCollection<(int Row, int Column)>? only = null)
    {
        if (_shadows is null)
            return;
        _shadows.Follow(only, later: _lightsLater);
        LightFollowsShadows();
    }

    /// <summary>Has the light on its tiles read how deep in rock each pixel lies, as its shadows have measured it: none before they are built.</summary>
    private void LightFollowsShadows()
    {
        if (_shadows?.Depth is not { } depth)
            return;
        var size = new Vector2(Columns * TileSize, Rows * TileSize);
        _light?.Follow(depth, size);
        _midLight?.Follow(depth, size);
        _frontLight?.Follow(depth, size);
        _frontWallLight?.Follow(depth, size);
        _air?.Follow(depth, size);
        _frontAir?.Follow(depth, size);
        foreach (TerrainLight also in _alsoLit)
            also.Follow(depth, size);
    }

    /// <summary>Whether the tile at a row and column, as it is now, lights the room about it (<see cref="TileDefinition.Lights"/>).</summary>
    /// <param name="row">The tile's row, counted from none; one past the room's last has no light.</param>
    /// <param name="column">The tile's column, counted from none; one past the room's last has no light.</param>
    internal bool LightsAt(int row, int column) => row < _tiles.Length && column < _tiles[row].Length && _tiles[row][column].Lights;
}
