namespace Engine.Core;

/// <summary>
/// What depends on one of the session's services, and is handed it as it is made (<see cref="GameSession.Hand"/>):
/// a mode as it takes control, the player as they are made, each thing of a room as it joins the room, and whatever
/// else its maker hands. It says which service by this interface, once for each, and asks nothing for it.
/// </summary>
/// <typeparam name="TService">The service's own class, as its game added it (<see cref="SessionServices.Add"/>).</typeparam>
public interface ITakes<in TService>
    where TService : class, ISessionService
{
    /// <summary>Takes the service, before anything asks this to do its work.</summary>
    /// <param name="service">The session's one of it.</param>
    void Take(TService service);
}
