namespace SpellBrigadeLootBeams.Tests;

using SpellBrigadeLootBeams.Core;
using Xunit;

public class BeamRulesTests
{
    [Theory]
    [InlineData(10f, 3f, 1f)]
    [InlineData(3f, 3f, 1f)]
    [InlineData(0.75f, 3f, 0f)]
    [InlineData(0f, 3f, 0f)]
    [InlineData(0f, 0f, 1f)]
    [InlineData(float.PositiveInfinity, 3f, 1f)]
    [InlineData(float.NaN, 3f, 1f)]
    public void DistanceFade_EdgeValues(float distance, float fadeDistance, float expected) =>
        Assert.Equal(expected, BeamRules.DistanceFade(distance, fadeDistance), 3);

    [Fact]
    public void DistanceFade_FallsSteadilyAsThePlayerComesCloser()
    {
        float previous = 1f;
        for (float d = 3f; d >= 0f; d -= 0.1f)
        {
            float f = BeamRules.DistanceFade(d, 3f);
            Assert.InRange(f, 0f, previous + 1e-6f);
            previous = f;
        }
    }

    [Fact]
    public void Pulse_StaysBetweenDimmestAndFull()
    {
        for (float t = 0f; t < 5f; t += 0.05f)
            Assert.InRange(BeamRules.Pulse(t, 0.6f, 0.3f), 0.7f - 1e-5f, 1f + 1e-5f);
    }

    [Theory]
    [InlineData(0f, 0.3f)]
    [InlineData(1f, 0f)]
    public void Pulse_OffMeansSteady(float speed, float amount) =>
        Assert.Equal(1f, BeamRules.Pulse(1.234f, speed, amount));

    [Fact]
    public void FadeIn_StartsAtZeroAndEndsAtOne()
    {
        Assert.Equal(0f, BeamRules.FadeIn(0f));
        Assert.Equal(1f, BeamRules.FadeIn(BeamRules.FadeInSeconds));
        Assert.Equal(1f, BeamRules.FadeIn(100f));
    }

    [Fact]
    public void Alpha_IsOpacityWhenFarAwayAndSettled() =>
        Assert.Equal(0.85f, BeamRules.Alpha(0.85f, 50f, 3f, 0f, 0f, 0f, 10f), 4);

    [Fact]
    public void Alpha_IsZeroOnTopOfTheItem() =>
        Assert.Equal(0f, BeamRules.Alpha(1f, 0f, 3f, 0f, 0f, 0f, 10f));
}
