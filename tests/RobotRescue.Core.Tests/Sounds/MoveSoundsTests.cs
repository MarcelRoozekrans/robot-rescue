using RobotRescue.Core.Puzzles;
using RobotRescue.Core.Sounds;

namespace RobotRescue.Core.Tests.Sounds;

public class MoveSoundsTests
{
    private static (MoveResult Result, IReadOnlyList<GameSound> Sounds) Move(string[] rows, Direction direction)
    {
        var def = PuzzleDefinition.Parse(rows);
        var result = PuzzleRules.TryMove(def, def.StartState, direction);
        return (result, MoveSounds.For(result));
    }

    [Fact]
    public void A_push_plays_the_push_sound_once()
    {
        var (_, sounds) = Move(["@$.R"], Direction.Right);

        Assert.Equal([GameSound.Push], sounds);
    }

    [Fact]
    public void A_step_onto_a_button_that_opens_a_door_plays_the_door_sound_once()
    {
        var (result, sounds) = Move(["@1a.R"], Direction.Right);

        Assert.True(result.OpenedDoor);
        Assert.Equal([GameSound.Door], sounds);
    }

    [Fact]
    public void A_push_onto_a_button_plays_both_the_push_and_the_door_sound()
    {
        var (_, sounds) = Move(["@$1a.R"], Direction.Right);

        Assert.Equal([GameSound.Push, GameSound.Door], sounds);
    }

    [Fact]
    public void A_rescue_plays_the_rescue_sound_once()
    {
        var (_, sounds) = Move(["@R"], Direction.Right);

        Assert.Equal([GameSound.Rescue], sounds);
    }

    [Fact]
    public void A_blocked_move_plays_no_sound()
    {
        var (result, sounds) = Move(["@#R"], Direction.Right);

        Assert.Equal(MoveOutcome.Blocked, result.Outcome);
        Assert.Empty(sounds);
    }

    [Fact]
    public void A_blocked_push_plays_no_sound()
    {
        var (_, sounds) = Move(["@$#", "R.."], Direction.Right);

        Assert.Empty(sounds);
    }

    [Fact]
    public void A_plain_step_plays_no_sound()
    {
        var (_, sounds) = Move(["@.R"], Direction.Right);

        Assert.Empty(sounds);
    }

    [Fact]
    public void Leaving_a_button_closes_the_door_without_a_sound()
    {
        var def = PuzzleDefinition.Parse(["@1a.R"]);
        var onButton = PuzzleRules.TryMove(def, def.StartState, Direction.Right).State;

        var back = PuzzleRules.TryMove(def, onButton, Direction.Left);

        Assert.False(back.OpenedDoor);
        Assert.Empty(MoveSounds.For(back));
    }

    [Fact]
    public void A_door_that_was_already_open_does_not_play_again()
    {
        var def = PuzzleDefinition.Parse(["@$1a.R", "......"]);
        var pushed = PuzzleRules.TryMove(def, def.StartState, Direction.Right).State;

        var step = PuzzleRules.TryMove(def, pushed, Direction.Down);

        Assert.False(step.OpenedDoor);
    }

    [Fact]
    public void Each_sound_has_a_lower_case_file_name()
    {
        Assert.Equal(["push", "door", "rescue"], Enum.GetValues<GameSound>().Select(MoveSounds.FileName));
    }
}

public class SoundFileTests
{
    private static readonly string Folder = Path.Combine(RobotRescue.Core.Tests.Translations.RepoPaths.Root, "game", "assets", "sounds");

    [Fact]
    public void Every_sound_has_exactly_one_file_in_the_sounds_folder()
    {
        foreach (var sound in Enum.GetValues<GameSound>())
        {
            var files = new[] { "ogg", "wav", "mp3" }
                .Select(ext => Path.Combine(Folder, $"{MoveSounds.FileName(sound)}.{ext}"))
                .Where(File.Exists)
                .ToList();

            Assert.True(files.Count == 1, $"{sound}: expected one file, found {files.Count}");
        }
    }

    [Fact]
    public void Every_wav_sound_lasts_at_most_one_second()
    {
        foreach (var file in Directory.GetFiles(Folder, "*.wav"))
        {
            using var reader = new BinaryReader(File.OpenRead(file));
            reader.ReadBytes(22);
            var channels = reader.ReadInt16();
            var rate = reader.ReadInt32();
            reader.ReadBytes(6);
            var bits = reader.ReadInt16();
            var dataBytes = new FileInfo(file).Length - 44;

            var seconds = dataBytes / (double)(rate * channels * bits / 8);

            Assert.True(seconds <= 1.0, $"{Path.GetFileName(file)} lasts {seconds:0.00} s");
        }
    }
}
