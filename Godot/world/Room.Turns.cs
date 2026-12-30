using Engine.Actors;
using Engine.Collision;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Mods;
using Engine.Shared;
using Engine.Ui;
using Godot;

namespace Engine.World;

public partial class Room
{
    /// <summary>
    /// Who takes a turn in the enemies' pass, in the order they joined: the enemies, and the objects that act with
    /// them. One that joins in another's stead takes its turn where that one did (<see cref="GiveTurnOf"/>).
    /// </summary>
    private readonly List<IRoomEntity> _enemyPass = [];

    /// <summary>Where each of those in the enemies' pass stands in it, and where each still to join in another's stead will.</summary>
    private readonly Dictionary<IRoomEntity, long> _turnRanks = new(ReferenceEqualityComparer.Instance);

    /// <summary>The rank the next to join the enemies' pass in nothing's stead is given; it only grows.</summary>
    private long _nextTurnRank;

    /// <summary>
    /// Has <paramref name="successor"/>, when it joins the room, take its turns where <paramref name="of"/> takes
    /// them now, and not after everything that joined meanwhile: as what comes back in the place of an enemy
    /// destroyed does, which keeps that enemy's own turn.
    /// </summary>
    /// <param name="of">What is in the enemies' pass now; where it is not, nothing is done.</param>
    /// <param name="successor">What is to join in its stead, not yet in the room.</param>
    public void GiveTurnOf(IRoomEntity of, IRoomEntity successor)
    {
        ArgumentNullException.ThrowIfNull(of);
        ArgumentNullException.ThrowIfNull(successor);
        if (_turnRanks.TryGetValue(of, out long rank))
            _turnRanks[successor] = rank;
    }

    /// <summary>Puts something into the enemies' pass: where the one it succeeds stood, or last.</summary>
    /// <param name="entity">An enemy, or an object that acts with the enemies, joining the room.</param>
    private void JoinEnemyPass(IRoomEntity entity)
    {
        if (!_turnRanks.TryGetValue(entity, out long rank))
        {
            _turnRanks[entity] = _nextTurnRank++;
            _enemyPass.Add(entity);
            return;
        }

        int before = _enemyPass.FindIndex(other => _turnRanks[other] > rank);
        _enemyPass.Insert(before < 0 ? _enemyPass.Count : before, entity);
    }

    /// <summary>Takes something out of the enemies' pass.</summary>
    /// <param name="entity">What is leaving the room; an object that never was in the pass is passed over.</param>
    private void LeaveEnemyPass(IRoomEntity entity)
    {
        if (_enemyPass.Remove(entity))
            _turnRanks.Remove(entity);
    }

    /// <summary>
    /// The enemies that take a turn on the update being played. It is settled once, as the update opens and before
    /// the player's input, from where each enemy stands, whether it is frozen and where the view lies then: an enemy
    /// that something moves across the edge of the view's
    /// reach later in the update is not asked again until the next.
    /// </summary>
    private readonly HashSet<Enemy> _takingTurns = [];

    /// <summary>
    /// The objects that take their turn only in view (<see cref="RoomObject.TurnsOnlyInView"/>) and lie within the
    /// window on the update being played, settled with the enemies.
    /// </summary>
    private readonly HashSet<RoomObject> _objectsInView = [];

    /// <summary>Settles which enemies, and which objects that take their turn only in view, take a turn on this update.</summary>
    private void SettleWhoTakesTurns()
    {
        _takingTurns.Clear();
        foreach (Enemy enemy in _enemies)
        {
            if (IsActive(enemy))
                _takingTurns.Add(enemy);
        }

        _objectsInView.Clear();
        foreach (RoomObject roomObject in _objects)
        {
            if (roomObject.TurnsOnlyInView && IsWithinTurnReach(roomObject.Position, roomObject.TurnHalfWidth))
                _objectsInView.Add(roomObject);
        }
    }

