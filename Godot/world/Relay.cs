using Godot;

namespace Engine.World;

/// <summary>
/// Something placed in a room that turns one word into what the room does about it. Things that only know that
/// something has happened to them (a door that has been come in by, an escape that has begun) tell a relay a word,
/// and its rules say what follows: which patch of terrain is put in place or taken away, where the room's liquid
/// goes, which facts are recorded, where the player is kept in the view, which things beside it are shown, hidden or told (<see cref="RelayRule"/>). All of it is done
/// as the word is heard. It holds no behaviour of its own, and a word none of its rules is for is a mistake.
/// </summary>
public partial class Relay : Node, ITriggerTarget, IPlaced
{
    /// <summary>What it does on hearing each word.</summary>
    [Export]
    public Godot.Collections.Array<RelayRule> Rules { get; set; } = [];

    /// <inheritdoc/>
    [Export]
    public Condition? PresentWhen { get; set; }

    /// <inheritdoc/>
    public void Triggered(string what)
    {
        Room room = FindRoom();
        bool heard = false;
        foreach (RelayRule rule in Rules)
        {
            if (rule.Hears != what)
                continue;
            heard = true;
            if (rule.OnlyIfPatchApplied.Length > 0 && !room.Terrain.IsPatchApplied(rule.OnlyIfPatchApplied))
                continue;
            if (rule.UnlessPatchApplied.Any(room.Terrain.IsPatchApplied))
                continue;
            if (rule.AppliesPatch.Length > 0)
                room.Terrain.ApplyPatch(rule.AppliesPatch);
            if (rule.RevertsPatch.Length > 0)
                room.Terrain.RevertPatch(rule.RevertsPatch);
            if (rule.PlaysRevertOf.Length > 0 && room.Terrain.IsPatchApplied(rule.PlaysRevertOf))
                room.Play(PatchSequence.Reverting(rule.PlaysRevertOf));
            if (rule.PlaysPatch.Length > 0)
                room.Play(PatchSequence.Applying(rule.PlaysPatch));
            if (rule.PlaysChange.Length > 0)
                room.Play(PatchSequence.From(room.Content.Data<Engine.Values.PatchSequenceData>(rule.PlaysChange)));
            if (rule.MovesLiquid)
                room.Liquid?.HeadFor(rule.LiquidHeight, Engine.Shared.Pixels.FromNumber(rule.LiquidSpeed), rule.LiquidDelay);
            if (rule.StillsLiquid)
                room.Liquid?.Still();
            foreach (string fact in rule.Records)
                room.Progress.Record(fact);
            if (rule.KeepsPlayerInView)
                room.KeepPlayerInViewAt(rule.PlayerInView.X, rule.PlayerInView.Y);
            if (rule.GivesViewBack)
                room.KeepPlayerInViewAt(room.PlayerInView.X, room.PlayerInView.Y);
            if (rule.RecoloursAs.Length > 0)
                room.Recolour(rule.RecoloursAs, rule.RecolourSteps.Length > 0 ? StepsOf(room, rule.RecolourSteps)[rule.RecolourStep] : Engine.Ui.ColourChange.None);
            if (rule.MovesViewLeftEdge)
                room.Camera.MoveLeftEdgeTo(rule.ViewLeftEdge);
            if (rule.TellsLiquid.Length > 0)
                room.Liquid?.Triggered(rule.TellsLiquid);
            if (rule.PutsLiquidLow && room.Liquid is { } liquid)
                liquid.PutAt(liquid.LowSurface);
            foreach (NodePath path in rule.Shows)
                Drawn(path).Visible = true;
            foreach (NodePath path in rule.Hides)
                Drawn(path).Visible = false;
            foreach (NodePath path in rule.TellsIfThere)
            {
                if (GetNodeOrNull(path) is { } there)
                {
                    (there as ITriggerTarget ?? throw new InvalidOperationException($"The relay \"{Name}\" is to tell \"{path}\" to \"{rule.TellsIfThereWord}\", but that is nothing that can be told."))
                        .Triggered(rule.TellsIfThereWord);
                }
            }
        }

        if (!heard)
            throw new ArgumentException($"The relay \"{Name}\" has no rule for the word \"{what}\".", nameof(what));
    }

    /// <summary>The thing at <paramref name="path"/> beside it, which must be something drawn.</summary>
    private CanvasItem Drawn(NodePath path) => GetNode(path) as CanvasItem
        ?? throw new InvalidOperationException($"The relay \"{Name}\" is to show or hide \"{path}\", which is nothing that is drawn.");

    /// <summary>The steps of colours it has shown one of, by their data file, each read once.</summary>
    private readonly Dictionary<string, Engine.Ui.ColourChange[]> _steps = [];

    /// <summary>The changes of colour a data file's steps write, in the file's order.</summary>
    private Engine.Ui.ColourChange[] StepsOf(Room room, string file)
    {
        if (!_steps.TryGetValue(file, out Engine.Ui.ColourChange[]? steps))
            _steps[file] = steps = [.. room.Content.Data<Engine.Values.ColourStepsData>(file).Steps.Select(static step => Engine.Ui.ColourChange.From(step.Colours))];
        return steps;
    }

    /// <summary>The room it is placed in: the nearest above it in the scene.</summary>
    /// <exception cref="InvalidOperationException">It is in no room.</exception>
    private Room FindRoom()
    {
        for (Node? node = GetParent(); node is not null; node = node.GetParent())
        {
            if (node is Room room)
                return room;
        }

        throw new InvalidOperationException($"The relay \"{Name}\" is not in a room.");
    }
}
