namespace Engine.Json;

/// <summary>
/// A type that is written as JSON by a converter of its own: <paramref name="converter"/>, which implements
/// <see cref="IJsonConverter{T}"/> for it.
/// </summary>
/// <param name="converter">The class or struct whose static <c>Write</c> and <c>Read</c> the generated code calls; often the type itself.</param>
[AttributeUsage(AttributeTargets.Struct | AttributeTargets.Class, Inherited = false)]
public sealed class JsonConverterAttribute(Type converter) : Attribute
{
    /// <summary>The converter.</summary>
    public Type Converter { get; } = converter;
}
