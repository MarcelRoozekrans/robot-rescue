using System.Text.RegularExpressions;
using RobotRescue.Core.Levels;
using RobotRescue.Core.Localization;
using RobotRescue.Core.Station;

namespace RobotRescue.Core.Tests.Translations;

public class TranslationFileTests
{
    private static readonly string[] Languages = ["en", "nl"];

    private static PoFile Load(string language) => PoFile.Read(Path.Combine(RepoPaths.Translations, language + ".po"));

    [Fact]
    public void Dutch_and_English_files_exist_and_say_which_language_they_are()
    {
        foreach (var language in Languages)
        {
            Assert.Equal(language, Load(language).Language);
        }
    }

    [Fact]
    public void Both_languages_have_exactly_the_same_keys()
    {
        var english = Load("en").Entries.Keys.ToHashSet();
        var dutch = Load("nl").Entries.Keys.ToHashSet();

        var onlyEnglish = english.Except(dutch).Order().ToList();
        var onlyDutch = dutch.Except(english).Order().ToList();

        Assert.True(
            onlyEnglish.Count == 0 && onlyDutch.Count == 0,
            $"Only in en.po: [{string.Join(", ", onlyEnglish)}]. Only in nl.po: [{string.Join(", ", onlyDutch)}].");
        Assert.NotEmpty(english);
    }

    [Fact]
    public void No_key_is_defined_twice_in_a_file()
    {
        foreach (var language in Languages)
        {
            var file = Load(language);

            Assert.True(file.Duplicates.Count == 0, $"{language}.po repeats: {string.Join(", ", file.Duplicates)}");
        }
    }

    [Fact]
    public void No_translation_is_empty()
    {
        foreach (var language in Languages)
        {
            var empty = Load(language).Entries.Where(e => string.IsNullOrWhiteSpace(e.Value)).Select(e => e.Key).ToList();

            Assert.True(empty.Count == 0, $"{language}.po has empty texts for: {string.Join(", ", empty)}");
        }
    }

    [Fact]
    public void A_text_that_fills_in_a_value_does_so_in_both_languages()
    {
        var english = Load("en").Entries;
        var dutch = Load("nl").Entries;

        foreach (var key in english.Keys.Intersect(dutch.Keys))
        {
            Assert.True(
                Placeholders(english[key]).SequenceEqual(Placeholders(dutch[key])),
                $"{key} has different placeholders in en and nl.");
        }
    }

    [Fact]
    public void Every_text_is_one_short_sentence()
    {
        foreach (var language in Languages)
        {
            foreach (var (key, text) in Load(language).Entries)
            {
                Assert.True(text.Length <= 60, $"{language}: {key} is {text.Length} characters, the limit is 60.");
                Assert.False(Regex.IsMatch(text, @"[.!?]\s+\S"), $"{language}: {key} has more than one sentence.");
                Assert.DoesNotContain('\n', text);
            }
        }
    }

    [Fact]
    public void The_station_rooms_and_robots_have_a_name_in_every_language()
    {
        foreach (var language in Languages)
        {
            var keys = Load(language).Entries.Keys;
            foreach (var room in RobotRescue.Core.Station.StationRooms.Order)
            {
                Assert.Contains($"room.{room}", keys);
            }
            for (var i = 1; i <= 5; i++)
            {
                Assert.Contains($"robot.robot-{i}", keys);
            }
        }
    }

    [Fact]
    public void The_puzzle_files_only_use_robot_keys_that_have_a_name()
    {
        var keys = Load("en").Entries.Keys;

        foreach (var puzzle in RobotRescue.Core.Levels.HomeRockPuzzles.All)
        {
            Assert.Contains($"robot.{puzzle.RobotKey}", keys);
        }
    }

    private static List<string> Placeholders(string text) =>
        [.. Regex.Matches(text, @"\{[A-Za-z_]+\}|%[sd]").Select(m => m.Value).Order()];

    [Fact]
    public void Every_station_room_robot_and_place_has_a_name_in_both_languages()
    {
        var robots = HomeRockPuzzles.All.Select(p => p.RobotKey).Distinct().ToList();
        Assert.Equal(5, robots.Count);

        foreach (var language in Languages)
        {
            var entries = Load(language).Entries;
            foreach (var room in StationRooms.Order)
            {
                Assert.True(entries.ContainsKey(TranslationKeys.Room(room)), $"{language}: missing {TranslationKeys.Room(room)}");
            }
            foreach (var robot in robots)
            {
                Assert.True(entries.ContainsKey(TranslationKeys.Robot(robot)), $"{language}: missing {TranslationKeys.Robot(robot)}");
            }
            foreach (var place in RobotRescue.Core.Story.HomeRockStory.Places)
            {
                Assert.True(entries.ContainsKey(TranslationKeys.Place(place)), $"{language}: missing {TranslationKeys.Place(place)}");
            }
        }
    }

    [Fact]
    public void The_five_robots_have_their_story_names_the_same_in_both_languages()
    {
        string[] names = ["Blink", "Stack", "Pip", "Hook", "Hum"];

        foreach (var language in Languages)
        {
            var entries = Load(language).Entries;
            Assert.Equal(names, Enumerable.Range(1, 5).Select(i => entries[TranslationKeys.Robot($"robot-{i}")]));
        }
    }
}
