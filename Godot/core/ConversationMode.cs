using Engine.Input;
using Engine.Ui;
using Engine.Values;
using Engine.World;
using Godot;

namespace Engine.Core;

/// <summary>
/// A conversation: what a character says, shown over play, which is kept beneath it and does not run. What is said is
/// the first part of the conversation's file whose condition holds as it opens (<see cref="ConversationPart"/>); where
/// none holds nothing is said, and play goes on. Each line is typed out in a box, with the one speaking pictured
/// beside it, as the game's style for conversations lays them out (<see cref="GameDefinition.ConversationFile"/>).
/// The confirm action shows a line being typed whole, and goes on from a line shown whole to the next. After the last,
/// the part does what it says (its facts, an item's effect, a word told to the game), and then: where it ends in
/// answers, those whose conditions hold are listed, up and down move among them, and confirm has the chosen one said;
/// where it names a part to go on to, that is said; and otherwise the conversation is over, and control goes back to
/// play, or to the mode the game gave for a word it was told (<see cref="GameDefinition.ConversationTold"/>).
/// </summary>
/// <remarks>
/// It is asked for of the session (<see cref="GameSession.RequestConversation"/>), as a trigger with one to start does
/// (<see cref="Trigger.Says"/>), and play gives it control once the update that asked for it has been played.
/// </remarks>
public partial class ConversationMode : GameMode
{
    /// <summary>The tag that pictures another speaker from where it stands in a line: <c>[portrait path]</c>, or with no path, none.</summary>
    public const string PortraitTag = "portrait";

    /// <summary>The play beneath, which control goes back to.</summary>
    private readonly PlayingMode _playing;

    /// <summary>The conversation's data file.</summary>
    private readonly string _file;

    /// <summary>What is said; null where no part's condition held.</summary>
    private ConversationPart? _part;

    /// <summary>Which of its lines is being said.</summary>
    private int _line = -1;

    /// <summary>The words, typed.</summary>
    private TypedText? _words;

    /// <summary>The picture of the one speaking.</summary>
    private TextureRect? _pictured;

    /// <summary>Every part of the conversation's file.</summary>
    private List<ConversationPart> _parts = [];

    /// <summary>The list the answers are shown in.</summary>
    private ChoiceList? _list;

    /// <summary>The answers being chosen among; none while a part is being said.</summary>
    private List<ConversationPart> _offered = [];

    /// <summary>The mode control goes to as the conversation ends, where the game gave one for a word it was told; null for play.</summary>
    private GameMode? _after;

    /// <summary>The words of the answers being chosen among, by name, in the order listed; none while a part is being said.</summary>
    public IReadOnlyList<string> Answers => [.. _offered.Select(answer => answer.Answer)];

    /// <summary>Which of the answers is marked, counted from nought.</summary>
    public int Chosen { get; private set; }

    /// <summary>A conversation laid over <paramref name="playing"/>.</summary>
    /// <param name="playing">The play it is had in, kept as it is meanwhile.</param>
    /// <param name="file">The conversation's data file, by its path in the assets tree.</param>
    public ConversationMode(PlayingMode playing, string file)
    {
        ArgumentNullException.ThrowIfNull(playing);
        ArgumentException.ThrowIfNullOrWhiteSpace(file);
        (_playing, _file) = (playing, file);
    }

    /// <inheritdoc/>
    public override GameMode? Keeps => _playing;

    /// <summary>The name of the words being said; empty where nothing is.</summary>
    public string Line => _part is not null && _line >= 0 && _line < _part.Lines.Length ? _part.Lines[_line] : "";

    /// <summary>The picture of the one speaking, by its path; empty for none.</summary>
    public string Portrait { get; private set; } = "";

    /// <summary>Whether all of the line being said is showing.</summary>
    public bool LineIsShown => _words is { IsDone: true };

    /// <inheritdoc/>
    protected override void Enter()
    {
        string styleFile = Session.Definition.ConversationFile;
        if (styleFile.Length == 0)
            throw new InvalidOperationException($"The conversation \"{_file}\" was asked for, and the game names no style for conversations (GameDefinition.ConversationFile).");
        ConversationStyleData style = Session.Content.Data<ConversationStyleData>(styleFile);
        _parts = ConversationPart.AllOf(Session.Content, _file);
        _part = _parts.FirstOrDefault(part => !part.IsAnswer && (part.When is null || part.When.IsTrue(_playing.Room)));
        if (_part is null)
            return;
        var layer = new ScreenLayer { Name = "Conversation", Layer = 6 };
        AddChild(layer);
        layer.AddChild(new ColorRect
        {
            Name = "Box", Position = new Vector2(style.BoxX, style.BoxY), Size = new Vector2(style.BoxWidth, style.BoxHeight), Color = Color.FromHtml(style.BoxColour),
        });
        _pictured = new TextureRect { Name = "Portrait", Position = new Vector2(style.PortraitX, style.PortraitY), TextureFilter = CanvasItem.TextureFilterEnum.Nearest };
        layer.AddChild(_pictured);
        _words = new TypedText
        {
            Name = "Words", Font = style.Font.Length > 0 ? LetterFont.Read(Session.Content, style.Font) : null, Position = new Vector2(style.WordsX, style.WordsY),
            UpdatesPerCharacter = style.UpdatesPerLetter, Sound = style.LetterSound, LettersPerSound = style.LettersPerSound, Marked = Do,
        };
        layer.AddChild(_words);
        _list = new ChoiceList { Name = "Answers", Font = _words.Font, Position = new Vector2(style.AnswersX ?? style.WordsX, style.AnswersY ?? style.WordsY), Visible = false };
        layer.AddChild(_list);
        Picture(_part.Portrait);
        SayNext();
    }

