using Godot;

namespace Engine.Content;

public sealed partial class ContentLibrary
{
    /// <summary>What a list of a sound's layers' files is named: the sound's own name with this in place of its ending.</summary>
    public const string SoundLayersEnding = ".layers.json";

    /// <summary>What a piece of music written as its notes is named: the piece's own name with this in place of its ending.</summary>
    public const string MusicNotesEnding = ".notes.json";

    /// <summary>The folder of the instruments music written as its notes is played on, each a WAV file by its name, with what else is told of it (<see cref="InstrumentData"/>) beside it.</summary>
    public const string InstrumentFolder = "instruments";

    /// <summary>The ending of a player's own track for a piece of music given as a WAV file.</summary>
    public const string WavEnding = ".wav";

    /// <summary>
    /// The forms a player's own track for a piece of music may be in beside a WAV file, as the game gives them
    /// (<see cref="Core.GameDefinition.PlayersTrackForms"/>); none until the game's session gives them.
    /// </summary>
    public IReadOnlyList<PlayersTrackForm> PlayersTrackForms { get; set; } = [];

    /// <summary>The endings a player's own track for a piece of music is found by, beside it (<see cref="LoadMusic"/>).</summary>
    private IEnumerable<string> PlayersTrackEndings => [.. PlayersTrackForms.Select(form => form.Ending), WavEnding, MusicNotesEnding];

    /// <summary>Whether a player's own track lies beside the music at <paramref name="path"/>, played in its place (<see cref="LoadMusic"/>).</summary>
    /// <param name="path">The music's path in the tree, by its own file's name.</param>
    public bool HasPlayersTrack(string path) => PlayersTrackEndings.Any(ending => Has(Path.ChangeExtension(path, ending)));

    /// <summary>Whether an Ogg Vorbis file is read as looping.</summary>
    private enum OggLoop
    {
        /// <summary>From the frame its comments give, and not at all where they give none: a sound effect's own file says.</summary>
        AsItsFileSays,

        /// <summary>From the frame its comments give, or from its start where they give none.</summary>
        Always,

        /// <summary>Not at all, whatever its comments give.</summary>
        Never,
    }

    /// <summary>
    /// How Godot's loader reads a player's WAV file: its frames as they are, uncompressed and untouched, and its loop
    /// as its loop marker gives it, none where it has none. The keys are those of Godot's importer of WAV files.
    /// </summary>
    private static readonly Godot.Collections.Dictionary WavAsItIs = new()
    {
        ["compress/mode"] = 0,
        ["edit/loop_mode"] = 0,
        ["edit/trim"] = false,
        ["edit/normalize"] = false,
        ["force/8_bit"] = false,
        ["force/mono"] = false,
        ["force/max_rate"] = false,
    };

    /// <summary>
    /// The sound at <paramref name="path"/>, an Ogg Vorbis file. One that says in its comments where it loops from
    /// (<see cref="OggVorbisHeaders.LoopStart"/>) plays to its end and goes on from there, over and over. A sound of
    /// several layers, each looping on its own (an old game's channels), is played as all of them together: its first
    /// layer is the file at the path and the rest lie beside it numbered before its ending, or, where the sound shares
    /// layers with another, it is a list of its layers' files in place of the file (<see cref="SoundLayersEnding"/>),
    /// so that each layer is kept once however many sounds play it.
    /// </summary>
    /// <param name="path">The sound's path in the tree, ending ".ogg" though it is a list of layers.</param>
    /// <returns>A new stream; the library keeps none.</returns>
    public AudioStream LoadSound(string path)
    {
        IReadOnlyList<string> files = LayersOf(path);
        if (files.Count == 1)
            return ReadOggVorbis(files[0], OggLoop.AsItsFileSays);
        AudioStream[] layers = [.. files.Select(file => ReadOggVorbis(file, OggLoop.AsItsFileSays))];
        var together = new AudioStreamSynchronized { StreamCount = layers.Length };
        for (int layer = 0; layer < layers.Length; layer++)
        {
            together.SetSyncStream(layer, layers[layer]);
            together.SetSyncStreamVolume(layer, 0);
        }

        return together;
    }

    /// <summary>
    /// The music at <paramref name="path"/>, an Ogg Vorbis file, looping where <paramref name="loops"/> says: the game
    /// says whether a piece loops, never its file, which a player may put their own in place of (#4781). Looping, it
    /// goes back from its end to the frame its comments give (<see cref="OggVorbisHeaders.LoopStart"/>), or to its
    /// start where they give none; played once, any loop its comments give is not read.
    /// <para>
    /// A player's own track for the piece, beside it and named as it is with another ending, is played in its place:
    /// a WAV file (<see cref="WavEnding"/>), the piece's notes (<see cref="MusicNotesEnding"/>) or a file of a form the
    /// game gives (<see cref="PlayersTrackForms"/>), the one that lies over the rest where several mods give one. Looping,
    /// a WAV file goes back to its loop marker, or its start where it has none, and notes to their start; played once, no
    /// loop is read. A form of the game's reads its own.
    /// </para>
    /// </summary>
    /// <param name="path">The music's path in the tree, by its own file's name.</param>
    /// <param name="loops">Whether it goes back from its end.</param>
    /// <returns>A new stream. The library keeps none, only the frames of a piece played from its notes, until what is laid over the tree changes.</returns>
    public AudioStream LoadMusic(string path, bool loops)
    {
        if (PlayersTrackOf(Path.ChangeExtension(path, null)) is not { } track)
            return ReadOggVorbis(path, loops ? OggLoop.Always : OggLoop.Never);
        if (track.EndsWith(MusicNotesEnding, StringComparison.Ordinal))
            return PlayNotes(track, loops);
        return PlayersTrackForms.FirstOrDefault(form => form.Ending == Path.GetExtension(track)) is { } form
            ? form.Read(track, ReadFile(track), loops)
            : ReadWav(track, loops);
    }

