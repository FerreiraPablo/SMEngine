using Godot;

namespace Engine.World;

/// <summary>
/// One layer of a room, by its name: things of the room, and patches of its terrain, that are there together or not at
/// all, and are switched during play without the room being left. A room's file lists its layers, and each thing of a
/// layer names it:
/// <code>
/// { "layers": { "night": { "when": { "fact_recorded": "night_fell" }, "patches": ["gate shut"], "on_at": "dusk", "off_at": "dawn" } },
///   "things": { "Owl": { "definition": "enemies/owl.json", "at": [120, 64], "layer": "night" } } }
/// </code>
/// While a layer is off its things are not made: they take no turn, stop nothing, hit nothing and are not drawn; and its
/// patches are not in place. Switched on, its patches are put in place and its things are made as the room's file says
/// and join the room after everything in it; switched off, its things are taken out of the room and its patches taken
/// back. A layer is on as the room is set up while its condition holds, and one with no condition begins off. It is
/// switched by the room's being told one of its words (<see cref="Room.Triggered"/>) or by <see cref="Room.TurnLayer"/>,
/// and the switch is made as the update ends. A thing of a layer is something that lives in a room: an enemy, a room
/// object, a pickup.
/// </summary>
[Tool]
[GlobalClass]
public partial class RoomLayer : Resource
{
    /// <summary>The condition, asked as the room is set up, on which the layer begins on; null for a layer that begins off.</summary>
    [Export]
    public Condition? When { get; set; }

    /// <summary>The patches of the terrain's layout in place while the layer is on, by name, in the order they are put in place.</summary>
    [Export]
    public string[] Patches { get; set; } = [];

    /// <summary>Whether the room is dark to play while the layer is on (<see cref="Room.IsDark"/>), whatever its version says.</summary>
    [Export]
    public bool Darkens { get; set; }

    /// <summary>The word that, told to the room, switches the layer on; empty for none.</summary>
    [Export]
    public string OnAt { get; set; } = "";

    /// <summary>The word that, told to the room, switches the layer off; empty for none.</summary>
    [Export]
    public string OffAt { get; set; } = "";
}
