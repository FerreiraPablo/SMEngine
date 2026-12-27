using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Shared;

namespace Engine.Tests.Core;

/// <summary>Checks of a second game played beside the one played, as a menu shows one, and of play whose first room is made ready a step at a time.</summary>
public sealed partial class GameBesideAnotherChecks
{
    /// <summary>Where a player stands on the rooms' floor, whose top is at pixel 80.</summary>
    private static readonly PixelPosition OnTheFloor = PixelPosition.FromWhole(40, 60);

    /// <summary>Two games are played beside each other over one reading of the world, and neither's play reaches the other.</summary>
    [Check]
    public void TwoGamesPlayedBesideEachOtherLeaveEachOtherAlone()
    {
        using var game = new StandInGame();
        GameSession first = game.Session;
        first.Player.Position = OnTheFloor;
        game.Step(5);
        PixelPosition stood = first.Player.Position;
        uint chance = first.Random.Last.Number;

        var picture = new GamePicture();
        try
        {
            var second = new GameSession(
                new TwoRoomDefinition(), picture, first.Content.WithNothingLaid(), InstalledMods.None,
                new SaveFile(Path.Combine(game.Assets.Folder, "saves-beside"), 3), new Options(), first.WorldIndex);
            Expect.True(ReferenceEquals(first.WorldIndex, second.WorldIndex), "the world is not read again");
            second.Player.Position = OnTheFloor;
            PixelPosition began = second.Player.Position;
            for (int update = 0; update < 30; update++)
                second.Step(new GameInput([GameAction.Right], []));
            second.Random.Next();

            Expect.True(second.Player.Position.X > began.X, "the second game's player walks");
            Expect.Equal(stood, first.Player.Position);
            Expect.Equal(chance, first.Random.Last.Number);
            Expect.False(ReferenceEquals(((PlayingMode)first.Mode).Room, ((PlayingMode)second.Mode).Room));

            PixelPosition walked = second.Player.Position;
            game.Step(10, GameAction.Right);
            Expect.True(first.Player.Position.X > stood.X, "the first game's player walks");
            Expect.Equal(walked, second.Player.Position);
            second.LetPlayerGo();
        }
        finally
        {
            picture.Free();
        }
    }

    /// <summary>Play that has its first room made ready a step an update enters it once it is, with the player where play that enters it at once has them.</summary>
    [Check]
    public void AFirstRoomMadeReadyAStepAtATimeIsEnteredAsAnyIs()
    {
        using var plain = new StandInGame();
        PixelPosition start = plain.Session.Player.Position;

        var readied = new ReadiedMode();
        using var game = new StandInGame(() => readied);
        _ = game.Session;
        Expect.Throws<InvalidOperationException>(() => _ = readied.Room);
        game.StepUntil(() => readied.HasEntered);
        Expect.True(readied.Steps > 0, "it was made ready in steps");
        Expect.Equal("a", readied.Room.Name.ToString());
        Expect.Equal(start, game.Session.Player.Position);
        game.Session.Player.Position = OnTheFloor;
        game.Step(10, GameAction.Right);
        Expect.True(game.Session.Player.Position.X > OnTheFloor.X, "and is played");
    }

    /// <summary>Play whose first room is made ready a step an update.</summary>
    private sealed partial class ReadiedMode() : PlayingMode("a", "Start")
    {
        /// <summary>The steps taken to make its room ready.</summary>
        public int Steps { get; private set; }

        /// <summary>Whether its room has been entered.</summary>
        public bool HasEntered { get; private set; }

        /// <inheritdoc/>
        protected override bool ReadiesFirstRoom => true;

        /// <inheritdoc/>
        public override GameMode Step(GameInput input)
        {
            if (HasEntered)
                return base.Step(input);
            if (HasMoreToPrepare)
            {
                PrepareMore();
                Steps++;
                return this;
            }

            EnterFirstRoom();
            HasEntered = true;
            return this;
        }
    }
}
