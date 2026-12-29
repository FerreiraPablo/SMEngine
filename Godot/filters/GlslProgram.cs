using System.Globalization;

namespace Engine.Filters;

/// <summary>One stage of a shader, checked: its parts, its variables of the top level, its structures and its functions.</summary>
public sealed class GlslProgram
{
    /// <summary>Whether it is the vertex stage; otherwise it is the fragment stage.</summary>
    public required bool Vertex { get; init; }

    /// <summary>Its variables of the top level, in the order they were declared or first used.</summary>
    public List<GlslVariable> Globals { get; } = [];

    /// <summary>Its structures, in the order they were declared.</summary>
    public List<GlslStructType> Structs { get; } = [];

    /// <summary>Its functions with bodies, in the order they were defined.</summary>
    public List<GlslFunctionSymbol> Functions { get; } = [];

    /// <summary>Its main function, which the stage runs.</summary>
    public GlslFunctionSymbol? Main { get; set; }

    /// <summary>The functions called outside its functions, in the values its variables of the top level start as.</summary>
    public HashSet<GlslFunctionSymbol> CalledOutside { get; } = [];

    /// <summary>The uniforms it reads outside its functions, in the values its variables of the top level start as.</summary>
    public HashSet<GlslVariable> UniformsRead { get; } = [];

    /// <summary>Its main function and every function it calls, and they call: those its stage runs.</summary>
    public IEnumerable<GlslFunctionSymbol> Reachable()
    {
        var reached = new HashSet<GlslFunctionSymbol>();
        var waiting = new Stack<GlslFunctionSymbol>();
        waiting.Push(Main ?? throw new GlslException($"The {(Vertex ? "vertex" : "fragment")} stage has no main function."));
        foreach (GlslFunctionSymbol called in CalledOutside)
            waiting.Push(called);
        while (waiting.TryPop(out GlslFunctionSymbol? function))
        {
            if (!reached.Add(function))
                continue;
            foreach (GlslFunctionSymbol callee in function.Calls)
                waiting.Push(callee);
        }

        return reached;
    }

    /// <summary>
    /// The uniforms its stage reads: in its variables' starting values, and in the functions it runs. Those it declares
    /// and never reads there are no part of what it is given, as in RetroArch, whose compiler drops what is never run.
    /// </summary>
    public HashSet<GlslVariable> UniformsUsed() => [.. UniformsRead.Concat(Reachable().SelectMany(function => function.UniformsRead))];
}
