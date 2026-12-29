namespace Engine.Json;

/// <summary>
/// A serializable class written on one line, not indented: one of the lines of a file or a stream that holds a value a
/// line, as an input recording and the extractor's reports of its progress do. The owner's decision, 2026-12-10 (#4793).
/// A class that derives another serializable class is written as that one is, and is not marked.
/// </summary>
[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public sealed class JsonLineAttribute : Attribute;
