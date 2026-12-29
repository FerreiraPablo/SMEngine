using Engine.Core;
using Engine.Input;

namespace Engine.Tests.Core;

/// <summary>Checks of a conversation (<see cref="ConversationMode"/>), had in the stand-in game.</summary>
public sealed class ConversationChecks
{
    /// <summary>The conversation's file: what is said once the two have met, and before it what is said the first time, which records that they have.</summary>
    private const string Smith = """
        {
          "again": { "when": { "fact_recorded": "met_smith" }, "lines": ["ask"] },
          "first": { "lines": ["hello", "tagged"], "portrait": "", "records": ["met_smith"] }
        }
        """;

    /// <summary>A stand-in game with a style for conversations, the conversation, and words with a tag among them.</summary>
    private static StandInGame Game()
    {
        var game = new StandInGame();
        game.Assets.With("ui/conversation.json", """
            {
              "font": "", "box_x": 8, "box_y": 8, "box_width": 200, "box_height": 48, "box_colour": "#000000",
              "portrait_x": 12, "portrait_y": 12, "words_x": 64, "words_y": 16,
              "updates_per_letter": 2, "letter_sound": "", "letters_per_sound": 1
            }
            """);
        game.Assets.With("conversations/smith.json", Smith);
        game.Assets.With("languages/english.json", """{ "hello": "HELLO", "ask": "REALLY?", "tagged": "SO[wait 5] IT IS" }""");
        game.Definition.ConversationFile = "ui/conversation.json";
        return game;
    }

    /// <summary>Asked for, it takes control after the update, says the first part whose condition holds line by line, records its facts and hands back to play.</summary>
    [Check]
    public void AConversationIsSaidLineByLineAndRecordsItsFacts()
    {
        using StandInGame game = Game();
        game.Step(2);
        GameMode play = game.Mode;

        game.Session.RequestConversation("conversations/smith.json");
        game.Step(1);
        var said = game.Mode as ConversationMode;
        Expect.True(said is not null, $"the mode is {game.Mode.GetType().Name}");
        Expect.Equal("hello", said!.Line);
        Expect.False(said.LineIsShown);

        game.Press(GameAction.Confirm);
        Expect.True(said.LineIsShown, "a press shows the line whole");
        Expect.Equal("hello", said.Line);

        game.Press(GameAction.Confirm);
        Expect.Equal("tagged", said.Line);
        game.Press(GameAction.Confirm);
        Expect.False(game.Session.Progress.Has("met_smith"), "nothing is recorded before the last line is gone on from");

        game.Press(GameAction.Confirm);
        Expect.True(ReferenceEquals(play, game.Mode), $"the mode is {game.Mode.GetType().Name}");
        Expect.True(game.Session.Progress.Has("met_smith"));
    }

    /// <summary>What is said is chosen by the parts' conditions as the conversation opens.</summary>
    [Check]
    public void WhatIsSaidIsChosenByACondition()
    {
        using StandInGame game = Game();
        game.Step(2);
        game.Session.Progress.Record("met_smith");

        game.Session.RequestConversation("conversations/smith.json");
        game.Step(1);

        Expect.Equal("ask", (game.Mode as ConversationMode)?.Line);
    }

    /// <summary>A shopkeeper who asks: one part that ends in three answers, of which one is offered only once a fact is recorded.</summary>
    private const string Keeper = """
        {
          "ask":    { "lines": ["hello"], "answers": ["buy", "secret", "leave"] },
          "buy":    { "answer": "yes", "lines": ["ask"], "tells": "shop" },
          "secret": { "answer": "psst", "when": { "fact_recorded": "knows_secret" }, "lines": ["ask"] },
          "leave":  { "answer": "no", "lines": ["ask"], "does": "effects/gift.json", "then": "after" },
          "after":  { "answer": "unused", "lines": ["hello"], "records": ["left_politely"] }
        }
        """;

    /// <summary>The stand-in game with the shopkeeper's conversation, opened and its one line gone on from, so that its answers are listed.</summary>
    private static StandInGame Asked(out ConversationMode said)
    {
        StandInGame game = Game();
        game.Assets.With("conversations/keeper.json", Keeper);
        game.Assets.With("effects/gift.json", """{ "expands": { "coins": 50 }, "adds": { "coins": 5 } }""");
        game.Assets.With("languages/english.json", """{ "hello": "HELLO", "ask": "REALLY?", "yes": "YES", "no": "NO", "psst": "PSST", "unused": "-" }""");
        game.Step(2);
        game.Session.RequestConversation("conversations/keeper.json");
        game.Step(1);
        said = game.Mode as ConversationMode ?? throw new CheckFailedException($"the mode is {game.Mode.GetType().Name}");
        game.Press(GameAction.Confirm);
        game.Press(GameAction.Confirm);
        return game;
    }

