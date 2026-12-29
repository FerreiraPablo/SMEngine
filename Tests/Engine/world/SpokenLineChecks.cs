using Engine.Looks;
using Engine.Tests.Actors;
using Engine.World;
using Godot;

namespace Engine.Tests.World;

/// <summary>Checks of the words a thing of a room says while play goes on (<see cref="Room.Say"/>), and of the choice among several.</summary>
public sealed class SpokenLineChecks
{
    /// <summary>An open room with a floor whose top is at pixel 80.</summary>
    private static readonly string[] OpenRoom = [.. Enumerable.Repeat(new string('.', 32), 5), new string('#', 32)];

    /// <summary>A world whose game says how spoken words are shown, with a speaker at (200, 40).</summary>
    private static StandInWorld WorldWith(out StandInEnemy speaker)
    {
        var world = new StandInWorld(OpenRoom).StartAt(100, 80);
        world.Assets.With("ui/spoken.json", """{ "font": "", "rise": 24 }""");
        world.Assets.With("languages/english.json", """{ "boo": "BOO", "hiss": "HISS" }""");
        world.Definition.SpokenLineFile = "ui/spoken.json";
        speaker = world.Place(new StandInEnemy { Name = "Speaker" }, 200, 40);
        world.Setup();
        return world;
    }

    /// <summary>Words said are shown above the speaker for their count of updates, with play going on, and then are gone.</summary>
    [Check]
    public void WordsAreShownAboveTheSpeakerForTheirTimeWhilePlayGoesOn()
    {
        using StandInWorld world = WorldWith(out StandInEnemy speaker);
        world.Room.Say(speaker, "boo", updates: 3);
        Expect.Equal("boo", world.Room.SaidBy(speaker));
        SpokenLine line = world.Room.GetChildren().OfType<SpokenLine>().Single();

        int before = speaker.UpdatesBehaved;
        world.Step(2);
        Expect.Equal("boo", world.Room.SaidBy(speaker));
        Expect.Equal(before + 2, speaker.UpdatesBehaved);
        Expect.Equal(((Node2D)speaker).Position + new Vector2(0, -24), line.Position);
        world.Step(1);
        Expect.Equal(null, world.Room.SaidBy(speaker));
        Expect.Equal(0, world.Room.GetChildren().OfType<SpokenLine>().Count());
    }

    /// <summary>Words a speaker says while saying others take their place; and a speaker taken out of the room says no more.</summary>
    [Check]
    public void NewWordsTakeThePlaceOfOldAndASpeakerGoneSaysNoMore()
    {
        using StandInWorld world = WorldWith(out StandInEnemy speaker);
        world.Room.Say(speaker, "boo", updates: 100);
        world.Room.Say(speaker, "hiss", updates: 100);
        Expect.Equal("hiss", world.Room.SaidBy(speaker));
        Expect.Equal(1, world.Room.GetChildren().OfType<SpokenLine>().Count());

        world.Room.Remove(speaker);
        world.Step(1);
        Expect.Equal(0, world.Room.GetChildren().OfType<SpokenLine>().Count());
    }

    /// <summary>A game that names no file for such words refuses them, and a thing that does not stand in the room cannot say any.</summary>
    [Check]
    public void WordsAreRefusedWithNoStyleOrFromOutsideTheRoom()
    {
        using StandInWorld world = WorldWith(out StandInEnemy speaker);
        using var outsider = new Node2D { Name = "Outsider" };
        Expect.Throws<InvalidOperationException>(() => world.Room.Say(outsider, "boo", updates: 3));
        world.Definition.SpokenLineFile = "";
        Expect.Throws<InvalidOperationException>(() => world.Room.Say(speaker, "boo", updates: 3));
    }

    /// <summary>A choice among several lines never gives the same one twice running, gives every one in time, and is the same each time it is begun the same.</summary>
    [Check]
    public void AChoiceAmongLinesNeverSaysTheSameOneTwiceRunning()
    {
        string[] lines = ["a", "b", "c"];
        var choice = new LineChoice(lines, new LookChance("room", "speaker"));
        var again = new LineChoice(lines, new LookChance("room", "speaker"));
        var said = new HashSet<string>();
        string last = "";
        for (int draw = 0; draw < 200; draw++)
        {
            string next = choice.Next();
            Expect.False(next == last, $"\"{next}\" was said twice running, at draw {draw}");
            Expect.Equal(next, again.Next());
            said.Add(last = next);
        }

        Expect.Equal(3, said.Count);
        var only = new LineChoice(["a"], new LookChance("room", "speaker"));
        Expect.Equal("a a", $"{only.Next()} {only.Next()}");
        Expect.Throws<InvalidOperationException>(() => new LineChoice([], new LookChance("room", "speaker")).Next());
    }
}
