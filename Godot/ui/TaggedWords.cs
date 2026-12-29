namespace Engine.Ui;

/// <summary>
/// Words with tags in them, parted into the words shown and the tags. A tag is written in square brackets, its name
/// and then what it is given: <c>HELLO.[wait 30] WHO ARE YOU?</c>. Two square brackets together, <c>[[</c>, are one
/// shown. Braces are left as they are: they are the words' own places for what is filled in.
/// </summary>
public static class TaggedWords
{
    /// <summary>The words shown and the tags among them.</summary>
    /// <param name="words">The words as they are written.</param>
    /// <exception cref="FormatException">A tag is not closed, or has no name.</exception>
    public static (string Text, IReadOnlyList<TypingMark> Marks) Parse(string words)
    {
        ArgumentNullException.ThrowIfNull(words);
        var text = new System.Text.StringBuilder(words.Length);
        var marks = new List<TypingMark>();
        for (int index = 0; index < words.Length; index++)
        {
            if (words[index] != '[')
            {
                text.Append(words[index]);
                continue;
            }

            if (index + 1 < words.Length && words[index + 1] == '[')
            {
                text.Append('[');
                index++;
                continue;
            }

            int close = words.IndexOf(']', index);
            if (close < 0)
                throw new FormatException($"The tag that begins \"{words[index..]}\" is not closed.");
            string[] parts = words[(index + 1)..close].Split(' ', 2, StringSplitOptions.TrimEntries);
            if (parts[0].Length == 0)
                throw new FormatException($"A tag in \"{words}\" has no name.");
            marks.Add(new TypingMark(text.Length, parts[0], parts.Length > 1 ? parts[1] : ""));
            index = close;
        }

        return (text.ToString(), marks);
    }
}
