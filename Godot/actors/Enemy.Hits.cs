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
    /// Whether its hits are settled at the end of its turn, once it has acted and its timeline has moved on, with the
    /// parts that turn has shaped, in place of before it acts: for a kind whose part that touches is shaped by the
    /// enemy's own acting, and is to take the player's shots and touch the player as it has just been left, not as it
    /// was a turn before. No enemy does unless its kind says so.
    /// </summary>
    public virtual bool SettlesHitsAfterActing => false;

    /// <summary>
    /// Settles the hits of its turn: the player's shots are tried against it, then its touch against the player, if
    /// it is not frozen. Returns whether it is still alive after them.
    /// </summary>
    /// <returns>True while it is still alive after them.</returns>
    protected virtual bool SettleHits()
    {
        Room.TryPlayerShotsAgainst(this);
        if (IsDead)
            return false;
        if (!FreezeHolds)
            TouchPlayer();
        return !IsDead;
    }

    /// <summary>
    /// The answer the whole of it gives a hit while it is in a state that shields it, by the answer's name; empty
    /// while nothing shields it, and each part answers as its pose says.
    /// </summary>
    protected virtual string ShieldedAs => "";

    /// <summary>Whether <paramref name="name"/> is an answer the kind acts on itself, which its data need give no rules.</summary>
    /// <param name="name">The answer's name, as a pose or a state gives it.</param>
    /// <returns>True for an answer the enemy acts on itself.</returns>
    protected virtual bool HasOwnAnswer(string name) => false;

    /// <summary>
    /// The name of the answer <paramref name="part"/> gives a hit now: what shields the whole of it, or else what its
    /// pose says of the part; empty where neither says. A hitbox named for a hurtbox, with "Touch" after, is the same part.
    /// </summary>
    /// <param name="part">The part a hit landed on.</param>
    /// <returns>The answer's name; empty for a part that answers by its reactions.</returns>
    protected virtual string ShotAnswer(Collider part)
    {
        ArgumentNullException.ThrowIfNull(part);
        return ShieldedAs is { Length: > 0 } shield ? shield : PoseColliders?.ShotAnswer(PartNameOf(part)) ?? "";
    }

    /// <summary>What <paramref name="part"/> does at a touch in its pose, in the kind's own words; empty where the pose says nothing.</summary>
    /// <param name="part">The part the player touches.</param>
    /// <returns>What it does, in the enemy's own words; empty where its pose says nothing.</returns>
    protected virtual string TouchAnswer(Collider part)
    {
        ArgumentNullException.ThrowIfNull(part);
        return PoseColliders?.TouchAnswer(PartNameOf(part)) ?? "";
    }

    /// <summary>The name a pose knows a part by: its collider's own.</summary>
    /// <param name="part">One of its colliders.</param>
    /// <returns>The part's name.</returns>
    protected virtual string PartNameOf(Collider part)
    {
        const string Touch = "Touch";
        string name = part.Name.ToString();
        return name.EndsWith(Touch, StringComparison.Ordinal) ? name[..^Touch.Length] : name;
    }

    /// <summary>Called as a hit is turned back by the answer of <paramref name="part"/>: for what the enemy does besides.</summary>
    /// <param name="hit">The hit turned back.</param>
    /// <param name="part">The part that turned it back.</param>
    protected virtual void OnTurnedBack(Hit hit, Collider part)
    {
    }

    /// <summary>Whether hits of a side can land on it now: not its own side's, and none while it is dead or asleep.</summary>
    /// <param name="side">Whose hit it is: the player's, the enemies' or the room's.</param>
    /// <returns>True where one can.</returns>
    public virtual bool IsHitBy(HitSide side) => side != HitSide.Enemies && !IsDead && !IsAsleep;

    /// <summary>
    /// Whether it has risen to fight, where it is a boss whose fight has started: most have from the first, and one that lies or sits
    /// a while, or fights first as something else, says when it has. Presentation alone asks.
    /// </summary>
    public virtual bool HasRisenToFight => true;

    /// <summary>An enemy is not part of the room, unless it is a kind that is made of the room's blocks.</summary>
    public virtual bool IsOfTheRoom => false;

    /// <summary>Whether it stops <paramref name="hit"/>, a shot that would go on through it, where the shot met <paramref name="part"/> of it.</summary>
    /// <param name="hit">The hit: the damage it brings, its kinds, and where it came from.</param>
    /// <param name="part">The collider of the enemy's it met, by its name.</param>
    /// <returns>True to stop the shot there, false to let it go on.</returns>
    public virtual bool Stops(Hit hit, Collider part) => false;

    /// <summary>Makes the enemy flash for <paramref name="updates"/> updates, as a hit that hurt it does.</summary>
    /// <param name="updates">For how many updates, sixty to a second.</param>
    protected virtual void FlashFor(int updates)
    {
        _flash = Countdown.Of(updates);
        Room.MarkHurt(Name);
    }

    /// <summary>
    /// Makes the enemy hurt with no hit, flashing for <paramref name="updates"/> updates: whatever a hurt holds off
    /// is held off from its next turn, as after a hit that hurt it.
    /// </summary>
    /// <param name="updates">For how many updates it flashes; with 0 it is hurt for the one turn alone.</param>
    protected virtual void BeHurtFor(int updates)
    {
        FlashFor(updates);
        _hurt = true;
    }

    /// <summary>Makes it one no hit can land on for <paramref name="updates"/> updates, as after a hit whose reaction says so.</summary>
    /// <param name="updates">For how many updates, sixty to a second; 0 ends it.</param>
    protected virtual void BeUnhittableFor(int updates) => _unhittable = Countdown.Of(updates);

    /// <summary>Ends its hurt and its flash at once: its behaviour is held off no longer, from the turn this is called on.</summary>
    protected virtual void EndHurt() => (_flash, _hurt) = (Countdown.Over, false);

    /// <summary>
    /// Has the player's shots tried against the enemy again, each where it stands and the enemy where it now is: for
    /// an enemy a part of which meets shots at a moment of its own turn, and not with the rest of it before it acts.
    /// Its own answer to a hit (<see cref="TakeHit"/>) says which of its parts answer at which of the two moments.
    /// </summary>
    protected virtual void TryPlayerShotsNow() => Room.TryPlayerShotsAgainst(this);

    /// <summary>
    /// The damage <paramref name="hit"/> does to the enemy, by its answer to it (<paramref name="reaction"/>): the damage
    /// the hit brings in this game (<see cref="GameDefinition.DamageToEnemies"/>), lessened or added to by the answer.
    /// </summary>
    /// <param name="reaction">Its answer to the hit, as <see cref="ReactionTo"/> gives it.</param>
    /// <param name="hit">The hit that landed.</param>
    /// <returns>The damage, a whole number.</returns>
    protected virtual int DamageOf(Reaction reaction, Hit hit)
    {
        ArgumentNullException.ThrowIfNull(reaction);
        ArgumentNullException.ThrowIfNull(hit);
        return reaction.DamageFrom(Room.Definition.DamageToEnemies(Room.Session, hit));
    }

    /// <summary>Takes a hit that landed on it: it answers as the part struck does, by its pose or its reactions, and is hurt, frozen, killed or unharmed by it.</summary>
    /// <param name="hit">The hit.</param>
    /// <param name="part">The part of it the hit landed on.</param>
    /// <returns>What became of the hit, which says whether a shot is spent on it.</returns>
    public virtual HitResult TakeHit(Hit hit, Collider part)
    {
        if (IsDead)
            return HitResult.Ignored;

        // A hit of a kind that severs a tether of its on the player severs it, whatever else becomes of the hit.
        foreach (Tether tether in _tethersOnPlayer)
            tether.TakeHit(hit);

        // A hit its reaction lets pass takes no notice of it, whatever state it is in.
        Reaction reaction = ReactionTo(hit, part);

        // One the part's answer turns is turned back before anything else is made of it.
        if (_answers.To(ShotAnswer(part), hit) is (HitOutcome.Turned, var unlessHarmed) && !(unlessHarmed && DamageOf(reaction, hit) > 0))
        {
            OnTurnedBack(hit, part);
            return HitResult.TurnedBack;
        }

        if (reaction.Passes)
            return HitResult.Ignored;

        // One it swallows does nothing to it and is spent on it, with nothing shown.
        if (reaction.Swallows)
            return HitResult.Dud;
        if (_unhittable.IsRunning)
            return HitResult.Absorbed;

        int damage = DamageOf(reaction, hit);
        Health health = HealthOf(part);
        bool lethal = damage > 0 && health.WouldBeEmptiedBy(damage);
        bool takesStatus = reaction.StatusWhen == StatusWhen.Always ||
            (reaction.StatusWhen == StatusWhen.InsteadOfDying && lethal && !(Status == reaction.Status && StatusLeft.IsRunning));
        bool wasFrozen = IsFrozen;
        if (takesStatus)
        {
            BeginStatus(reaction.Status, Room.StatusUpdatesFor(reaction.Status, reaction.StatusUpdates));
            _unhittable = Countdown.Of(reaction.StatusUnhittableUpdates);
        }

        if (reaction.StatusWhen == StatusWhen.InsteadOfDying && takesStatus)
        {
            // The hit that would have killed it hurts it in everything but its health: it flashes and is heard as
            // from any hit, and the hurt holds off its turns, the status's time with them, for as long.
            BeHurtFor(Math.Max(0, HurtFlashUpdates - hit.FlashFewer));
            if (!wasFrozen && !hit.Quiet)
                Sound(_hurtSound);
            return HitResult.Hurt;
        }
        if (damage == 0)
        {
            if (takesStatus)
                return HitResult.Hurt;
            // One its reaction says it is only struck by shows no dud.
            if (reaction.Touches)
            {
                OnAbsorbed(hit, part);
                return HitResult.Touched;
            }

            HitResult answer = LeaveDud(hit);
            OnAbsorbed(hit, part);
            return answer;
        }

        health.Take(damage);
        if (ReferenceEquals(health, Health))
            TakeFromGroupHealth(damage);
        _unhittable = Countdown.Of(reaction.UnhittableUpdates);
        BeHurtFor(Math.Max(0, HurtFlashUpdates - hit.FlashFewer));
        WasJustHurt = true;
        if (!IsFrozen && !hit.Quiet)
            Sound(_hurtSound);
        if (health.IsEmpty)
        {
            _destroyedBy = hit;
            if (!DiesAtOnce(hit))
                return HitResult.Hurt;
            Die();
            return HitResult.Destroyed;
        }

        // A blow that pushes pushes what it hurts and does not kill, where it has a body to be moved by: the way the
        // blow was going, or away from where it came from.
        if (hit.Knockback is { } knockback && Body is not null)
        {
            bool leftward = hit.Direction.X.IsZero ? hit.From is { } from && from.X > Position.X : hit.Direction.X < Pixels.Zero;
            (_knockedBack, _knockedBackBy) = (Countdown.Of(knockback.Updates), leftward ? Pixels.Zero - knockback.Speed : knockback.Speed);
        }

        OnHurt(hit, part);
        return HitResult.Hurt;
    }

    /// <summary>
    /// Called when a hit has emptied the enemy's health. An enemy whose death plays out over some updates returns
    /// false, takes no more hits, and calls <see cref="Die()"/> itself when it is done.
    /// </summary>
    /// <param name="hit">The hit that emptied it: the damage it brings, its kinds, and where it came from.</param>
    /// <returns>True to die now, false to be dead only once <c>die</c> is called.</returns>
    protected virtual bool DiesAtOnce(Hit hit) => true;

    /// <summary>
    /// The reaction to a hit that landed on <paramref name="part"/>: what its reactions say, as the answer the part
    /// gives (<see cref="ShotAnswer"/>) changes it. An enemy whose parts react differently yet says so here.
    /// </summary>
    /// <param name="hit">The hit.</param>
    /// <param name="part">The part it landed on.</param>
    /// <returns>What the hit does to it.</returns>
    protected virtual Reaction ReactionTo(Hit hit, Collider part)
    {
        Reaction reaction = _reactions.To(hit);
        return _answers.To(ShotAnswer(part), hit).Outcome switch
        {
            HitOutcome.Passes => reaction with { Passes = true },
            HitOutcome.Swallowed => reaction with { Swallows = true },
            HitOutcome.Nothing => reaction.TakingNothing(),
            _ => reaction,
        };
    }

    /// <summary>
    /// The health a hit that landed on <paramref name="part"/> is taken from; emptying it destroys the enemy. The
    /// engine's enemy has one health. An enemy whose parts each have health of their own says which here.
    /// </summary>
    /// <param name="part">The collider of the enemy's the hit met.</param>
    /// <returns>The health the hit takes from.</returns>
    protected virtual Health HealthOf(Collider part) => Health;

    /// <summary>
    /// Leaves what the enemy's data gives for a shot that does it no harm ("dud"), where the shot is, and asks for
    /// the dud's sound. Only a hit that comes of something with a place leaves it, and only an enemy whose data gives
    /// one: the answer is then that the hit was a dud, and otherwise that it was absorbed. An enemy that answers a
    /// hit itself answers a harmless one with this.
    /// </summary>
    /// <param name="hit">The harmless hit; what is left is left where it says it is, and nothing is for one with no place.</param>
    /// <returns>What becomes of the shot: it is spent, and did no harm.</returns>
    protected virtual HitResult LeaveDud(Hit hit)
    {
        if (hit.At is not { } at || (_dudEffect.Length == 0 && _dudSound.Length == 0))
            return HitResult.Absorbed;
        if (_dudEffect.Length > 0)
            LeaveEffect(_dudEffect, at);
        Sound(_dudSound);
        return HitResult.Dud;
    }

    /// <summary>Called when a hit landed on the enemy and did it no damage and gave it no status.</summary>
    /// <param name="hit">The harmless hit.</param>
    /// <param name="part">The collider of the enemy's it met.</param>
    protected virtual void OnAbsorbed(Hit hit, Collider part)
    {
    }

    /// <summary>Called when a hit hurt the enemy without destroying it.</summary>
    /// <param name="hit">The hit: the damage it brings, its kinds, and where it came from.</param>
    /// <param name="part">The collider of the enemy's it met, by its name.</param>
    protected virtual void OnHurt(Hit hit, Collider part)
    {
    }

    /// <summary>
    /// What a hit has left of the enemy, as it stands: for a kind that carries a hit of its own onto another enemy
    /// (<see cref="TakeAftermath"/>).
    /// </summary>
    public virtual HitAftermath AftermathOfHit => new(_shake.Remaining, _unhittable.Remaining, _flash.Remaining, Status, StatusUpdatesLeft);

    /// <summary>
    /// Gives the enemy what a hit left of another, or of a part of another: its shake, the time it cannot be hit, its
    /// hurt flash and its status take those counts in place of their own, a status of none ending the one it has.
    /// It counts them down on its own turns from then. Nothing of its health changes.
    /// </summary>
    /// <param name="left">What the hit left, as the enemy it landed on gives it (<see cref="AftermathOfHit"/>).</param>
    public virtual void TakeAftermath(HitAftermath left)
    {
        if (IsDead)
            return;
        _shake = Countdown.Of(left.ShakeShows);
        _unhittable = Countdown.Of(left.UnhittableUpdates);
        _flash = Countdown.Of(left.FlashUpdates);
        _hurt = left.FlashUpdates > 0;
        if (left.Status.Length > 0)
            BeginStatus(left.Status, left.StatusUpdates);
        else if (Status.Length > 0)
            EndStatus();
    }
}
