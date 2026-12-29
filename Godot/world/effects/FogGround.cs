using Engine.Mods;
using Godot;

namespace Engine.World.Effects;

/// <summary>Where the ground lies beneath a tile of a room, as a low haze is laid over it (<see cref="SeenFog"/>).</summary>
/// <param name="Top">How far down the room the ground lies at the tile's first pixel across.</param>
/// <param name="Fall">How far further down it lies for each pixel across, along a slope's surface; nought for level ground.</param>
[ModRecord("fog_ground")]
public sealed record FogGround(double Top, double Fall);
