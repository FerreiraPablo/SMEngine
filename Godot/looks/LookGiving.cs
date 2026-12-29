namespace Engine.Looks;

/// <summary>What a function of the game's own does in a call of it (<see cref="LookFunction.Of"/>).</summary>
/// <param name="call">What it is called for, and the way to the next giver down.</param>
public delegate void LookGiving(in LookCall call);
