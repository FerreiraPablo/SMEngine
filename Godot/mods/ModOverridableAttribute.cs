namespace Engine.Mods;

/// <summary>
/// Mods' code may take the place of any method or property of this class, a thing at a time (#5731). A class deriving from
/// it is written from this mark by <c>Shared/Generators/Mods</c>, and a thing whose data names <c>code</c> is made as that:
/// each member the code has a function for is the code's, and every other the class's own. Code may also call its members,
/// the game's own of each by its name after <c>base_</c>, and read and set its fields. Everything the class declares is
/// virtual, but for its fields and its constructors, and has a comment, which is what the makers of mods read; the build
/// fails on what is not, and on what does not cross to code.
/// </summary>
[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public sealed class ModOverridableAttribute : Attribute;