    /// <summary>
    /// The player's own track for the piece at <paramref name="stem"/>, its path with no ending; null where there is none.
    /// Where several mods give one, each of a form of its own, it is that of the one laid over the rest, as with any file.
    /// </summary>
    /// <param name="stem">The piece's path in the tree, with no ending.</param>
    /// <exception cref="ContentException">One mod gives two, over any other's: its own file is the one said to be wrong.</exception>
    private string? PlayersTrackOf(string stem)
    {
        string[] tracks = [.. PlayersTrackEndings.Select(ending => stem + ending).Where(Has).OrderBy(RankOf)];
        return tracks.Length > 1 && RankOf(tracks[0]) == RankOf(tracks[1])
            ? throw new ContentException(tracks[0], $"is one of two tracks its mod gives a piece of music, with {tracks[1]}; it is played from one.")
            : tracks.FirstOrDefault();
    }

    /// <summary>
    /// Plays every piece of music there is as its notes in the folder at <paramref name="folder"/> into its frames, which are
    /// kept (<see cref="LoadMusic"/>): so none is waited for as it is first heard, and one that cannot be played fails now.
    /// </summary>
    /// <param name="folder">The folder of the music.</param>
    /// <exception cref="ContentException">One cannot be played as it is written, or is one of two tracks its mod gives the piece.</exception>
    internal void PlayAllNotes(string folder)
    {
        foreach (string file in FilesWithin(folder).Where(file => file.EndsWith(MusicNotesEnding, StringComparison.Ordinal)))
        {
            string notes = $"{folder}/{file}";
            PlayersTrackOf(notes[..^MusicNotesEnding.Length]);
            PlayNotes(notes, loops: false).Dispose();
        }
    }

    /// <summary>
    /// The piece of music whose notes the file at <paramref name="file"/> gives, played on its instruments (<see
    /// cref="MusicNotes"/>): the file of the mod laid over the rest is read whole, as an audio file is, since one tune's notes
    /// on another's voices are neither.
    /// </summary>
    /// <param name="file">The file's path in the tree.</param>
    /// <param name="loops">Whether it goes back from its end to its start.</param>
    private AudioStreamWav PlayNotes(string file, bool loops)
    {
        string set = ForSet(file);
        if (!_textures.PlayedNotes.TryGetValue(set, out byte[]? heard))
        {
            (string text, string? folder) = _textures.Assets.LayersOf(set).Last();
            ContentException Wrong(Exception wrong, int line) => new(set, wrong.Message, wrong) { InMod = folder is null ? null : new ModPlace(folder, set, line) };
            try
            {
                var piece = new MusicNotesData();
                piece.Deserialize(text);
                heard = MusicNotes.Play(piece, ReadInstrument);
            }
            catch (Engine.Json.JsonReadException wrong)
            {
                throw Wrong(wrong, wrong.Line);
            }
            catch (MusicNotes.WrongException wrong)
            {
                throw Wrong(wrong, AssetTree.Reached(text, wrong.At).Line);
            }

            _textures.PlayedNotes[set] = heard;
        }

        return new AudioStreamWav
        {
            Format = AudioStreamWav.FormatEnum.Format16Bits,
            MixRate = MusicNotes.Rate,
            Stereo = true,
            Data = heard,
            LoopMode = loops ? AudioStreamWav.LoopModeEnum.Forward : AudioStreamWav.LoopModeEnum.Disabled,
            LoopEnd = heard.Length / (2 * sizeof(short)),
        };
    }

