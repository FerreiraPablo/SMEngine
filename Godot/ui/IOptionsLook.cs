using Engine.Input;

namespace Engine.Ui;

/// <summary>
/// The look a page of a menu of settings is drawn in: the menu decides what is on a page and what the player's presses do,
/// and its look how the page shows. A game gives the looks its menus have.
/// </summary>
public interface IOptionsLook
{
    /// <summary>Lays out <paramref name="page"/> with <paramref name="rows"/>, its rows and the row it is left by, the cursor on <paramref name="row"/>.</summary>
    /// <param name="page">Its heading, its notice and where its rows stand; its own rows are not read from it.</param>
    /// <param name="rows">Every row shown, the one the page is left by last where it has one.</param>
    /// <param name="row">Which of those rows, the first being 0.</param>
    void Show(OptionsPage page, IReadOnlyList<OptionsRow> rows, int row);

    /// <summary>Shows each row's setting as it now stands, and whether it is held.</summary>
    void ShowValues();

    /// <summary>Puts the cursor on <paramref name="row"/>.</summary>
    /// <param name="row">Which of the rows shown, the first being 0; it is brought into view where it is not.</param>
    void Choose(int row);

    /// <summary>Plays one update of the look, with <paramref name="row"/> chosen.</summary>
    /// <param name="row">The row the cursor is on, by which a picture of the game may show what the row changes.</param>
    void Step(int row);

    /// <summary>The row the pointer stands on, of those that show, if any.</summary>
    /// <param name="pointer">The update's pointer, which may be nowhere.</param>
    /// <returns>The row, the page's first being 0; null for none.</returns>
    int? RowAt(Pointer pointer);

    /// <summary>Whether the page has more rows than show at once, so that it moves through them as the cursor does.</summary>
    bool Scrolls { get; }

    /// <summary>Flashes <paramref name="row"/>, a tap's showing that it was taken.</summary>
    /// <param name="row">Which of the rows shown, the first being 0.</param>
    void Flash(int row);
}
