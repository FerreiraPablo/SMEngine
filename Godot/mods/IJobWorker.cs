using System.Threading;
using System.Threading.Tasks;
using Engine.Content;
using Engine.Json;
using Engine.Scripting;

namespace Engine.Mods;

/// <summary>
/// What a job's function is given first, a game's own: all that its state of the code reaches of the game. A game makes
/// it a kind of its mods' ("worker") with what its jobs may read.
/// </summary>
public interface IJobWorker
{
    /// <summary>Called on the job's own thread as its work begins.</summary>
    void Begin();
}
