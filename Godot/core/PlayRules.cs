using Engine.Shared;

namespace Engine.Core;

/// <summary>
/// The small rules of play that could go another way than the plain one, which a game's definition gives
/// (<see cref="GameDefinition.PlayRules"/>). Each is the plain way unless the game says otherwise: every shot that
/// meets an enemy lands, a wait of none is no wait, a surface begins on its line.
/// </summary>
public sealed record PlayRules
{
    /// <summary>The plain rules.</summary>
    public static PlayRules Plain { get; } = new();

    /// <summary>
    /// Whether an enemy answers one of the player's shots on a turn, by ignoring it too: the shots after the first
    /// that meets it are not tried against it then. Plainly every shot that meets it is.
    /// </summary>
    public bool EnemyAnswersOneShotATurn { get; init; }

    /// <summary>
    /// Whether the screen that decides the view's way is taken half a screen in from the view's corner, whatever the
    /// view's size (<see cref="World.Camera"/>). Plainly it is the one under the middle of the view's edge.
    /// </summary>
    public bool ViewChecksScreensHalfAScreenIn { get; init; }

    /// <summary>
    /// Whether a view drifting out of a closed screen, counted back to before the room's start, goes to the screen's
    /// far boundary at once. Plainly it is counted from the room's start.
    /// </summary>
    public bool ViewBelowNothingIsPastEveryBoundary { get; init; }

    /// <summary>
    /// Whether an enemy takes no hit and makes no touch on the first turn it ever takes. Plainly it does from its first.
    /// </summary>
    public bool EnemyTakesNoHitsOnFirstTurn { get; init; }

    /// <summary>
    /// Whether a barrier takes only the last hit that came to it before its hits are taken, a refused one too.
    /// Plainly it takes the damage of every one.
    /// </summary>
    public bool BarrierTakesOnlyLastHit { get; init; }

    /// <summary>
    /// Whether a shot tried against the terrain where it was launched, before it has moved, is tried as one going
    /// right and down whichever way it will go, but for one launched straight left. Plainly it is tried the way it goes.
    /// </summary>
    public bool ShotAtLaunchTriedGoingRightAndDown { get; init; }

    /// <summary>
    /// How many updates a liquid told to rise or fall after a wait of no updates waits. Plainly none: a wait of none
    /// is no wait.
    /// </summary>
    public int LiquidWaitOfNone { get; init; }

    /// <summary>
    /// How far down its line a liquid's surface begins, so that a tide or a slow rise or fall crosses onto the next
    /// line sooner one way and later the other. Plainly nothing: it begins on its line.
    /// </summary>
    public Pixels LiquidBeginsBelowItsLine { get; init; }

    /// <summary>
    /// The sine a liquid's tide goes by: of an angle in 256ths of a turn, in 256ths, -256 through 256. Plainly the sine
    /// to the nearest part (<see cref="Turns.Sine"/>); a game matching an older machine's sines gives its own.
    /// </summary>
    public Func<int, int> LiquidTideSine { get; init; } = Turns.Sine;

    /// <summary>
    /// Whether a slope takes its share of a move across it counted in 256ths of a pixel, what is finer dropped before
    /// the share is taken. Plainly it takes its share of the whole distance.
    /// </summary>
    public bool SlopeSharesCountedIn256ths { get; init; }

    /// <summary>
    /// Whether an enemy that shows no picture leaves standing, as it takes its turn to touch, the safety a hurt left a
    /// player whose body is an attack. Plainly any enemy's turn to touch ends it.
    /// </summary>
    public bool UnseenEnemyLeavesSafety { get; init; }

    /// <summary>
    /// Whether a barrier that takes its turns with the enemies, having opened, leaves its solid part standing out the
    /// update, taken away as its next turn begins. Plainly it stops standing in the way at once.
    /// </summary>
    public bool BarrierAmongEnemiesStandsOutItsUpdate { get; init; }

    /// <summary>
    /// Whether a drop is rolled by a number drawn from nothing through what the chances are out of, nothing drawn
    /// again, which may take several draws. Plainly one number is drawn, from one through what they are out of.
    /// </summary>
    public bool DropRollOfNoneDrawnAgain { get; init; }

    /// <summary>
    /// Whether a shake kept going (<see cref="World.Earthquake.Sustain"/>) runs in rounds of twice the length asked,
    /// which must then be a power of two. Plainly it is left with the longer of what it had and what is asked.
    /// </summary>
    public bool ShakeSustainedInRounds { get; init; }
}