    /// <summary>A part that ends in answers lists those whose conditions hold; up and down move among them, and the one confirmed is said.</summary>
    [Check]
    public void APartThatEndsInAnswersOffersThemAndSaysTheOneChosen()
    {
        using StandInGame game = Asked(out ConversationMode said);
        Expect.True(said.Answers.SequenceEqual(["yes", "no"]), $"the answers are {string.Join(", ", said.Answers)}");
        Expect.Equal(0, said.Chosen);

        game.Press(GameAction.Down);
        Expect.Equal(1, said.Chosen);
        game.Press(GameAction.Down);
        Expect.Equal(0, said.Chosen);
        game.Press(GameAction.Up);
        Expect.Equal(1, said.Chosen);

        game.Press(GameAction.Confirm);
        Expect.Equal(0, said.Answers.Count);
        Expect.Equal("ask", said.Line);
        Expect.True(ReferenceEquals(said, game.Mode));
    }

    /// <summary>A part does an item's effect as it ends, and goes on to the part it names, whose facts are recorded as that one ends.</summary>
    [Check]
    public void APartDoesItsEffectAsItEndsAndGoesOnToThePartItNames()
    {
        using StandInGame game = Asked(out ConversationMode said);
        GameMode play = said.Keeps ?? throw new CheckFailedException("the conversation keeps no play");
        game.Press(GameAction.Down);
        game.Press(GameAction.Confirm);
        Expect.Equal(0, game.Session.Player.Inventory.Amount("coins"));

        game.Press(GameAction.Confirm);
        game.Press(GameAction.Confirm);
        Expect.Equal(5, game.Session.Player.Inventory.Amount("coins"));
        Expect.Equal("hello", said.Line);
        Expect.False(game.Session.Progress.Has("left_politely"));

        game.Press(GameAction.Confirm);
        game.Press(GameAction.Confirm);
        Expect.True(game.Session.Progress.Has("left_politely"));
        Expect.True(ReferenceEquals(play, game.Mode), $"the mode is {game.Mode.GetType().Name}");
    }

    /// <summary>A part tells the game its word as it ends, and the mode the game gives for it takes control when the conversation is over.</summary>
    [Check]
    public void APartTellsTheGameItsWordAndTheGamesModeFollowsTheConversation()
    {
        using StandInGame game = Asked(out ConversationMode said);
        var shop = new StandInMode();
        game.Definition.WhenTold = (_, word) => word == "shop" ? shop : null;

        game.Press(GameAction.Confirm);
        Expect.Equal(0, game.Definition.Told.Count);
        game.Press(GameAction.Confirm);
        game.Press(GameAction.Confirm);

        Expect.True(game.Definition.Told.SequenceEqual(["shop"]));
        Expect.True(ReferenceEquals(shop, game.Mode), $"the mode is {game.Mode.GetType().Name}");
    }

    /// <summary>An answer offered once a fact is recorded is listed with the others then.</summary>
    [Check]
    public void AnAnswerIsOfferedOnlyWhileItsConditionHolds()
    {
        using StandInGame game = Game();
        game.Assets.With("conversations/keeper.json", Keeper);
        game.Assets.With("languages/english.json", """{ "hello": "HELLO", "ask": "REALLY?", "yes": "YES", "no": "NO", "psst": "PSST", "unused": "-" }""");
        game.Step(2);
        game.Session.Progress.Record("knows_secret");
        game.Session.RequestConversation("conversations/keeper.json");
        game.Step(1);
        var said = game.Mode as ConversationMode ?? throw new CheckFailedException($"the mode is {game.Mode.GetType().Name}");
        game.Press(GameAction.Confirm);
        game.Press(GameAction.Confirm);

        Expect.True(said.Answers.SequenceEqual(["yes", "psst", "no"]), $"the answers are {string.Join(", ", said.Answers)}");
    }

    /// <summary>A game that names no style for conversations refuses one asked for.</summary>
    [Check]
    public void AConversationWithNoStyleNamedIsRefused()
    {
        using StandInGame game = Game();
        game.Definition.ConversationFile = "";
        game.Step(2);

        game.Session.RequestConversation("conversations/smith.json");

        Expect.Throws<InvalidOperationException>(() => game.Step(1));
    }
}
