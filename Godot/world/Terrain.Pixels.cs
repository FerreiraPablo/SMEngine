using Engine.Collision;
using Engine.Content;
using Engine.Shared;
using Godot;

namespace Engine.World;

public partial class Terrain
{
    /// <summary>
    /// How which of its tiles are rock is told, as light meets them: by each tile's kind, or from how the room shows its
    /// pictures. The room sets it as the game says (<see cref="Core.GameDefinition.RockToldBy"/>) before the layout is
    /// loaded.
    /// </summary>
    public RockTold RockToldBy { get; set; }

    /// <summary>
    /// The tile pictures that are rock wherever a solid or open tile shows them, said outright, whatever is told of
    /// them otherwise. Each is as the room's layouts name it.
    /// </summary>
    [Export]
    public string[] Rock { get; set; } = [];

    /// <summary>
    /// The tile pictures that are not rock wherever a solid or open tile shows them, said outright, whatever is told of
    /// them otherwise: a solid tile showing one takes light as the wall behind it does. Each is as the room's layouts
    /// name it.
    /// </summary>
    [Export]
    public string[] NotRock { get; set; } = [];

    /// <summary>
    /// The tile pictures light falls on through and through, as on a thing standing in the room rather than on rock
    /// (#3999): statues built of tiles. Each is as the room's layouts name it. They stop
    /// light going on past them, as they stop the player (<see cref="BlockingPixels"/>).
    /// </summary>
    [Export]
    public string[] LitThrough { get; set; } = [];

    /// <summary>
    /// The tile pictures light passes through as through the open though they stop the player: glass, the one thing
    /// that does, everything else that stops the player stopping light (the owner's, 2026-12-05, #4558). Each is as the
    /// room's layouts name it.
    /// </summary>
    [Export]
    public string[] LightPasses { get; set; } = [];

    /// <summary>
    /// The tile pictures that, shown on an open tile, are not the room's rock (<see cref="DrawnAsRock"/>): light meets such
    /// a tile as an open tile drawn over, not as a false wall, and it does not count as the open where the room's pictures
    /// of rock are told. A statue whose tunnel the player walks through behind it is drawn with bricks of
    /// the room's rock among its own blocks and grille: taken for a false wall, the bricks caught the player's light on
    /// their faces against the grille. Its sculpture over the tunnel shows the same pictures on its solid tiles as on
    /// two open ones of the tunnel, and as many open as solid, those pictures were the open's, so the solid sculpture
    /// took light as the cave wall behind does: the bricks gone from the rock, the player's light lit it whole (#5326).
    /// Each is as the room's layouts name it. Read only where rock is told by the room's pictures (<see
    /// cref="RockTold.ByPictures"/>).
    /// </summary>
    [Export]
    public string[] NotRockWhenOpen { get; set; } = [];

    /// <summary>
    /// The room's pixels that stop light going on past them as the terrain is now, row by row (#3999): whatever stops the player, whole (a solid tile, a block solid now, a slope on its own side of its line; the
    /// owner's, 2026-12-05: nothing that stops the player lets light out at its other side), save glass (<see
    /// cref="LightPasses"/>); and the rock drawn where the player passes, an open tile drawn as the room's rock where
    /// its picture draws rock (<see cref="RockPixels"/>, <see cref="DrawnAsRock"/>) and a slope's rock drawn past its
    /// line, save where its picture covers its open side whole and draws the open there itself. The clear
    /// pixels a tile's picture leaves within rock, the seams between its stones, stop light as the rock about them: taken
    /// for the open, light went into the rock along them, as deep as they ran (#4558, #4555). An unseen wall that holds
    /// the player (<see cref="IsUnseenWall"/>) stops none: nothing is drawn there, so light goes on past it as through
    /// the open it is drawn as (#4398, #4616, #5340).
    /// </summary>
    internal bool[] BlockingPixels() => RoomPixels(StoppingShapeAt);

    /// <summary>
    /// The room's pixels lit as rock as the terrain is now, row by row: those that stop light (<see cref="BlockingPixels"/>)
    /// less the tiles lit through and through: the statues built of tiles (<see cref="LitThrough"/>) and the solid tiles
    /// drawn as the open, a hidden wall drawn as the cave wall behind, which takes light as the cave wall beside it does
    /// (#4398). They stop light going on past them, save the unseen walls a patch raises (<see cref="IsUnseenWall"/>),
    /// which stop none. How deep into rock each
    /// pixel lies, and so how its light fades, is measured from these.
    /// </summary>
    internal bool[] SolidPixels() => RoomPixels(SolidShapeAt);

