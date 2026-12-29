using Engine.Actors.Components;
using Engine.Shared;

namespace Engine.Core;

/// <summary>How a countdown over play runs (<see cref="PlayCountdown"/>): where its readout waits and settles, how long it waits, and how fast it counts.</summary>
/// <param name="Centre">Where its readout is while it waits in the middle of the screen, in screen pixels.</param>
/// <param name="Settled">Where its readout settles, in screen pixels: right of and above the middle, or where the middle is.</param>
/// <param name="InitialDelay">How many updates it shows before it counts.</param>
/// <param name="CentreCounting">How many updates it then counts in the middle before it moves.</param>
/// <param name="RightwardSpeed">How far right its readout slides each update on its way to where it settles.</param>
/// <param name="UpwardSpeed">How far up its readout slides each update on its way there.</param>
/// <param name="Cadence">How many hundredths of a second each update takes off, taken in turn by the game's count of updates and round again; at least one.</param>
public sealed record CountdownRun(
    (int X, int Y) Centre, (int X, int Y) Settled, int InitialDelay, int CentreCounting, Pixels RightwardSpeed, Pixels UpwardSpeed, IReadOnlyList<int> Cadence);
