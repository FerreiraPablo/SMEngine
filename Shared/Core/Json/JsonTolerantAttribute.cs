namespace Engine.Json;

/// <summary>
/// A serializable class read from JSON it does not wholly describe, such as a web service's answer: a name it does not
/// have is passed over, not an error.
/// </summary>
[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public sealed class JsonTolerantAttribute : Attribute;