    /// <summary>The sample of the instrument named <paramref name="name"/>, held by its loop marker where it has one; null where there is none.</summary>
    /// <param name="name">The instrument's name, its file's in the folder of them.</param>
    private MusicNotes.Sample? ReadInstrument(string name)
    {
        string file = $"{InstrumentFolder}/{name}{WavEnding}", told = $"{InstrumentFolder}/{name}.json";
        if (!Has(file))
            return null;
        double decay = Has(told) ? Data<InstrumentData>(told).Decay ?? 0 : 0;
        if (decay is not (>= 0 and <= MusicNotes.Longest))
            throw _textures.Assets.Wrong(ForSet(told), "decay", $"has {decay} as \"decay\", which is from 0 to {MusicNotes.Longest}.");
        AudioStreamWav sound = AudioStreamWav.LoadFromBuffer(ReadFile(file), WavAsItIs)
            ?? throw new ContentException(file, "is not a WAV file the game can read.");
        if (sound.Format != AudioStreamWav.FormatEnum.Format16Bits || sound.Stereo)
            throw new ContentException(file, "is an instrument's sample, which is one channel of 16 bits.");
        float[] frames = [.. System.Runtime.InteropServices.MemoryMarshal.Cast<byte, short>(sound.Data).ToArray().Select(value => value / 32768f)];
        if (sound.LoopMode == AudioStreamWav.LoopModeEnum.Disabled)
            return new MusicNotes.Sample(frames, sound.MixRate, null, decay);
        if (sound.LoopMode != AudioStreamWav.LoopModeEnum.Forward)
            throw new ContentException(file, "loops backward or back and forth, where an instrument's sample is held by a loop that goes forward.");
        // The marker names the loop's last frame, and Godot's loader gives it as the file does.
        int end = Math.Min(sound.LoopEnd + 1, frames.Length);
        if (sound.LoopBegin < 0 || sound.LoopBegin >= end)
            throw new ContentException(file, $"loops from frame {sound.LoopBegin}, which is not before its loop's end, {end}.");
        return new MusicNotes.Sample(frames[..end], sound.MixRate, sound.LoopBegin, decay);
    }

    /// <summary>
    /// The files of the sound at <paramref name="path"/>, one for each of its layers: those of its list of layers, or
    /// else its own file and those numbered beside it.
    /// </summary>
    /// <param name="path">The sound's path in the tree.</param>
    private IReadOnlyList<string> LayersOf(string path)
    {
        string stem = Path.ChangeExtension(path, null);
        string list = stem + SoundLayersEnding;
        if (Has(list))
        {
            if (Has(path))
                throw new ContentException(path, $"is both a sound and the list of layers {list}; a sound is one or the other.");
            SoundLayersData layers = Data<SoundLayersData>(list);
            if (layers.Layers.Count == 0)
                throw new ContentException(list, "lists no layers.");
            return layers.Layers;
        }

        var files = new List<string> { path };
        for (int layer = 1; Has($"{stem}.{layer}{Path.GetExtension(path)}"); layer++)
            files.Add($"{stem}.{layer}{Path.GetExtension(path)}");
        return files;
    }

    /// <summary>The Ogg Vorbis sound at <paramref name="file"/>, looping as <paramref name="loop"/> says.</summary>
    /// <param name="file">The file's path in the tree.</param>
    /// <param name="loop">Whether it loops, and whether its comments have a say.</param>
    private AudioStreamOggVorbis ReadOggVorbis(string file, OggLoop loop)
    {
        (byte[] bytes, int sampleRate, long? loopStart) = OggVorbisOf(file);
        AudioStreamOggVorbis sound = AudioStreamOggVorbis.LoadFromBuffer(bytes)
            ?? throw new ContentException(file, "is not a sound the game can read.");
        if (loop == OggLoop.Never)
            return sound;
        if (loopStart is null && loop == OggLoop.Always)
        {
            sound.Loop = true;
            sound.LoopOffset = 0;
        }
        else if (loopStart is { } frame)
        {
            if (frame >= (long)Math.Round(sound.GetLength() * sampleRate))
                throw new ContentException(file, $"loops from frame {frame}, past its end.");
            sound.Loop = true;
            // Godot's player takes the loop's start in seconds and goes back to the frame that many seconds make,
            // rounded down: half a frame on, it is that frame whatever the rounding of the division.
            sound.LoopOffset = (frame + 0.5) / sampleRate;
        }

        return sound;
    }

    /// <summary>
    /// The WAV file at <paramref name="file"/>, where <paramref name="loops"/> going back from its loop marker's end to
    /// its start, or from its last frame to its first where it has no marker, and otherwise played once.
    /// </summary>
    /// <param name="file">The file's path in the tree.</param>
    /// <param name="loops">Whether it goes back from its end.</param>
    private AudioStreamWav ReadWav(string file, bool loops)
    {
        AudioStreamWav sound = AudioStreamWav.LoadFromBuffer(ReadFile(file), WavAsItIs)
            ?? throw new ContentException(file, "is not a WAV file the game can read.");
        if (!loops)
        {
            sound.LoopMode = AudioStreamWav.LoopModeEnum.Disabled;
            return sound;
        }

        if (sound.LoopMode != AudioStreamWav.LoopModeEnum.Disabled)
            return sound;
        int sampleBytes = sound.Format switch
        {
            AudioStreamWav.FormatEnum.Format8Bits => 1,
            AudioStreamWav.FormatEnum.Format16Bits => 2,
            _ => throw new ContentException(file, $"is read as {sound.Format}, not as the 8- or 16-bit frames a loop is counted in."),
        };
        sound.LoopMode = AudioStreamWav.LoopModeEnum.Forward;
        sound.LoopBegin = 0;
        // Godot's player goes back to the loop's start on reaching its end, a count of frames: the file's last.
        sound.LoopEnd = sound.Data.Length / (sampleBytes * (sound.Stereo ? 2 : 1));
        return sound;
    }
}
