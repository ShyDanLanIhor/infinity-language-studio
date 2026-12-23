using FluentAssertions;

namespace InfinityLanguageStudio.Host.Shared.Tests;

public sealed class RequiredSettingsTests
{
    private const string Place = "the user secrets";

    [Fact]
    public void EnsureSet_EverySettingHasValue_LetsTheProgramStart()
    {
        var start = () => RequiredSettings.EnsureSet(Place, name => $"value of {name}", "Password", "Key");

        start.Should().NotThrow();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void EnsureSet_SettingWithoutValue_StopsTheProgram(string? value)
    {
        var start = () => RequiredSettings.EnsureSet(Place, _ => value, "Password");

        start.Should().Throw<InvalidOperationException>().WithMessage("*Password*the user secrets*");
    }

    [Fact]
    public void EnsureSet_SeveralSettingsWithoutValue_NamesAllOfThem()
    {
        var start = () => RequiredSettings.EnsureSet(Place, _ => null, "Password", "Key");

        start.Should().Throw<InvalidOperationException>().WithMessage("*Password, Key*");
    }

    [Fact]
    public void EnsureSet_OneOfTwoSettingsWithoutValue_NamesOnlyThatOneAndNoValue()
    {
        var start = () => RequiredSettings.EnsureSet(Place, name => name is "Key" ? "typed by a developer" : null, "Password", "Key");

        start.Should().Throw<InvalidOperationException>().Which
             .Message.Should().Contain("Password").And.NotContain("Key").And.NotContain("typed by a developer");
    }
}
