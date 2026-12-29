using Engine.Content;
using Engine.Json;
using Engine.Mods;

namespace Engine.Input;

/// <summary>An intent a mod declares (#5690): something the player can ask for that the mod adds.</summary>
/// <param name="Intent">The intent, by the name the mod gives it.</param>
/// <param name="Words">What a page that binds buttons shows it by: the name of some of the mod's words, or the words themselves.</param>
public readonly record struct DeclaredIntent(GameAction Intent, string Words);
