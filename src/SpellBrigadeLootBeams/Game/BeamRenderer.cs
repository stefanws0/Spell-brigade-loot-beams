namespace SpellBrigadeLootBeams.Game;

using System;
using System.Collections.Generic;
using SpellBrigadeLootBeams.Core;
using UnityEngine;
using UObject = UnityEngine.Object;

/// <summary>
/// Draws one beam per tracked pickup: a tall, soft, white sprite tinted with the pickup's colour, standing on the
/// item and turned towards the camera every frame. It lives in the world (not on a screen canvas), so walls, trees
/// and the HUD cover it like any other object. Beams are pooled: beam k is simply the k-th pickup this frame, so
/// nothing is created or destroyed while playing.
///
/// A SpriteRenderer is used on purpose: Unity gives it the render pipeline's default sprite material, so the mod
/// never has to look a shader up by name (the game's build may have stripped the usual ones).
/// </summary>
internal static class BeamRenderer
{
    private const int TexWidth = 64;
    private const int TexHeight = 256;

    /// <summary>The sprite is 1 world unit wide and this many units high before scaling.</summary>
    private const float SpriteHeight = (float)TexHeight / TexWidth;

    private sealed class Beam
    {
        public GameObject Root = null!;
        public SpriteRenderer Renderer = null!;

        /// <summary>A narrower copy drawn on top in a near-white tint: the bright centre line of the beam.</summary>
        public SpriteRenderer Core = null!;
        public bool Active;
    }

    private static readonly List<Beam> Pool = new();
    private static readonly Dictionary<PickupKind, (string Text, Color Color)> ColorCache = new();
    private static GameObject? _root;
    private static Sprite? _sprite;

    /// <summary>Called every frame by <see cref="LootBeamsRunner"/>, after <see cref="PickupWatcher.Update"/>.</summary>
    public static void Render(List<TrackedPickup> tracked, float now)
    {
        int used = 0;
        var cam = tracked.Count > 0 && !KitHidden(now) ? Camera.main : null;
        if (cam != null && EnsureReady())
        {
            var camPos = cam.transform.position;
            var player = PickupWatcher.PlayerPosition;
            float height = ModConfig.Height.Value, width = ModConfig.Width.Value;
            float opacity = ModConfig.Opacity.Value, fade = ModConfig.FadeDistance.Value;
            float pulseSpeed = ModConfig.PulseSpeed.Value, pulseAmount = ModConfig.PulseAmount.Value;
            float burstSeconds = ModConfig.BurstSeconds.Value, burstScale = ModConfig.BurstScale.Value;
            float coreWidth = ModConfig.CoreWidth.Value;

            for (int i = 0; i < tracked.Count; i++)
            {
                var t = tracked[i];
                try
                {
                    Vector3 pos;
                    if (t.Position.HasValue) pos = t.Position.Value;
                    else if (t.Target == null || !t.Target.gameObject.activeInHierarchy) continue;
                    else pos = t.Target.position;
                    if (BeamRules.IsLifted(pos.y, t.GroundY)) continue; // carried (Collector bird): the beam would hide the carrier

                    // other mods' items (Trinkets) can come seven at once: slimmer, shorter beams that clear away
                    // sooner as you walk up, so a pile of them doesn't wall off the screen
                    bool modded = t.Kind == PickupKind.Modded;
                    float k = modded ? ModConfig.ModdedSize.Value : 1f;
                    float itemFade = modded ? Mathf.Max(fade, ModConfig.ModdedFadeDistance.Value) : fade;

                    float distance = float.PositiveInfinity;
                    if (player.HasValue)
                    {
                        var d = pos - player.Value;
                        d.y = 0f;
                        distance = d.magnitude;
                    }

                    var color = t.Color ?? ColorOf(t.Kind);
                    float age = now - t.Since;
                    float burst = BeamRules.Burst(age, burstSeconds);
                    // Offset each beam's pulse by its position so a pile of potions doesn't blink in step.
                    float phase = (pos.x * 0.37f + pos.z * 0.61f) % 10f;
                    color.a *= BeamRules.Alpha(opacity * (modded ? ModConfig.ModdedOpacity.Value : 1f), distance, itemFade, now + phase, pulseSpeed, pulseAmount, age, burst);
                    if (color.a <= 0.003f) continue;

                    var beam = BeamAt(used++);
                    var tr = beam.Root.transform;
                    tr.position = pos;
                    float grow = BeamRules.BurstScale(burst, burstScale);
                    tr.localScale = new Vector3(width * k * grow, height * k * grow / SpriteHeight, 1f);
                    // Stand upright and turn only around the vertical axis to face the camera.
                    var toCam = camPos - pos;
                    toCam.y = 0f;
                    if (toCam.sqrMagnitude > 0.0001f) tr.rotation = Quaternion.LookRotation(-toCam.normalized, Vector3.up);
                    beam.Renderer.color = color;
                    bool core = coreWidth > 0f;
                    if (beam.Core.enabled != core) beam.Core.enabled = core;
                    if (core)
                    {
                        beam.Core.transform.localScale = new Vector3(coreWidth, 1f, 1f);
                        var white = Color.Lerp(color, Color.white, BeamRules.CoreWhite(burst));
                        white.a = color.a;
                        beam.Core.color = white;
                    }

                    if (!beam.Active)
                    {
                        beam.Root.SetActive(true);
                        beam.Active = true;
                    }
                }
                catch (Exception ex)
                {
                    ModLog.ErrorThrottled("beam", ex, now);
                }
            }
        }

        for (int i = used; i < Pool.Count; i++)
        {
            var beam = Pool[i];
            if (!beam.Active) continue;
            beam.Active = false;
            if (beam.Root != null) beam.Root.SetActive(false);
        }
    }

