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
    /// <summary>The names of the layers that are on.</summary>
    private readonly HashSet<string> _layersOn = new(StringComparer.Ordinal);

    /// <summary>The things made for each layer that is on, by the layer's name.</summary>
    private readonly Dictionary<string, List<Node>> _layerMade = new(StringComparer.Ordinal);

    /// <summary>
    /// Gives the room a thing of one of its layers: it is made, by <paramref name="make"/>, each time the layer is
    /// switched on, and as the room is set up with the layer on. A room built of its file is given each thing that
    /// names a layer so.
    /// </summary>
    /// <param name="layer">The layer's name.</param>
    /// <param name="name">The thing's name in the room.</param>
    /// <param name="make">Makes the thing, not yet in the room: something that lives in a room.</param>
    public void PlaceInLayer(string layer, string name, Func<Node> make)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(layer);
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentNullException.ThrowIfNull(make);
        _layerPlaces.Add((layer, name, make));
    }

    /// <summary>Whether the layer named <paramref name="layer"/> is on. One asked to be switched during this update is as it was until the update ends.</summary>
    /// <param name="layer">The layer's name.</param>
    /// <exception cref="InvalidOperationException">The room has no layer of that name.</exception>
    public bool LayerIsOn(string layer) => _layersOn.Contains(LayerNamed(layer).ResourceName);

    /// <summary>
    /// Asks for the layer named <paramref name="layer"/> to be switched on or off. The switch is made as the update ends:
    /// on, its patches are put in place and its things made and added to the room; off, its things are taken out and
    /// its patches taken back. Asking for what it already is changes nothing.
    /// </summary>
    /// <param name="layer">The layer's name.</param>
    /// <param name="on">Whether it is to be on.</param>
    /// <exception cref="InvalidOperationException">The room has no layer of that name.</exception>
    public void TurnLayer(string layer, bool on) => _layerTurns.Add((LayerNamed(layer), on));

    /// <summary>
    /// The room is told a word, as by a trigger, a switch or a sequence: every layer the word switches off
    /// (<see cref="RoomLayer.OffAt"/>) and every one it switches on (<see cref="RoomLayer.OnAt"/>) is asked to be, as
    /// the update ends.
    /// </summary>
    /// <param name="what">The word.</param>
    /// <exception cref="InvalidOperationException">No layer of the room is switched by the word.</exception>
    public void Triggered(string what)
    {
        bool known = false;
        foreach (RoomLayer layer in Layers)
        {
            if (layer.OffAt == what)
                _layerTurns.Add((layer, false));
            if (layer.OnAt == what)
                _layerTurns.Add((layer, true));
            known |= layer.OffAt == what || layer.OnAt == what;
        }

        if (!known)
            throw new InvalidOperationException($"The room \"{Name}\" was told \"{what}\", a word that switches none of its layers.");
    }

    /// <summary>The room's layer named <paramref name="name"/>.</summary>
    /// <exception cref="InvalidOperationException">The room has none of that name.</exception>
    private RoomLayer LayerNamed(string name) =>
        Layers.FirstOrDefault(layer => layer.ResourceName == name) ?? throw new InvalidOperationException($"The room \"{Name}\" has no layer named \"{name}\".");

    /// <summary>Makes the switches of layers asked for during the update, in the order asked.</summary>
    private void SettleLayers()
    {
        if (_layerTurns.Count == 0)
            return;
        (RoomLayer Layer, bool On)[] turns = [.. _layerTurns];
        _layerTurns.Clear();
        foreach ((RoomLayer layer, bool on) in turns)
        {
            if (on == _layersOn.Contains(layer.ResourceName))
                continue;
            if (on)
                SwitchOn(layer, atSetup: false);
            else
                SwitchOff(layer);
        }
    }

    /// <summary>Switches <paramref name="layer"/> on: its patches are put in place, and its things made and brought into the room.</summary>
    /// <param name="layer">A layer that is off.</param>
    /// <param name="atSetup">Whether the room is being set up, and its things enter with the room's own; otherwise they are added to the room in play.</param>
    /// <exception cref="InvalidOperationException">One of its things is nothing that lives in a room.</exception>
    private void SwitchOn(RoomLayer layer, bool atSetup)
    {
        string name = layer.ResourceName;
        _layersOn.Add(name);
        foreach (string patch in layer.Patches)
            Terrain.ApplyPatch(patch);
        var made = new List<Node>();
        _layerMade[name] = made;
        foreach ((string of, string thing, Func<Node> make) in _layerPlaces)
        {
            if (of != name)
                continue;
            Node node = make();
            if (node is not (Node2D and IRoomEntity))
            {
                string kind = node.GetType().Name;
                node.Free();
                throw new InvalidOperationException($"\"{thing}\" of the room \"{Name}\" is of the layer \"{name}\", but a {kind} is nothing that lives in a room.");
            }

            // A thing of a layer is there on its own condition as any placed thing is.
            if (node is IPlaced { PresentWhen: { } present } && !present.IsTrue(this))
            {
                node.Free();
                continue;
            }

            if (atSetup)
                AddChild(node);
            else if (!Spawn((Node2D)node))
                continue;
            made.Add(node);
        }
    }

    /// <summary>Switches <paramref name="layer"/> off: its things still in the room are taken out, and its patches taken back, the last put in place first.</summary>
    /// <param name="layer">A layer that is on.</param>
    private void SwitchOff(RoomLayer layer)
    {
        string name = layer.ResourceName;
        _layersOn.Remove(name);
        foreach (Node node in _layerMade[name])
        {
            if (IsInstanceValid(node) && node.GetParent() == this)
                Remove((IRoomEntity)node);
        }

        _layerMade.Remove(name);
        foreach (string patch in layer.Patches.Reverse())
            Terrain.RevertPatch(patch);
    }
}
