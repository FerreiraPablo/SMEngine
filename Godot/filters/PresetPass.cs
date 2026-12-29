using System.Globalization;
using System.Text.RegularExpressions;

namespace Engine.Filters;

/// <summary>
/// One pass of a preset: its shader, how it reads what it is given (smoothed or not, unset leaving it to the frontend,
/// which RetroArch leaves unsmoothed), its wrapping, its frame count's wrap, what it draws to, and its size along each side
/// (none for the last pass's size, which is the window's picture).
/// </summary>
/// <param name="Shader">The full path of its shader's file.</param>
/// <param name="Linear">Whether what it reads is smoothed between texels; null where the preset does not say.</param>
/// <param name="Wrap">What it reads beyond the edges of what it is given.</param>
/// <param name="FrameCountMod">The count its frame count goes round at; 0 to let it run on.</param>
/// <param name="FloatFramebuffer">Whether it draws into a picture of floats.</param>
/// <param name="SrgbFramebuffer">Whether it asks for an sRGB picture to draw into, in place of which it is given one of floats.</param>
/// <param name="MipmapInput">Whether it reads smaller copies of what it is given for lower levels.</param>
/// <param name="Alias">The name other passes know what it draws by; null for none.</param>
/// <param name="ScaleX">How wide it draws; null where the preset sets no size.</param>
/// <param name="ScaleY">How tall it draws; null where the preset sets no size.</param>
public sealed record PresetPass(
    string Shader, bool? Linear, TextureWrap Wrap, int FrameCountMod, bool FloatFramebuffer, bool SrgbFramebuffer,
    bool MipmapInput, string? Alias, PassScale? ScaleX, PassScale? ScaleY);
