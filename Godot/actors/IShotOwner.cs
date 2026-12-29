namespace Engine.Actors;

/// <summary>
/// Who is told what becomes of the shots they launched: a player. A shot asks it of whatever launched it, and one
/// that is no such thing's is neither told of nor turned on anyone.
/// </summary>
public interface IShotOwner
{
    /// <summary>One of its shots ends where it is, leaving what its ending leaves.</summary>
    /// <param name="shot">The shot, still in the room where it ends.</param>
    void OnShotEnded(Projectile shot);

    /// <summary>Something one of its shots hit has turned the shot another way: it says what becomes of the shot.</summary>
    /// <param name="shot">The shot, where it was turned and not yet sent on.</param>
    /// <param name="across">-1 for left, 1 for right, 0 for neither.</param>
    /// <param name="down">-1 for up, 1 for down, 0 for neither.</param>
    void TurnShot(Projectile shot, int across, int down);
}
