namespace SpellBrigadeLootBeams.Core;

using System;

/// <summary>How strongly a beam shows: fading near the player, a slow pulse, a short fade-in. Pure maths, no Unity.</summary>
public static class BeamRules
{
    /// <summary>Seconds a new beam takes to fade in, so pickups that pop out of an enemy don't flash.</summary>
    public const float FadeInSeconds = 0.35f;

    /// <summary>
    /// 1 when the player is at least <paramref name="fadeDistance"/> away, falling smoothly to 0 at
    /// a quarter of that distance, so the beam is gone by the time the player stands on the item.
    /// A fade distance of 0 or less switches the fade off.
    /// </summary>
    public static float DistanceFade(float distance, float fadeDistance)
    {
        if (!(fadeDistance > 0f)) return 1f;
        if (float.IsNaN(distance)) return 1f;
        float near = fadeDistance * 0.25f;
        if (distance >= fadeDistance) return 1f;
        if (distance <= near) return 0f;
        return SmoothStep((distance - near) / (fadeDistance - near));
    }

    /// <summary>A brightness factor that swings between 1 - <paramref name="amount"/> and 1, <paramref name="speed"/> times a second.</summary>
    public static float Pulse(float time, float speed, float amount)
    {
        amount = Clamp01(amount);
        if (!(speed > 0f) || amount == 0f) return 1f;
        float wave = 0.5f + 0.5f * MathF.Sin(time * speed * 2f * MathF.PI);
        return 1f - amount * (1f - wave);
    }

    /// <summary>0 when the beam was just created, rising to 1 after <see cref="FadeInSeconds"/>.</summary>
    public static float FadeIn(float age) => SmoothStep(age / FadeInSeconds);

    /// <summary>Final alpha for a beam: the configured opacity times the three factors above, kept in 0..1.</summary>
    public static float Alpha(float opacity, float distance, float fadeDistance, float time, float pulseSpeed, float pulseAmount, float age) =>
        Clamp01(Clamp01(opacity) * DistanceFade(distance, fadeDistance) * Pulse(time, pulseSpeed, pulseAmount) * FadeIn(age));

    private static float SmoothStep(float t)
    {
        t = Clamp01(t);
        return t * t * (3f - 2f * t);
    }

    private static float Clamp01(float v) => float.IsNaN(v) ? 0f : v < 0f ? 0f : v > 1f ? 1f : v;
}
