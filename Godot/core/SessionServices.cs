namespace Engine.Core;

/// <summary>
/// The session-long services of one session, in the order they were added, which is the order they are stepped in.
/// Each is handed to whatever says it takes it (<see cref="ITakes{TService}"/>): nothing asks for one by its type.
/// </summary>
public sealed class SessionServices
{
    private readonly List<ISessionService> _all = [];

    /// <summary>For each service, what hands it to something made, where that takes it.</summary>
    private readonly List<Action<object>> _hands = [];

    /// <summary>Every service, in the order added.</summary>
    public IReadOnlyList<ISessionService> All => _all;

    /// <summary>Adds a service, to be handed to whatever takes <typeparamref name="TService"/>.</summary>
    /// <typeparam name="TService">The class it is taken by: its own, or the one a game's other builds make their own of.</typeparam>
    /// <param name="service">The session's one of it.</param>
    public void Add<TService>(TService service)
        where TService : class, ISessionService
    {
        ArgumentNullException.ThrowIfNull(service);
        _all.Add(service);
        _hands.Add(made =>
        {
            if (made is ITakes<TService> taker)
                taker.Take(service);
        });
    }

    /// <summary>Hands <paramref name="made"/> each service it takes.</summary>
    /// <param name="made">Something just made, which has done none of its work yet.</param>
    public void HandTo(object made)
    {
        ArgumentNullException.ThrowIfNull(made);
        foreach (Action<object> hand in _hands)
            hand(made);
    }
}
