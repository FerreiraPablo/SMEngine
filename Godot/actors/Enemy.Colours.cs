using Engine.Actors.Components;
using Engine.Collision;
using Engine.Content;
using Engine.Core;
using Engine.Mods;
using Engine.Shared;
using Engine.World;
using Godot;

namespace Engine.Actors;

public abstract partial class Enemy
{
    /// <summary>
    /// Shows the enemy as it is: frozen, flashing from a hurt, or neither. A look its data gives colours for is its
    /// own pictures in those colours; one it gives none for is a tint of its picture.
    /// </summary>
    protected virtual void ShowLook()
    {
        if (Visual is null)
            return;
        // The hurt flash is asked first, on its own turns, over the enemy's own look: a frozen enemy shows its frozen
        // look only while the flash does not.
        bool flashes = ShowsHurtFlash, frozen = !flashes && ShowsFrozenLook;
        Visual.Tint(flashes && _hurtColours is null ? HurtTint : frozen && _frozenColours is null ? FrozenTint : Colors.White);
        ShowColours(_frozenColours, frozen, FrozenColours, _frozenShownOn);
        ShowColours(_hurtColours, flashes, HurtFlashColours, _flashShownOn);
    }

    /// <summary>
    /// Shows a look's colours on each of the enemy's visuals while the look shows, and takes them back when it does
    /// not: one drawn in parts takes the look whole. A change is worked out for a visual by the pictures it shows, so
    /// one that shows none yet is left until it does, and one that has the look is shown it again each update, since
    /// it may have taken up another set of its pictures.
    /// </summary>
    /// <param name="colours">The look's colours, as the enemy's data gives them; null for a look shown as a tint.</param>
    /// <param name="shows">Whether the look shows on this update.</param>
    /// <param name="name">The name the look's colours are shown under.</param>
    /// <param name="shownOn">The visuals the look's colours are showing on now.</param>
    protected virtual void ShowColours(Ui.ColourChange? colours, bool shows, string name, HashSet<ActorVisual> shownOn)
    {
        if (colours is null || (!shows && shownOn.Count == 0))
            return;
        foreach (ActorVisual visual in Visuals)
        {
            if (visual.Picture.Length == 0 || (!shows && !shownOn.Contains(visual)))
                continue;
            (shows ? colours : Ui.ColourChange.None).ShowOn(visual, name);
            if (shows)
                shownOn.Add(visual);
            else
                shownOn.Remove(visual);
        }
    }

    /// <summary>The name its hurt flash's colours are shown under.</summary>
    private const string HurtFlashColours = "HurtFlash";

    /// <summary>The name its frozen look's colours are shown under.</summary>
    private const string FrozenColours = "Frozen";

    /// <summary>
    /// The colours its pictures are shown in while it shows frozen, as its data gives them ("frozen_colours"); null
    /// for one whose data gives none, which is tinted instead.
    /// </summary>
    private Ui.ColourChange? _frozenColours;

    /// <summary>The visuals of its own its frozen look's colours are showing on now.</summary>
    private readonly HashSet<ActorVisual> _frozenShownOn = [];

    /// <summary>
    /// The colours its pictures are shown in while its hurt flash shows, as its data gives them ("hurt_colours");
    /// null for one whose data gives none, which is shown brighter instead.
    /// </summary>
    private Ui.ColourChange? _hurtColours;

    /// <summary>The visuals of its own its hurt flash's colours are showing on now.</summary>
    private readonly HashSet<ActorVisual> _flashShownOn = [];

    /// <summary>
    /// Whether the picture of this update shows the enemy's hurt flash: while the flash still runs once the turn
    /// has counted it down, on so many updates in turn as the game's definition gives the flash, by the enemies'
    /// passes counted with this one, which every enemy shares, so all that flash at once flash together. An enemy
    /// that shows its hurt its own way, and not by the flash every enemy shares, says so here.
    /// </summary>
    protected virtual bool ShowsHurtFlash
    {
        get
        {
            if (!_flash.IsRunning)
                return false;
            int each = Room.Definition.PlayRules.EnemyFlashUpdatesEachWay;
            // The enemies are drawn once their pass is over, so the pass counted is this one too.
            return each == 0 || (Room.EnemyPasses + 1) / each % 2 == 1;
        }
    }

    /// <summary>
    /// Whether the picture of this update shows the frozen look: steadily while as many updates of the freeze are
    /// left as the game's definition says, and then on so many updates in turn, by the updates left.
    /// </summary>
    public virtual bool ShowsFrozenLook
    {
        get
        {
            if (!IsFrozen)
                return false;
            int each = Room.Definition.PlayRules.FrozenLookBlinkUpdatesEachWay;
            return each == 0 || StatusLeft.Remaining >= Room.Definition.PlayRules.FrozenLookSteadyUpdates
                || StatusLeft.Remaining % (2 * each) >= each;
        }
    }

    /// <summary>The tint of a frozen enemy whose data gives the look no colours.</summary>
    private static readonly Color FrozenTint = new(0.6f, 0.8f, 1.5f);

    /// <summary>The tint of an enemy flashing from a hit whose data gives the flash no colours.</summary>
    private static readonly Color HurtTint = new(2f, 2f, 2f);
}