    /// <summary>The room's pixels, row by row, each tile's as <paramref name="shapeAt"/> gives them.</summary>
    /// <param name="shapeAt">Gives the pixels set of the tile at a row and column, a tile's size row by row; null for none.</param>
    private bool[] RoomPixels(Func<int, int, bool[]?> shapeAt)
    {
        var pixels = new bool[WidthInPixels * HeightInPixels];
        for (int row = 0; row < _tiles.Length; row++)
        {
            for (int column = 0; column < _tiles[row].Length; column++)
                WritePixels(shapeAt(row, column), row, column, pixels);
        }

        return pixels;
    }

    /// <summary>
    /// Writes the pixels lit as rock of the tile at a row and column as it is now (<see cref="SolidPixels"/>) into
    /// <paramref name="solid"/>, the room's, row by row: so only the tiles that change are worked out again as they
    /// change, an animated tile's every step having worked out the whole room's (#4439).
    /// </summary>
    /// <param name="row">The tile's row, which must lie within the room.</param>
    /// <param name="column">The tile's column, which must lie within the room.</param>
    /// <param name="solid">The room's pixels, of which only the tile's own are written, set or cleared.</param>
    internal void WriteSolidPixels(int row, int column, bool[] solid) => WritePixels(SolidShapeAt(row, column), row, column, solid);

    /// <summary>Writes the pixels that stop light of the tile at a row and column as it is now (<see cref="BlockingPixels"/>) into <paramref name="blocking"/>, as <see cref="WriteSolidPixels"/>.</summary>
    /// <param name="row">The tile's row, which must lie within the room.</param>
    /// <param name="column">The tile's column, which must lie within the room.</param>
    /// <param name="blocking">The room's pixels, of which only the tile's own are written, set or cleared.</param>
    internal void WriteBlockingPixels(int row, int column, bool[] blocking) => WritePixels(StoppingShapeAt(row, column), row, column, blocking);

    /// <summary>Whether any of the tile at a row and column's pixels stop light going on past them as it is now (<see cref="BlockingPixels"/>).</summary>
    /// <param name="row">The tile's row, which must lie within the room.</param>
    /// <param name="column">The tile's column, which must lie within the room.</param>
    internal bool BlocksLight(int row, int column) => StoppingShapeAt(row, column) is not null;

    /// <summary>
    /// Which of the tile at a row and column's pixels stop light going on past them (<see cref="BlockingPixels"/>): those
    /// that stop it as the rock beside them reads it (<see cref="BlockingShapeAt"/>), save an unseen wall's, which stop
    /// none. The rock beside such a wall still reads it as stopping light, so the faces it holds against the wall are lit
    /// as they were.
    /// </summary>
    /// <param name="row">The tile's row, which must lie within the room.</param>
    /// <param name="column">The tile's column, which must lie within the room.</param>
    /// <returns>The pixels, a tile's size row by row; null for none.</returns>
    private bool[]? StoppingShapeAt(int row, int column) => IsUnseenWall(row, column) ? null : BlockingShapeAt(row, column);

    /// <summary>Writes <paramref name="shape"/>, a tile's pixels, into the room's, <paramref name="pixels"/>, at a row and column; none for null.</summary>
    /// <param name="shape">The tile's pixels, a tile's size row by row; null clears them all.</param>
    /// <param name="row">The row of tiles they are written at.</param>
    /// <param name="column">The column of tiles they are written at.</param>
    /// <param name="pixels">The room's pixels, row by row.</param>
    private void WritePixels(bool[]? shape, int row, int column, bool[] pixels)
    {
        ArgumentNullException.ThrowIfNull(pixels);
        int size = TileSize, width = WidthInPixels;
        for (int y = 0; y < size; y++)
        {
            int at = (row * size + y) * width + column * size;
            if (shape is null)
                Array.Clear(pixels, at, size);
            else
                shape.AsSpan(y * size, size).CopyTo(pixels.AsSpan(at, size));
        }
    }

    /// <summary>Each slope's pixels that stop light, by its tile, worked out once for the layout loaded.</summary>
    private readonly Dictionary<TileDefinition, bool[]> _slopeShapes = [];

