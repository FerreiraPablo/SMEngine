using System.Globalization;
using System.Text.RegularExpressions;

namespace Engine.Filters;

/// <summary>A picture a preset reads besides the game's: its name, its file, and how it is read.</summary>
/// <param name="Name">What the shaders call the sampler that reads it.</param>
/// <param name="Path">The full path of the picture's file.</param>
/// <param name="Linear">Whether it is smoothed between texels.</param>
/// <param name="Wrap">What is read beyond its edges.</param>
/// <param name="Mipmap">Whether smaller copies of it are made and read for lower levels.</param>
public sealed record PresetTexture(string Name, string Path, bool Linear, TextureWrap Wrap, bool Mipmap);
