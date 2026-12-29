namespace Engine.Filters;

/// <summary>A break, continue or discard.</summary>
public sealed class GlslJump : GlslStatement
{
    /// <summary>Which of them it is, as written.</summary>
    public required string Word { get; init; }
}
