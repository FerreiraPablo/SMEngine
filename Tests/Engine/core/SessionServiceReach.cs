using Engine.Core;

/// <summary>
/// How a check looks at one of a session's services. A check stands outside the game and is handed nothing, so it
/// looks for the service among the session's; nothing of the game does (<see cref="ITakes{TService}"/>).
/// </summary>
public static class SessionServiceReach
{
    /// <summary>The session's service of a class.</summary>
    /// <typeparam name="TService">The service's class.</typeparam>
    /// <param name="session">The session looked in.</param>
    public static TService Service<TService>(this GameSession session)
        where TService : class, ISessionService
    {
        ArgumentNullException.ThrowIfNull(session);
        return session.Services.All.OfType<TService>().Single();
    }
}