    /// <summary>
    /// Whether the terrain leaves a clear line from one place to another: no pixel of the straight line between them,
    /// its two ends among them, lies in solid terrain. Sloped ground is solid only where its shape is. Solids that are
    /// no part of the room do not count.
    /// </summary>
    public bool HasClearLine(PixelPosition from, PixelPosition to)
    {
        ITerrainShape terrain = Collision.Terrain;
        int x = from.X.Whole, y = from.Y.Whole, endX = to.X.Whole, endY = to.Y.Whole;
        int across = Math.Abs(endX - x), down = -Math.Abs(endY - y);
        int stepX = x < endX ? 1 : -1, stepY = y < endY ? 1 : -1;
        int error = across + down;
        while (true)
        {
            if (terrain.IsSolidIn(new PixelRect(x, y, 1, 1), SlopeTreatment.Climb))
                return false;
            if (x == endX && y == endY)
                return true;
            int twice = 2 * error;
            if (twice >= down)
            {
                error += down;
                x += stepX;
            }

            if (twice <= across)
            {
                error += across;
                y += stepY;
            }
        }
    }

    /// <summary>
    /// Whether the point lies in view (<see cref="GameSession.ThingsView"/>), the view widened by
    /// <paramref name="margin"/> pixels on every side. The edges count as within, the right and the bottom too.
    /// </summary>
    public bool IsInView(int x, int y, int margin = 0)
    {
        PixelRect view = Session.ThingsView;
        return x >= view.Left - margin && x <= view.Right + margin && y >= view.Top - margin && y <= view.Bottom + margin;
    }

    /// <summary>Whether <paramref name="place"/> lies in view, the view widened by <paramref name="margin"/> pixels on every side.</summary>
    public bool IsInView(PixelPosition place, int margin = 0) => IsInView(place.X.Whole, place.Y.Whole, margin);

    /// <summary>
    /// Whether any of <paramref name="rect"/> lies in view, the view widened by <paramref name="margin"/> pixels on
    /// every side. One that only touches the view's edge counts as within.
    /// </summary>
    public bool IsInView(PixelRect rect, int margin = 0)
    {
        PixelRect view = Session.ThingsView;
        return rect.Right >= view.Left - margin && rect.Left <= view.Right + margin && rect.Bottom >= view.Top - margin && rect.Top <= view.Bottom + margin;
    }

    /// <summary>
    /// Whether an enemy takes its turn this update: one that is always active or frozen does, and otherwise one whose
    /// middle lies within the view of play (<see cref="GameSession.PlayView"/>) widened as the game's definition says, and to either side by the enemy's own
    /// half-width besides. The edges count as within.
    /// </summary>
    /// <param name="enemy">An enemy of the room's, as it stands now.</param>
    private bool IsActive(Enemy enemy) => enemy.AlwaysActive || enemy.IsFrozen || IsWithinTurnReach(enemy);

    /// <summary>
    /// Whether an enemy's middle lies within the window in which enemies take their turns: the view widened as the
    /// game's definition says, and to either side by the enemy's own half-width besides. The edges count as within.
    /// </summary>
    /// <param name="enemy">An enemy of the room's, as it stands now.</param>
    internal bool IsWithinTurnReach(Enemy enemy) => IsWithinTurnReach(enemy.Position, enemy.BodyHalfWidth);

    /// <summary>
    /// Whether <paramref name="place"/> lies within the window in which enemies take their turns, widened to either
    /// side by <paramref name="halfWidth"/>. The edges count as within.
    /// </summary>
    /// <param name="place">A place in the room, of which only the whole pixels count.</param>
    /// <param name="halfWidth">How many pixels further to either side the window reaches for what stands there.</param>
    private bool IsWithinTurnReach(PixelPosition place, int halfWidth)
    {
        PixelRect view = Session.PlayView;
        GameDefinition game = Session.Definition;
        int across = halfWidth + game.EnemyTurnMarginAcross;
        int x = place.X.Whole, y = place.Y.Whole;
        return x >= view.Left - across && x <= view.Left + view.Width + across &&
            y >= view.Top - game.EnemyTurnMarginAbove && y <= view.Top + view.Height + game.EnemyTurnMarginBelow;
    }
}
