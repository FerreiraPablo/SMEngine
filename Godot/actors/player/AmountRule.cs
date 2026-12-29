using Engine.Shared;
using Engine.Values;
using Engine.World;

namespace Engine.Actors;

/// <summary>
/// One rule of the player's for an amount that drains and fills as play goes on (<see cref="AmountRuleData"/>), and the
/// count it keeps from one update to the next.
/// </summary>
/// <remarks>
/// On each update the player's movement is settled the rule is applied once (<see cref="Step"/>): where it drains, the
/// amount is taken from at its interval; where it does not and it fills, it is put back at its interval. An update on
/// which it would drain and there is none left is one of having run out: the player takes the rule's hit at its
/// interval and is kept in its condition. The update on which the last is taken is a moment of the room
/// (<see cref="RoomMoments.AmountSpent"/>), by the amount's name.
/// </remarks>
public sealed class AmountRule
{
    /// <summary>What the rule says.</summary>
    private readonly AmountRuleData _data;

    /// <summary>How many updates it has drained since it last took, and filled since it last put back.</summary>
    private int _drained, _filled;

    /// <summary>How many updates on end it has found none left to drain.</summary>
    private int _spentFor;

    /// <summary>A rule that says <paramref name="data"/>.</summary>
    /// <param name="data">What it says.</param>
    public AmountRule(AmountRuleData data) => _data = data ?? throw new ArgumentNullException(nameof(data));

    /// <summary>Whether the last update it was applied on found none left to drain.</summary>
    public bool IsSpent => _spentFor > 0;

    /// <summary>Whether <paramref name="player"/> is as <paramref name="when"/> asks.</summary>
    /// <param name="player">The player, where this update's movement has left them.</param>
    /// <param name="when">The question.</param>
    public static bool Holds(Player player, PlayerWhenData when)
    {
        ArgumentNullException.ThrowIfNull(player);
        ArgumentNullException.ThrowIfNull(when);
        return (when.Submerged is not { } submerged || submerged == player.HeadIsInLiquid)
            && (when.InLiquid is not { } inLiquid || inLiquid == player.FeetAreInLiquid)
            && (when.Medium is not { } medium || medium == player.Medium.MediumName)
            && (when.OnGround is not { } onGround || onGround == player.IsOnGround)
            && (when.Can is not { Length: > 0 } can || player.Inventory.Can(can));
    }

    /// <summary>Applies the rule to <paramref name="player"/> for one update.</summary>
    /// <param name="player">The player, where this update's movement has left them.</param>
    public void Step(Player player)
    {
        ArgumentNullException.ThrowIfNull(player);
        Inventory inventory = player.Inventory;
        AmountRuleNumbersData? with = _data.With?.Find(numbers => inventory.Can(numbers.Needs));
        bool spent = false;
        if (_data.DrainsWhen is { } drains && Holds(player, drains))
        {
            _filled = 0;
            if (inventory.Amount(_data.Amount) == 0)
            {
                spent = true;
            }
            else if (++_drained >= (with?.DrainEvery ?? _data.DrainEvery ?? 1))
            {
                _drained = 0;
                inventory.Lose(_data.Amount, with?.Drain ?? _data.Drain ?? 1);
                if (inventory.Amount(_data.Amount) == 0 && player.Room.AnswersMoments)
                    player.Room.Happens(RoomMoments.AmountSpent, _data.Amount);
            }
        }
        else
        {
            _drained = 0;
            if ((with?.Fill ?? _data.Fill) is { } fill && (_data.FillsWhen is not { } fills || Holds(player, fills)) && !inventory.IsFull(_data.Amount))
            {
                if (++_filled >= (with?.FillEvery ?? _data.FillEvery ?? 1))
                {
                    _filled = 0;
                    inventory.Add(_data.Amount, fill);
                }
            }
            else
            {
                _filled = 0;
            }
        }

        _spentFor = spent ? _spentFor + 1 : 0;
        if (_data.EmptyCondition is { Length: > 0 } condition)
        {
            if (spent)
                player.Conditions.Hold(condition, this);
            else
                player.Conditions.LetGo(condition, this);
        }

        if (spent && _data.EmptyHit is { } hit && _spentFor % (hit.Every ?? 1) == 0)
            player.TakeHit(new Hit(hit.Damage, HitSide.Enemies, [.. hit.Kinds.Select(kind => new HitKind(kind))]), player.Hurtbox);
    }
}
