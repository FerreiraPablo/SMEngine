namespace Engine.Filters;

/// <summary>What shape a type is.</summary>
public enum GlslShape
{
    /// <summary>No value, as a function that returns nothing has.</summary>
    Void,

    /// <summary>One value.</summary>
    Scalar,

    /// <summary>Two to four values of one kind.</summary>
    Vector,

    /// <summary>A matrix of floats, of any number of columns and rows from two to four.</summary>
    Matrix,

    /// <summary>A 2D picture read by its coordinates.</summary>
    Sampler,

    /// <summary>A structure of the shader's own.</summary>
    Struct,
}