    private static System.Reflection.PropertyInfo? _kitFlag;
    private static bool _kitLooked;

    /// <summary>
    /// The Test Kit (0.3.12+) can ask for no beams during a self-test close-up (SelfTestApi.LootBeamsHidden), so beams
    /// don't hide what another mod is capturing. Read by reflection; without the kit it is always false.
    /// </summary>
    private static bool KitHidden(float now)
    {
        if (!_kitLooked)
        {
            _kitLooked = true;
            try
            {
                _kitFlag = Type.GetType("SpellBrigadeTestKit.SelfTestApi, SpellBrigadeTestKit")?.GetProperty("LootBeamsHidden");
            }
            catch
            {
                _kitFlag = null;
            }
        }

        if (_kitFlag == null) return false;
        try
        {
            return _kitFlag.GetValue(null) is true;
        }
        catch
        {
            _kitFlag = null;
            return false;
        }
    }

    private static bool EnsureReady()
    {
        if (_root == null)
        {
            ModLog.Step("BeamRenderer: creating the beam root");
            Pool.Clear();
            _root = new GameObject("SpellBrigadeLootBeams");
            UObject.DontDestroyOnLoad(_root);
        }

        if (_sprite == null)
        {
            ModLog.Step("BeamRenderer: building the beam sprite");
            _sprite = BuildSprite();
            ModLog.Step("BeamRenderer: beam sprite built");
        }

        return _sprite != null;
    }

    private static Sprite BuildSprite()
    {
        var tex = new Texture2D(TexWidth, TexHeight, TextureFormat.RGBA32, false);
        tex.name = "SpellBrigadeLootBeams.Beam";
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.filterMode = FilterMode.Bilinear;
        for (int y = 0; y < TexHeight; y++)
        {
            for (int x = 0; x < TexWidth; x++)
            {
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, BeamTexture.AlphaAt(x, y, TexWidth, TexHeight)));
            }
        }

        tex.Apply(false, true);
        tex.hideFlags = HideFlags.DontUnloadUnusedAsset;
        // Pivot at the bottom centre, so the beam stands on the item. 1 world unit = the texture's width.
        var sprite = Sprite.Create(tex, new Rect(0f, 0f, TexWidth, TexHeight), new Vector2(0.5f, 0f), TexWidth);
        sprite.name = tex.name;
        sprite.hideFlags = HideFlags.DontUnloadUnusedAsset;
        return sprite;
    }

    private static Beam BeamAt(int index)
    {
        while (Pool.Count <= index)
        {
            var go = new GameObject("Beam");
            go.transform.SetParent(_root!.transform, false);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = _sprite;
            sr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            sr.receiveShadows = false;
            sr.sortingOrder = 0;

            var coreGo = new GameObject("Core");
            coreGo.transform.SetParent(go.transform, false);
            var core = coreGo.AddComponent<SpriteRenderer>();
            core.sprite = _sprite;
            core.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            core.receiveShadows = false;
            // Drawn after the coloured glow, so the white centre line sits on top of it.
            core.sortingOrder = 1;
            // A hair in front, so depth sorting can't put the core behind its own glow.
            coreGo.transform.localPosition = new Vector3(0f, 0f, -0.01f);
            if (Pool.Count == 0)
            {
                var mat = sr.sharedMaterial;
                ModLog.Info($"Beams use material '{(mat == null ? "none" : mat.name)}'.");
            }

            go.SetActive(false);
            Pool.Add(new Beam { Root = go, Renderer = sr, Core = core });
        }

        return Pool[index];
    }

    /// <summary>The kind's colour from the config, re-read only when the setting's text changes.</summary>
    private static Color ColorOf(PickupKind kind)
    {
        var text = kind switch
        {
            PickupKind.Magnet => ModConfig.MagnetColor.Value,
            PickupKind.Artifact => ModConfig.ArtifactColor.Value,
            _ => ModConfig.HealthColor.Value,
        };
        if (ColorCache.TryGetValue(kind, out var cached) && cached.Text == text) return cached.Color;

        Color color;
        if (HexColor.TryParse(text, out var r, out var g, out var b, out var a))
        {
            color = new Color(r, g, b, a);
        }
        else
        {
            color = Color.white;
            ModLog.Warn($"Colors.{kind}: '{text}' is not a colour like #FF3B4E; using white.");
        }

        ColorCache[kind] = (text, color);
        return color;
    }
}
