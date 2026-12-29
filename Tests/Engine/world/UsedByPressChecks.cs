using Engine.Input;
using Engine.World;
using Godot;

namespace Engine.Tests.World;

/// <summary>Checks of a trigger used by a press (<see cref="Trigger.UsedBy"/>).</summary>
public sealed class UsedByPressChecks
{
    /// <summary>An open room with a floor whose top is at pixel 80.</summary>
    private static readonly string[] OpenRoom = [.. Enumerable.Repeat(new string('.', 32), 5), new string('#', 32)];

    /// <summary>A thing used by a press that has a prompt has it shown while the player stands where a press would use it, and beside the thing.</summary>
    [Check]
    public void ThePromptOfAThingUsedByAPressShowsWhileThePlayerIsInReach()
    {
        using var world = new StandInWorld(OpenRoom).StartAt(100, 80);
        world.Assets.With("languages/english.json", """{ "pull": "PULL" }""");
        var zone = world.Place(new CameraZone { Name = "Zone", ToldAtSetup = "close" }, 300, 0);
        Trigger lever = world.Place(
            new Trigger { Name = "Lever", Size = new Vector2I(32, 40), UsedBy = GameAction.Up.Name, Prompt = "pull", Target = new NodePath("../Zone"), What = "open" }, 84, 40);
        Trigger far = world.Place(
            new Trigger { Name = "Far", Size = new Vector2I(32, 40), UsedBy = GameAction.Up.Name, Prompt = "pull", Target = new NodePath("../Zone"), What = "open" }, 300, 40);
        world.Setup();
        world.StepUntilLanded();
        var lettering = Engine.Ui.MessageLettering.From(new Engine.Values.MessageLetteringData { Width = 100, Margin = 4 });
        var prompt = new Engine.Ui.UsePrompt { Rise = 4, WithoutController = action => null };
        try
        {
            Expect.True(lever.Prompts(world.Room));
            Expect.False(far.Prompts(world.Room));
            Expect.True(ReferenceEquals(lever, world.Room.PromptedBy));
            prompt.Refresh(world.Session, world.Room, lettering);
            Expect.True(prompt.Visible);
            Expect.Equal("pull", prompt.Words);
            Expect.Equal("", prompt.Glyph);
            Expect.Equal(world.Room.Position + new Vector2(100, 36), prompt.Position);

            // In the air they are in reach of nothing to use, and no prompt shows.
            world.Press(GameAction.Jump);
            world.Step(2, GameAction.Jump);
            Expect.False(lever.Prompts(world.Room));
            prompt.Refresh(world.Session, world.Room, lettering);
            Expect.False(prompt.Visible);
            Expect.Equal(null, prompt.Shown);
        }
        finally
        {
            prompt.Free();
        }
    }

    /// <summary>Standing in it does nothing; the press of its action tells its target, each time it is pressed.</summary>
    [Check]
    public void ATriggerUsedByAPressTellsItsTargetAtEachPress()
    {
        using var world = new StandInWorld(OpenRoom).StartAt(100, 80);
        var zone = world.Place(new CameraZone { Name = "Zone", ToldAtSetup = "close" }, 300, 0);
        world.Place(new Trigger { Name = "Lever", Size = new Vector2I(32, 40), UsedBy = GameAction.Up.Name, Target = new NodePath("../Zone"), What = "open" }, 84, 40);
        world.Setup();

        world.Step(5);
        Expect.False(zone.IsOpen, "standing in it alone uses nothing");

        world.Press(GameAction.Up);
        Expect.True(zone.IsOpen, "the press uses it");

        zone.Triggered("close");
        world.Step(2);
        world.Press(GameAction.Up);
        Expect.True(zone.IsOpen, "and uses it again");
    }

    /// <summary>The press of its action away from it uses nothing.</summary>
    [Check]
    public void APressAwayFromItUsesNothing()
    {
        using var world = new StandInWorld(OpenRoom).StartAt(100, 80);
        var zone = world.Place(new CameraZone { Name = "Zone", ToldAtSetup = "close" }, 300, 0);
        world.Place(new Trigger { Name = "Lever", Size = new Vector2I(32, 40), UsedBy = GameAction.Up.Name, Target = new NodePath("../Zone"), What = "open" }, 300, 40);
        world.Setup();

        world.Step(5);
        world.Press(GameAction.Up);

        Expect.False(zone.IsOpen);
    }

    /// <summary>One with a conversation to start asks the session for it as it is used.</summary>
    [Check]
    public void ATriggerUsedStartsItsConversation()
    {
        using var world = new StandInWorld(OpenRoom).StartAt(100, 80);
        world.Place(new Trigger { Name = "Smith", Size = new Vector2I(32, 40), UsedBy = GameAction.Up.Name, Says = "conversations/smith.json" }, 84, 40);
        world.Setup();

        world.Step(5);
        Expect.Equal(null, world.Session.TakeConversation());

        world.Press(GameAction.Up);
        Expect.Equal("conversations/smith.json", world.Session.TakeConversation());
    }
}
