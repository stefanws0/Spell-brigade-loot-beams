namespace SpellBrigadeLootBeams.Tests;

using SpellBrigadeLootBeams.Core;
using Xunit;

public class BeamTextureTests
{
    private const int W = 64, H = 256;

    [Fact]
    public void BrightestInTheMiddle()
    {
        int y = H / 4;
        Assert.True(BeamTexture.AlphaAt(W / 2, y, W, H) > BeamTexture.AlphaAt(W / 4, y, W, H));
        Assert.True(BeamTexture.AlphaAt(W / 4, y, W, H) > BeamTexture.AlphaAt(0, y, W, H));
    }

    [Fact]
    public void FadesOutTowardsTheTop()
    {
        Assert.True(BeamTexture.AlphaAt(W / 2, H / 4, W, H) > BeamTexture.AlphaAt(W / 2, H * 3 / 4, W, H));
        Assert.True(BeamTexture.AlphaAt(W / 2, H - 1, W, H) < 0.02f);
    }

    [Fact]
    public void AlwaysBetweenZeroAndOne()
    {
        for (int y = 0; y < H; y += 7)
            for (int x = 0; x < W; x += 3)
                Assert.InRange(BeamTexture.AlphaAt(x, y, W, H), 0f, 1f);
    }
}