    /// <inheritdoc/>
    public override GameMode Step(GameInput input)
    {
        if (_part is null || _words is null)
            return _playing;
        if (_offered.Count > 0)
        {
            Choose(input);
            return this;
        }

        _words.Step(Session.Sounds);
        if (!input.WasPressed(GameAction.Confirm))
            return this;
        if (!_words.IsDone)
        {
            _words.ShowAll();
            return this;
        }

        return SayNext() ? this : EndPart(_part);
    }

    /// <summary>
    /// Does what <paramref name="part"/> does as its last line is gone on from, and goes on: to its answers, to the
    /// part it names, or out of the conversation.
    /// </summary>
    /// <param name="part">The part that has all been said.</param>
    /// <returns>The mode in control next.</returns>
    private GameMode EndPart(ConversationPart part)
    {
        foreach (string fact in part.Records)
            Session.Progress.Record(fact);
        if (part.Does.Length > 0)
            Actors.ItemEffect.Apply(Session.Content.Data<ItemEffectData>(part.Does), Session.Player.Inventory, Session.Progress);
        if (part.Tells.Length > 0)
            _after = Session.Definition.ConversationTold(_playing, part.Tells) ?? _after;

        _offered = [.. part.Answers.Select(Part).Where(answer => answer.When is null || answer.When.IsTrue(_playing.Room))];
        if (_offered.Count > 0)
        {
            Chosen = 0;
            ShowAnswers();
            return this;
        }

        if (part.Then.Length == 0)
            return _after ?? _playing;
        Say(Part(part.Then));
        return this;
    }

    /// <summary>Moves the mark among the answers at up and down, and has the marked one said at confirm.</summary>
    /// <param name="input">This update's input.</param>
    private void Choose(GameInput input)
    {
        if (input.WasPressed(GameAction.Confirm))
        {
            ConversationPart chosen = _offered[Chosen];
            _offered = [];
            (_list ?? throw new InvalidOperationException("The conversation has no list to show answers in.")).Visible = false;
            Say(chosen);
            return;
        }

        int moved = (input.WasPressed(GameAction.Down) ? 1 : 0) - (input.WasPressed(GameAction.Up) ? 1 : 0);
        if (moved == 0)
            return;
        Chosen = (Chosen + moved + _offered.Count) % _offered.Count;
        ShowAnswers();
    }

    /// <summary>Lists the answers being chosen among, the marked one marked.</summary>
    private void ShowAnswers()
    {
        ChoiceList list = _list ?? throw new InvalidOperationException("The conversation has no list to show answers in.");
        list.Present([.. _offered.Select(answer => Session.Text.Get(answer.Answer))], Chosen);
        list.Visible = true;
    }

    /// <summary>Begins saying <paramref name="part"/> from its first line, picturing who it says speaks, if it says.</summary>
    /// <param name="part">The part.</param>
    private void Say(ConversationPart part)
    {
        (_part, _line) = (part, -1);
        if (part.Portrait.Length > 0)
            Picture(part.Portrait);
        SayNext();
    }

    /// <summary>The part of the conversation's file named <paramref name="name"/>.</summary>
    private ConversationPart Part(string name) =>
        _parts.Find(part => part.ResourceName == name) ?? throw new InvalidOperationException($"The conversation \"{_file}\" has no part named \"{name}\".");

    /// <summary>Begins typing the next line, where there is one.</summary>
    /// <returns>Whether there was one.</returns>
    private bool SayNext()
    {
        ConversationPart part = _part ?? throw new InvalidOperationException("Nothing is being said.");
        if (_line + 1 >= part.Lines.Length)
            return false;
        _line++;
        (string text, IReadOnlyList<TypingMark> marks) = TaggedWords.Parse(Session.Text.Get(part.Lines[_line]));
        (_words ?? throw new InvalidOperationException("The conversation has no words to type in.")).Type(text, marks);
        return true;
    }

    /// <summary>Does a tag of the words that is the conversation's own.</summary>
    /// <param name="mark">The tag.</param>
    /// <exception cref="FormatException">It is none the conversation knows.</exception>
    private void Do(TypingMark mark)
    {
        if (mark.Tag != PortraitTag)
            throw new FormatException($"The line \"{Line}\" of \"{_file}\" has the tag \"{mark.Tag}\", which is none of {TypedText.WaitTag}, {TypedText.PaceTag}, {PortraitTag}.");
        Picture(mark.Value);
    }

    /// <summary>Pictures the one speaking.</summary>
    /// <param name="portrait">Their picture, by its path in the assets tree; empty for none.</param>
    private void Picture(string portrait)
    {
        Portrait = portrait;
        (_pictured ?? throw new InvalidOperationException("The conversation has nowhere to picture who speaks.")).Texture =
            portrait.Length > 0 ? Session.Content.LoadTexture(portrait) : null;
    }
}
