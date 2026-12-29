namespace Engine.Json;

/// <summary>A property of a serializable class that is neither written nor read.</summary>
[AttributeUsage(AttributeTargets.Property)]
public sealed class JsonIgnoreAttribute : Attribute;
