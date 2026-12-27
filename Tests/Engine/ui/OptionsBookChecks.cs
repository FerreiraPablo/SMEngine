using Engine.Input;
using Engine.Ui;

namespace Engine.Tests.Ui;

/// <summary>Checks of the pages of a menu of settings, and of the ways back from them.</summary>
public sealed class OptionsBookChecks
{
    /// <summary>Going back from a page comes to the row that opened it.</summary>
    [Check]
    public void GoingBackComesToTheRowThatOpenedThePage()
    {
        OptionsBook book = Of(Page("first", null, Row("one"), Row("two", opens: "second")), Page("second", "first", Row("three")));
        book.Show(1);
        book.Back();
        Expect.Equal("0 1", $"{book.Page} {book.Row}");
    }

    /// <summary>A page no row opens says which row going back from it comes to.</summary>
    [Check]
    public void APageNoRowOpensGoesBackToTheRowItSays()
    {
        OptionsBook book = Of(Page("first", null, Row("one"), Row("two")), Page("found", "first", Row("three")) with { BackTo = 1 });
        book.Show(1);
        book.Back();
        Expect.Equal("0 1", $"{book.Page} {book.Row}");
    }

    /// <summary>A page no row opens that says no row is an error as it is gone back from, as where the name a row opens is mistyped.</summary>
    [Check]
    public void APageNoRowOpensThatSaysNoneIsAnError()
    {
        OptionsBook book = Of(Page("first", null, Row("one", opens: "secnod")), Page("second", "first", Row("two")));
        book.Show(1);
        Expect.Throws<InvalidOperationException>(book.Back);
    }

    private static OptionsBook Of(params OptionsPage[] pages) => new(new NoLook(), () => pages)
    {
        LeaveWords = static _ => null, IsFirst = static page => page == 0, Moved = static () => { }, Taken = static () => { },
    };

    private static OptionsPage Page(string name, string? within, params OptionsRow[] rows) => new(name, name, rows, within);

    private static OptionsRow Row(string name, string? opens = null) => new(name, static () => "", Opens: opens);

    /// <summary>A look that shows nothing.</summary>
    private sealed class NoLook : IOptionsLook
    {
        public bool Scrolls => false;

        public void Show(OptionsPage page, IReadOnlyList<OptionsRow> rows, int row)
        {
        }

        public void ShowValues()
        {
        }

        public void Choose(int row)
        {
        }

        public void Step(int row)
        {
        }

        public int? RowAt(Pointer pointer) => null;

        public void Flash(int row)
        {
        }
    }
}
