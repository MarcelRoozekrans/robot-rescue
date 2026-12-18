using RobotRescue.Core.Localization;

namespace RobotRescue.Core.Tests.Translations;

public class LanguageChoiceTests
{
    [Fact]
    public void English_and_Dutch_are_supported_and_English_is_the_default()
    {
        Assert.Equal(["en", "nl"], Languages.Supported);
        Assert.Equal("en", Languages.Default);
    }

    [Theory]
    [InlineData("nl", "nl")]
    [InlineData("nl_NL", "nl")]
    [InlineData("nl-BE", "nl")]
    [InlineData("NL", "nl")]
    [InlineData("en", "en")]
    [InlineData("en_GB", "en")]
    [InlineData("de_DE", "en")]
    [InlineData("", "en")]
    [InlineData(null, "en")]
    public void The_device_language_picks_a_supported_language(string? device, string expected)
    {
        Assert.Equal(expected, Languages.Resolve(saved: null, device));
    }

    [Fact]
    public void A_language_the_player_chose_wins_over_the_device_language()
    {
        Assert.Equal("en", Languages.Resolve(saved: "en", device: "nl_NL"));
        Assert.Equal("nl", Languages.Resolve(saved: "nl", device: "en_US"));
    }

    [Fact]
    public void A_saved_language_that_is_no_longer_supported_falls_back_to_the_device_language()
    {
        Assert.Equal("nl", Languages.Resolve(saved: "fr", device: "nl_NL"));
        Assert.Equal("en", Languages.Resolve(saved: "fr", device: "de"));
    }

    [Fact]
    public void The_language_button_switches_to_the_other_language_and_back()
    {
        Assert.Equal("nl", Languages.Next("en"));
        Assert.Equal("en", Languages.Next("nl"));
        Assert.Equal("nl", Languages.Next("fr"));   // an unknown language counts as the default, English
    }
}
