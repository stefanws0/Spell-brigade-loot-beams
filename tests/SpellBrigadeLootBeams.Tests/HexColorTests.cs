namespace SpellBrigadeLootBeams.Tests;

using SpellBrigadeLootBeams.Core;
using Xunit;

public class HexColorTests
{
    [Fact]
    public void ReadsSixDigitsWithHash()
    {
        Assert.True(HexColor.TryParse("#FF8000", out var r, out var g, out var b, out var a));
        Assert.Equal(1f, r);
        Assert.Equal(128f / 255f, g, 4);
        Assert.Equal(0f, b);
        Assert.Equal(1f, a);
    }

    [Fact]
    public void ReadsEightDigitsWithoutHash()
    {
        Assert.True(HexColor.TryParse(" 00ff0080 ", out _, out var g, out _, out var a));
        Assert.Equal(1f, g);
        Assert.Equal(128f / 255f, a, 4);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("#FFF")]
    [InlineData("red")]
    [InlineData("#GG0000")]
    public void RejectsAnythingElse(string? text) =>
        Assert.False(HexColor.TryParse(text, out _, out _, out _, out _));
}