    /// <summary>A whole tile's pixels, every one set.</summary>
    private bool[] WholeTile => _wholeTile ??= [.. Enumerable.Repeat(true, TileSize * TileSize)];

    /// <summary>A whole tile's pixels, once asked for (<see cref="WholeTile"/>).</summary>
    private bool[]? _wholeTile;

    /// <summary>
    /// Which of the tile at a row and column's pixels are lit as rock as it is now (<see cref="SolidPixels"/>), a tile's
    /// size row by row; null for none. A solid tile, a slope or a block stops light where it stops the player (<see
    /// cref="BlockingShapeAt"/>), but the clear pixels of the picture it shows now that reach the open room through clear
    /// pixels are the open room's: the cave
    /// wall shows through them, and is lit as the wall beside it. The open room is the room's pixels beside the tile that
    /// stop no light, and a slope's own pixels past its line. A pedestal was drawn two pixels narrower than its tile
    /// each side; lit as rock whole, the wall there showed as a dark outline round it in the player's light (#4563);
    /// the half-tile slopes small platforms are built of showed dark squares about their rough rock so (#4574), and
    /// spikes that are blocks, about their points (#4575). Clear pixels shut
    /// within rock, the seams between its stones, are rock (#4558).
    /// </summary>
    /// <param name="row">The tile's row, which must lie within the room; the tiles beside it are read too.</param>
    /// <param name="column">The tile's column, which must lie within the room.</param>
    private bool[]? SolidShapeAt(int row, int column)
    {
        if (LitAsTheOpenWhole(row, column))
            return null;
        TileDefinition tile = _tiles[row][column];
        bool[]? blocking = BlockingShapeAt(row, column);
        string picture = PictureLitAt(row, column);
        if (blocking is null || picture.Length == 0 || (_blockAt[row][column] is null && tile.Kind is not (TileKind.Solid or TileKind.Slope)))
            return blocking;

        // Each pixel along each of its sides (top, right, bottom, left) whose pixel across the side stops no light.
        int size = TileSize;
        if (size * 4 > 64)
            throw new InvalidOperationException($"A tile {size} pixels across has more pixels along its sides than the open room's sides are kept in.");
        ulong open = 0;
        for (int side = 0; side < 4; side++)
        {
            (int down, int across) = side switch { 0 => (-1, 0), 1 => (0, 1), 2 => (1, 0), _ => (0, -1) };
            int besideRow = row + down, besideColumn = column + across;
            if (besideRow < 0 || besideRow >= _tiles.Length || besideColumn < 0 || besideColumn >= _tiles[besideRow].Length)
                continue;
            bool[]? beside = BlockingShapeAt(besideRow, besideColumn);
            for (int along = 0; along < size; along++)
            {
                int acrossAt = side switch { 0 => (size - 1) * size + along, 1 => along * size, 2 => along, _ => along * size + size - 1 };
                if (beside is null || !beside[acrossAt])
                    open |= 1UL << (side * size + along);
            }
        }

        return OpenToTheRoom(picture, blocking, open);
    }

    /// <summary>
    /// A tile's pixels lit as rock, its picture being <paramref name="picture"/>, the pixels of it that stop light
    /// <paramref name="blocking"/>, and the pixels along its sides against the open room <paramref name="open"/> (a bit
    /// each, side by side: top, right, bottom, left): all of <paramref name="blocking"/> but the clear pixels that reach
    /// the open, through those sides or from its own pixels that stop no light, through clear pixels. Worked out once for
    /// each picture, shape and sides.
    /// </summary>
    /// <param name="picture">The path of the picture, whose drawn pixels the open does not reach through.</param>
    /// <param name="blocking">The pixels that stop light, a tile's size row by row; the array itself is part of what the answer is kept by.</param>
    /// <param name="open">Which pixels along the sides have the open room beside them: the lowest bits the top's, from the left.</param>
    private bool[] OpenToTheRoom(string picture, bool[] blocking, ulong open)
    {
        if (_openToTheRoom.TryGetValue((picture, blocking, open), out bool[]? known))
            return known;
        int size = TileSize;
        bool[] drawn = DrawnPixels(picture);
        var reached = new bool[size * size];
        var reaching = new Stack<int>();
        for (int along = 0; along < size; along++)
        {
            if ((open & (1UL << along)) != 0)
                reaching.Push(along);
            if ((open & (1UL << (size + along))) != 0)
                reaching.Push(along * size + size - 1);
            if ((open & (1UL << (2 * size + along))) != 0)
                reaching.Push((size - 1) * size + along);
            if ((open & (1UL << (3 * size + along))) != 0)
                reaching.Push(along * size);
        }

        for (int at = 0; at < blocking.Length; at++)
        {
            if (!blocking[at])
                reaching.Push(at);
        }

        while (reaching.Count > 0)
        {
            int at = reaching.Pop();
            if (drawn[at] || reached[at])
                continue;
            reached[at] = true;
            int x = at % size, y = at / size;
            if (x > 0)
                reaching.Push(at - 1);
            if (x < size - 1)
                reaching.Push(at + 1);
            if (y > 0)
                reaching.Push(at - size);
            if (y < size - 1)
                reaching.Push(at + size);
        }

        var rock = new bool[size * size];
        for (int at = 0; at < rock.Length; at++)
            rock[at] = blocking[at] && !reached[at];
        return _openToTheRoom[(picture, blocking, open)] = rock;
    }

