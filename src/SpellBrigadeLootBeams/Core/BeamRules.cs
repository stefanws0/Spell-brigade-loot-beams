namespace SpellBrigadeLootBeams.Core;

using System;

/// <summary>
/// How strongly a beam shows: fading near the player, a slow pulse, and a spawn burst (a new beam starts big and
/// bright and settles down to its normal look). Pure maths, no Unity.
/// </summary>
public static class BeamRules
{
    /// <summary>A pickup this far above where it lay is being carried (Arcane Row's Collector bird); it shows no beam then.</summary>
    public const float LiftedHeight = 0.6f;

    /// <summary>True while the pickup is held up off the ground; it gets its beam back once it is set down again.</summary>
    public static bool IsLifted(float y, float groundY) => float.IsFinite(y) && float.IsFinite(groundY) && y - groundY > LiftedHeight;

    /// <summary>Seconds a new beam takes to appear. Short: the burst is the attention-grabber, not a slow fade.</summary>
    public const float FadeInSeconds = 0.08f;

    /// <summary>How white the beam's inner core is (0 = the pickup's colour, 1 = white) once it has settled.</summary>
    public const float CoreWhiteness = 0.55f;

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

    /// <summary>
    /// The spawn burst: 1 the moment a beam appears, easing out to 0 after <paramref name="seconds"/>.
    /// 0 or less switches the burst off.
    /// </summary>
    public static float Burst(float age, float seconds)
    {
        if (!(seconds > 0f) || float.IsNaN(age) || age >= seconds) return 0f;
        if (age <= 0f) return 1f;
        float left = 1f - age / seconds;
        return left * left;
    }

    /// <summary>
    /// Size multiplier during the burst: <paramref name="burstScale"/> at spawn, 1 once settled.
    /// </summary>
    public static float BurstScale(float burst, float burstScale) => 1f + (Math.Max(1f, burstScale) - 1f) * Clamp01(burst);

    /// <summary>
    /// Final alpha for a beam. During the burst the beam is fully solid and doesn't pulse; it then settles to the
    /// configured opacity and pulse. Fades near the player as always.
    /// </summary>
    public static float Alpha(float opacity, float distance, float fadeDistance, float time, float pulseSpeed, float pulseAmount, float age,
        float burst = 0f)
    {
        burst = Clamp01(burst);
        float settled = Clamp01(opacity) * Pulse(time, pulseSpeed, pulseAmount);
        float strength = settled + (1f - settled) * burst;
        return Clamp01(strength * DistanceFade(distance, fadeDistance) * FadeIn(age));
    }

    /// <summary>How white the inner core is: almost white at spawn, settling to <see cref="CoreWhiteness"/>.</summary>
    public static float CoreWhite(float burst) => CoreWhiteness + (0.9f - CoreWhiteness) * Clamp01(burst);

    private static float SmoothStep(float t)
    {
        t = Clamp01(t);
        return t * t * (3f - 2f * t);
    }

    private static float Clamp01(float v) => float.IsNaN(v) ? 0f : v < 0f ? 0f : v > 1f ? 1f : v;
}
