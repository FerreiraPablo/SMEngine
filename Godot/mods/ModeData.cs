using System.Threading;
using System.Threading.Tasks;
using Engine.Content;
using Engine.Json;
using Engine.Scripting;

namespace Engine.Mods;

/// <summary>A data file of the content read as a table, for code (#5242, <c>read_data</c>): its JSON read where it is read, and nowhere else.</summary>
public static class ModeData
{
    /// <summary>The data file <paramref name="path"/> of <paramref name="content"/>, as the mods switched on lay it, as a table: read once, and the same table given every time after.</summary>
    /// <param name="content">The game's content, any mods laid over it, which keeps the table once read.</param>
    /// <param name="path">Where the file lies in the assets tree, as "mode/logic.json".</param>
    /// <exception cref="ContentException">There is no such file, or it cannot be read.</exception>
    public static ModValue Read(ContentLibrary content, string path)
    {
        ArgumentNullException.ThrowIfNull(content);
        return content.Read(path, static text => Of(JsonValue.Parse(text)));
    }

    /// <summary>A value of JSON as code holds it: an object as a table by its names, an array as one from 1 on, and null as nil.</summary>
    /// <param name="value">What was parsed, whose own values are made so too.</param>
    private static ModValue Of(JsonValue value) => value switch
    {
        JsonObject named => ModValue.Of([.. named.Members.Select(member => new KeyValuePair<ModValue, ModValue>(ModValue.Of(member.Key), Of(member.Value)))]),
        JsonArray array => ModValue.Of([.. array.Items.Select((item, at) => new KeyValuePair<ModValue, ModValue>(ModValue.Of((double)(at + 1)), Of(item)))]),
        JsonText text => ModValue.Of(text.Value),
        JsonNumber number => ModValue.Of(number.Value),
        JsonBoolean truth => ModValue.Of(truth.Value),
        _ => ModValue.Nil,
    };
}