    /// <summary>Which of the tile at a row and column's pixels stop light going on past them as it is now (<see cref="BlockingPixels"/>), a tile's size row by row; null for none.</summary>
    /// <param name="row">The tile's row, which must lie within the room.</param>
    /// <param name="column">The tile's column, which must lie within the room.</param>
    private bool[]? BlockingShapeAt(int row, int column)
    {
        int size = TileSize;
        TileDefinition tile = _tiles[row][column];
        if (_blockAt[row][column] is { } block)
            return block.IsSolid && !LightPasses.Contains(PictureLitAt(row, column)) ? WholeTile : null;
        if (tile.Picture.Length > 0 && LightPasses.Contains(tile.Picture))
            return null;
        // A solid tile drawn as nothing that a scope reveals is a secret the room keeps, a ledge of nothing in the open
        // air: light passes it as the open, so nothing unseen throws a shadow or
        // takes a lit edge that gives it away (#4587). Every other solid tile drawn as nothing stops light (#4558).
        if (tile.Kind == TileKind.Solid && tile.Picture.Length == 0 && tile.SeenPicture is { Length: > 0 })
            return null;
        if (tile.Kind == TileKind.Solid)
            return WholeTile;
        if (tile.Kind != TileKind.Slope)
            return DrawnAsRock(tile) && tile.Picture.Length > 0 ? RockPixels(tile.Picture) : null;
        if (_slopeShapes.TryGetValue(tile, out bool[]? known))
            return known;

        // A slope stops light on its own side of its line, as it stops the player, and where its picture draws rock past
        // its line: a rough ledge's rock drawn past its line stops it, so the light follows the ledge's drawn outline
        // (#4334). A slope whose picture covers its open side whole draws the open there itself: there its line is the
        // edge. One that draws nothing stops light on its own side alone.
        if (tile.Picture.Length == 0)
        {
            var side = new bool[size * size];
            for (int at = 0; at < side.Length; at++)
                side[at] = SlopeStops(tile, column, row, new PixelRect(column * size + at % size, row * size + at / size, 1, 1), SlopeTreatment.Climb);
            return _slopeShapes[tile] = side;
        }

        bool[] drawn = DrawnPixels(tile.Picture), rock = RockPixels(tile.Picture);
        var onItsSide = new bool[size * size];
        bool coversOpen = true;
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                onItsSide[y * size + x] = SlopeStops(tile, column, row, new PixelRect(column * size + x, row * size + y, 1, 1), SlopeTreatment.Climb);
                coversOpen &= onItsSide[y * size + x] || drawn[y * size + x];
            }
        }

        var shape = new bool[size * size];
        for (int at = 0; at < shape.Length; at++)
            shape[at] = onItsSide[at] || (rock[at] && !coversOpen);
        return _slopeShapes[tile] = shape;
    }

    /// <summary>
    /// What the tile at a row and column draws on the open in front of the room's things, as light meets it (#4391): the
    /// part in front (<see cref="ContentLibrary.FrontOf"/>) of the picture shown now of an open tile, or of a block not
    /// solid now, that is not drawn as rock (<see cref="DrawnAsRock"/>) and that light does not fall through
    /// (<see cref="LitThrough"/>); nothing (empty) for any other, or where nothing of it lies in front. A rock's face
    /// against it takes no light, as a face against more rock takes none: the light behind it does not show through the
    /// pipe or the machine drawn there onto the rock (the owner's, 2026-12-03, as #4324 has it for a false wall). Light
    /// still passes it. What an open tile draws behind the room's things is the room's wall behind (a cave drawn with
    /// the room's tiles): a rock's face against it faces the open and takes light, as pillars standing in acid take the
    /// light of the lamps over it (#4399).
    /// </summary>
    /// <param name="row">The tile's row, which must lie within the room.</param>
    /// <param name="column">The tile's column, which must lie within the room.</param>
    /// <returns>The path of the part in front; empty for nothing.</returns>
    internal string CoverAt(int row, int column)
    {
        TileDefinition tile = _tiles[row][column];
        bool open = _blockAt[row][column] is { } block ? !block.IsSolid : tile.Kind != TileKind.Slope && !DrawnAsRock(tile) && !LitThrough.Contains(tile.Picture);
        if (!open)
            return "";
        string picture = PictureLitAt(row, column);
        ContentLibrary content = _content ?? throw new InvalidOperationException("The terrain has no content to read its tiles' pictures from.");
        return picture.Length == 0 ? "" : content.FrontOf(picture) ?? "";
    }

    /// <summary>Whether part of the picture on the tile at a row and column lies in front of the things standing in the room (<see cref="ContentLibrary.FrontOf"/>).</summary>
    /// <param name="row">The tile's row, which must lie within the room.</param>
    /// <param name="column">The tile's column, which must lie within the room.</param>
    internal bool HasFrontAt(int row, int column)
    {
        string picture = PictureLitAt(row, column);
        return picture.Length > 0 && (_content ?? throw new InvalidOperationException("The terrain has no content to read its tiles' pictures from.")).FrontOf(picture) is not null;
    }

    /// <summary>
    /// The rock's black outline against the open room, row by row (#4396): each solid pixel drawn black that touches,
    /// across, down or slantwise, an open pixel nothing is drawn on. Tiles may edge their rock in black, the
    /// black behind its rooms: there the outline is the room's dark. Where light shows in the air, the outline is the
    /// open's, its glow over it as over the air beside it, and no black line stands between the rock and the lit air.
    /// Each tile's black pixels are found first, one tile after another, as they are kept for the layout; then the rows
    /// of tiles are worked out side by side, each writing only its own pixels: one after another, the outline of the
    /// room 1,792 pixels square was 120 ms of the update it came in on, on the desktop (#4584).
    /// </summary>
    /// <param name="solid">The room's pixels lit as rock, row by row (<see cref="SolidPixels"/>).</param>
    /// <param name="covered">The room's open pixels drawn on, row by row (<see cref="CoveredPixels"/>).</param>
    internal bool[] OutlinePixels(bool[] solid, bool[] covered)
    {
        ArgumentNullException.ThrowIfNull(solid);
        ArgumentNullException.ThrowIfNull(covered);
        var outline = new bool[WidthInPixels * HeightInPixels];
        bool[]?[][] black = [.. _tiles.Select((tiles, row) => tiles.Select((_, column) => BlackPixelsAt(row, column)).ToArray())];
        System.Threading.Tasks.Parallel.For(0, _tiles.Length, row =>
        {
            for (int column = 0; column < _tiles[row].Length; column++)
                WriteOutline(row, column, black[row][column], solid, covered, outline);
        });
        return outline;
    }

    /// <summary>
    /// Writes the outline pixels of the tile at a row and column (<see cref="OutlinePixels"/>) into
    /// <paramref name="outline"/>, the room's, row by row, from the room's <paramref name="solid"/> and
    /// <paramref name="covered"/> pixels: a tile's outline reads the pixels about its own, so it changes as its own pixels
    /// or its neighbours' do (#4439).
    /// </summary>
    /// <param name="row">The tile's row, which must lie within the room.</param>
    /// <param name="column">The tile's column, which must lie within the room.</param>
    /// <param name="solid">The room's pixels lit as rock (<see cref="SolidPixels"/>), brought up to date first.</param>
    /// <param name="covered">The room's open pixels drawn on (<see cref="CoveredPixels"/>), brought up to date first.</param>
    /// <param name="outline">The room's outline, of which only the tile's own pixels are written.</param>
    internal void WriteOutlinePixels(int row, int column, bool[] solid, bool[] covered, bool[] outline)
    {
        ArgumentNullException.ThrowIfNull(solid);
        ArgumentNullException.ThrowIfNull(covered);
        ArgumentNullException.ThrowIfNull(outline);
        WriteOutline(row, column, BlackPixelsAt(row, column), solid, covered, outline);
    }

    /// <summary>The black drawn pixels of the picture the tile at a row and column shows now (<see cref="BlackPixels"/>), or null where it shows none.</summary>
    /// <param name="row">The tile's row, which must lie within the room.</param>
    /// <param name="column">The tile's column, which must lie within the room.</param>
    private bool[]? BlackPixelsAt(int row, int column) => PictureLitAt(row, column) is { Length: > 0 } picture ? BlackPixels(picture) : null;

    /// <summary>
    /// Writes the outline pixels of the tile at a row and column, its picture's black pixels being <paramref name="black"/>
    /// (null for none), into <paramref name="outline"/> (<see cref="WriteOutlinePixels"/>). Writes only the tile's own
    /// pixels and reads nothing of the terrain, so tiles may be worked out side by side.
    /// </summary>
    /// <param name="row">The row of tiles whose part of the room's pixels is written.</param>
    /// <param name="column">The column of tiles whose part of the room's pixels is written.</param>
    /// <param name="black">Its picture's black pixels, a tile's size row by row; null for one that shows no picture.</param>
    /// <param name="solid">The room's pixels lit as rock, row by row.</param>
    /// <param name="covered">The room's open pixels drawn on, row by row, which make no outline of the rock beside them.</param>
    /// <param name="outline">The room's outline, of which only the tile's own pixels are written.</param>
    private void WriteOutline(int row, int column, bool[]? black, bool[] solid, bool[] covered, bool[] outline)
    {
        int size = TileSize, width = WidthInPixels, height = HeightInPixels;
        for (int y = 0; y < size; y++)
            Array.Clear(outline, (row * size + y) * width + column * size, size);
        if (black is null)
            return;
        for (int y = 0; y < size; y++)
        {
            int top = row * size + y;
            for (int x = 0; x < size; x++)
            {
                int left = column * size + x, at = top * width + left;
                if (!black[y * size + x] || !solid[at])
                    continue;
                for (int down = Math.Max(0, top - 1); down <= Math.Min(height - 1, top + 1) && !outline[at]; down++)
                {
                    for (int across = Math.Max(0, left - 1); across <= Math.Min(width - 1, left + 1); across++)
                    {
                        int beside = down * width + across;
                        if (!solid[beside] && !covered[beside])
                        {
                            outline[at] = true;
                            break;
                        }
                    }
                }
            }
        }
    }

    /// <summary>Each tile picture's black drawn pixels, row by row, worked out once.</summary>
    private readonly Dictionary<string, bool[]> _blackPixels = new(StringComparer.Ordinal);

    /// <summary>A tile picture's drawn pixels that are black, row by row: the black of the dark behind the
    /// rooms.</summary>
    /// <param name="picture">The path of a tile's picture, which the answer is kept by.</param>
    private bool[] BlackPixels(string picture)
    {
        if (_blackPixels.TryGetValue(picture, out bool[]? known))
            return known;
        byte[] colours = TileColours(picture);
        var black = new bool[TileSize * TileSize];
        for (int at = 0; at < black.Length; at++)
        {
            int i = at * 4;
            black[at] = colours[i + 3] >= DrawnAlpha && colours[i] == 0 && colours[i + 1] == 0 && colours[i + 2] == 0;
        }

        return _blackPixels[picture] = black;
    }

    /// <summary>The room's open pixels drawn on, row by row (<see cref="CoverAt"/>): where each such tile's picture is drawn.</summary>
    internal bool[] CoveredPixels()
    {
        var covered = new bool[WidthInPixels * HeightInPixels];
        for (int row = 0; row < _tiles.Length; row++)
        {
            for (int column = 0; column < _tiles[row].Length; column++)
                WriteCoveredPixels(row, column, covered);
        }

        return covered;
    }

    /// <summary>Writes the covered pixels of the tile at a row and column (<see cref="CoveredPixels"/>) into <paramref name="covered"/>, the room's, row by row.</summary>
    /// <param name="row">The tile's row, which must lie within the room.</param>
    /// <param name="column">The tile's column, which must lie within the room.</param>
    /// <param name="covered">The room's pixels, of which only the tile's own are written, set or cleared.</param>
    internal void WriteCoveredPixels(int row, int column, bool[] covered)
    {
        ArgumentNullException.ThrowIfNull(covered);
        string picture = CoverAt(row, column);
        bool[]? shape = picture.Length == 0 ? null : DrawnPixels(picture);
        int size = TileSize, width = WidthInPixels;
        for (int y = 0; y < size; y++)
        {
            int at = (row * size + y) * width + column * size;
            if (shape is null)
                Array.Clear(covered, at, size);
            else
                shape.AsSpan(y * size, size).CopyTo(covered.AsSpan(at, size));
        }
    }

    /// <summary>Each tile picture's drawn pixels, row by row, worked out once: those not clear.</summary>
    private readonly Dictionary<string, bool[]> _drawnPixels = [];

    /// <summary>Each tile picture's pixels that draw rock, row by row, worked out once (<see cref="RockPixels"/>).</summary>
    private readonly Dictionary<string, bool[]> _rockPixels = [];

    /// <summary>
    /// Which of a tile picture's pixels draw rock, as light meets them, row by row: those drawn, less what the room's
    /// pictures tell is its wall where rock is told by them (<see cref="RockByPictures.RockOf"/>).
    /// </summary>
    /// <param name="picture">The path of a tile's picture, which the answer is kept by until another layout is loaded.</param>
    private bool[] RockPixels(string picture)
    {
        if (_rockPixels.TryGetValue(picture, out bool[]? known))
            return known;
        bool[] drawn = DrawnPixels(picture);
        return _rockPixels[picture] = _byPictures is { } told ? told.RockOf(picture, drawn) : drawn;
    }

    /// <summary>The least clearness, of 255, of a pixel that is drawn: at least half opaque.</summary>
    internal const byte DrawnAlpha = 128;

    /// <summary>Which of a tile picture's pixels are drawn, those at least half opaque, row by row.</summary>
    /// <param name="picture">The path of a tile's picture, or of its part in front, which the answer is kept by.</param>
    private bool[] DrawnPixels(string picture)
    {
        if (_drawnPixels.TryGetValue(picture, out bool[]? known))
            return known;
        byte[] colours = TileColours(picture);
        var drawn = new bool[TileSize * TileSize];
        for (int at = 0; at < drawn.Length; at++)
            drawn[at] = colours[at * 4 + 3] >= DrawnAlpha;
        return _drawnPixels[picture] = drawn;
    }

    /// <summary>Each tile picture's pixels, four bytes each, read once.</summary>
    private readonly Dictionary<string, byte[]> _tileColours = new(StringComparer.Ordinal);

    /// <summary>
    /// A tile picture's pixels, a tile's size, row by row, four bytes each: red, green, blue and clearness, as the tiles'
    /// pictures are kept (<see cref="ContentLibrary.TileSurfaces"/>). Read through a texture, a pixel at a time, they were
    /// most of a room's set-up (#4439).
    /// </summary>
    /// <param name="picture">The path of a tile's picture, or of its part in front, which its pixels are kept by.</param>
    /// <exception cref="InvalidOperationException">The picture is not a tile's size.</exception>
    private byte[] TileColours(string picture)
    {
        if (_tileColours.TryGetValue(picture, out byte[]? known))
            return known;
        ContentLibrary content = _content ?? throw new InvalidOperationException("The terrain has no content to read its tiles' pictures from.");
        Image image = content.TileSurfaces(picture).Picture;
        int size = TileSize;
        if (image.GetWidth() != size || image.GetHeight() != size)
            throw new InvalidOperationException($"The tile picture \"{picture}\" is {image.GetWidth()} by {image.GetHeight()}, not a tile's {size}.");
        return _tileColours[picture] = image.GetData();
    }

    /// <summary>
    /// Whether the tile at a row and column casts a shadow: whether any of its pixels stop light as it is now
    /// (<see cref="SolidShapeAt"/>), the one rule of what is rock as light meets it. A tile drawn as rock
    /// (<see cref="DrawnAsRock"/>), a slope or partial block by its rock, a block solid now and drawn. Its part drawn in
    /// front is lit as rock, by every light, the player's too, so its edge catches the light: a slope, told rock by its
    /// shape for the shadows but not here, had its part in front lit about its picture's outline alone, which its
    /// picture's cave wall beside the rock hides, and kept from the player's light with the door frames, so no slope or
    /// partial block in front showed a lit edge (#4520).
    /// </summary>
    /// <param name="row">The tile's row, which must lie within the room.</param>
    /// <param name="column">The tile's column, which must lie within the room.</param>
    internal bool CastsShadow(int row, int column) => !LitAsTheOpenWhole(row, column) && BlockingShapeAt(row, column) is not null;

    /// <summary>
    /// Whether a solid tile is lit as the open room, all of it, and casts no shadow: one that light passes through, one
    /// not drawn as the room's rock (<see cref="DrawnAsRock"/>), or an unseen wall a patch has raised over the open
    /// (<see cref="IsUnseenWall"/>). Whether any other tile casts is whether it stops light at all: which of its pixels
    /// are lit as rock (<see cref="SolidShapeAt"/>) reads the tiles beside it, but never whether it has any.
    /// </summary>
    /// <param name="row">The tile's row, which must lie within the room.</param>
    /// <param name="column">The tile's column, which must lie within the room.</param>
    private bool LitAsTheOpenWhole(int row, int column)
    {
        TileDefinition tile = _tiles[row][column];
        return _blockAt[row][column] is null && tile.Kind == TileKind.Solid
            && (LitThrough.Contains(tile.Picture) || !DrawnAsRock(tile) || _openMadeSolid.Contains((row, column)));
    }

    /// <summary>
    /// Whether the tile at a row and column is an unseen wall: a solid tile a patch has raised over an open one, drawn as
    /// the open still, that holds the player in for a while where nothing is drawn: walls that hold them in a boss's
    /// room while it has hold of them, showing what the open showed there (#4616), or that hold them back while a
    /// beaten boss rises again, showing the cave wall behind (#4398); a way shut behind them; a boss's door held. It is
    /// lit as the open, casts no shadow, and stops no light going on past it
    /// (<see cref="BlockingPixels"/>, #5340). A solid tile of the layout itself drawn as the open (a wall built of the
    /// cave wall's pictures) is lit as the open but stops light going on past it, as anything
    /// that stops the player does.
    /// </summary>
    /// <param name="row">The tile's row, which must lie within the room.</param>
    /// <param name="column">The tile's column, which must lie within the room.</param>
    private bool IsUnseenWall(int row, int column) =>
        _blockAt[row][column] is null && _tiles[row][column].Kind == TileKind.Solid && _openMadeSolid.Contains((row, column));

    /// <summary>What the room's pictures tell of its rock, where rock is told by them (<see cref="RockToldBy"/>); nothing where it is told by the tiles' kinds.</summary>
    private RockByPictures? _byPictures;

    /// <summary>The pictures the layout shows on something solid, its patches' with them (<see cref="SolidPictures"/>).</summary>
    private HashSet<string> _solidPictures = [];

    /// <summary>
    /// Whether a tile is drawn as rock, as light meets it. A tile whose picture the room says outright is rock
    /// (<see cref="Rock"/>) is, and one whose picture it says is not (<see cref="NotRock"/>) is not. Otherwise, where rock
    /// is told by the tiles' kinds, a solid tile is and an open one is not; and where it is told by the room's pictures:
    /// a solid or open tile showing a picture of rock (one the room
    /// shows mostly on its solid tiles), as a false wall the player passes through, or a solid tile showing nothing. Light
    /// follows what is drawn (#4324): a wall drawn whole takes light as rock, and the rock beside it shows no lit edge
    /// that gives its secret away. A solid tile showing the open's picture (one the room shows mostly on its open
    /// tiles), a hidden wall drawn as the cave wall behind (one that holds the player back until a boss lies dead),
    /// takes light as the cave wall beside it does and casts no shadow (#4398). A room with no
    /// picture of rock at all, every tile showing one plain picture and the room drawn by its floor and backdrop, tells
    /// its rock by its solid tiles alone. An open tile whose picture the room says is not rock there
    /// (<see cref="NotRockWhenOpen"/>) is not drawn as rock.
    /// </summary>
    private bool DrawnAsRock(TileDefinition tile)
    {
        if (tile.Kind is not (TileKind.Solid or TileKind.Empty))
            return false;
        // What the room says outright wins over what is told.
        if (Rock.Contains(tile.Picture))
            return true;
        if (NotRock.Contains(tile.Picture))
            return false;
        if (_byPictures is not { } told)
            return tile.Kind == TileKind.Solid;
        return !(tile.Kind == TileKind.Empty && NotRockWhenOpen.Contains(tile.Picture))
            && (tile.Picture.Length > 0
                ? told.Shows(tile.Picture) || (tile.Kind == TileKind.Solid && !told.Any)
                : tile.Kind == TileKind.Solid);
    }
}
