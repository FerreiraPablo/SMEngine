using Engine.Mods;
using Engine.Shared;

namespace Engine.Looks;

/// <summary>The gap of a way out of a cell of a map (<see cref="MapCell"/>) that is walled up: the map draws over it the wall's pixel just before it.</summary>
/// <param name="Edge">The edge of the cell it is in.</param>
/// <param name="From">How many pixels along the edge it begins, from its left or its top.</param>
/// <param name="Length">How many pixels long it is.</param>
[ModRecord("map_gap")]
public sealed record MapGap(AreaCellEdge Edge, int From, int Length);
