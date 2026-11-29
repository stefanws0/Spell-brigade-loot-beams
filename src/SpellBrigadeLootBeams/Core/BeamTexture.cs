namespace SpellBrigadeLootBeams.Core;

using System;

/// <summary>
/// The beam's picture as plain numbers: white, brightest in a narrow core down the middle with a soft glow either
/// side, fading out towards the top and in a short stretch at the bottom. The game code turns it into a texture.
/// </summary>
public static class BeamTexture
{
    /// <summary>Alpha (0..1) of the pixel at (x, y), with y = 0 the bottom row.</summary>
    public static float AlphaAt(int x, int y, int width, int height)
    {
        if (width <= 0 || height <= 0) return 0f;
        // -1 at the left edge, 0 in the middle, 1 at the right edge.
        float u = (x + 0.5f) / width * 2f - 1f;
        float v = (y + 0.5f) / height;
        float across = Math.Abs(u);
        float core = MathF.Exp(-across * across * 60f);
        float glow = MathF.Pow(Math.Max(0f, 1f - across), 2.2f) * 0.45f;
        float horizontal = Math.Min(1f, core + glow);
        float bottom = Math.Min(1f, v / 0.06f);
        float top = MathF.Pow(1f - v, 1.4f);
        return horizontal * bottom * top;
    }
}
