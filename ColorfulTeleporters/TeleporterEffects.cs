using Il2Cpp;
using Il2CppMonomiPark.SlimeRancher.World;
using Il2CppMonomiPark.SlimeRancher.World.Teleportation;

namespace ColorfulTeleporters;

/// <summary>
/// Colors a teleporter's glow
/// </summary>
internal static class TeleporterEffects
{
    // The telepad's green "band lights" and the buttons
    private static readonly int GlowRamp = Shader.PropertyToID("_GlowRamp");

    // Teleporters already colored, by the instance id
    private static readonly HashSet<int> Done = new();

    // Recolored copies, shared by every teleporter of a color
    private static readonly Dictionary<(IntPtr Material, Glow Glow), Material> Materials = new();
    private static readonly Dictionary<(IntPtr Texture, Glow Glow), Texture2D> Ramps = new();

    /// <summary>
    /// The glow of a teleporter node
    /// </summary>
    internal static Glow? GlowOf(TeleporterNode node)
    {
        var gadget = node._gadget;
        if (gadget == null) return null;

        return TeleporterColors.For(gadget.identType?.TryCast<GadgetDefinition>());
    }

    internal static void Color(TeleporterNode node)
    {
        var active = node._activeFX;
        if (active == null || !Done.Add(active.GetInstanceID())) return;

        var glow = GlowOf(node);
        if (glow == null) return;

        foreach (var light in active.GetComponentsInChildren<Light>(true))
            light.color = glow.Apply(light.color);

        foreach (var particles in active.GetComponentsInChildren<ParticleSystem>(true))
            ParticleColors.Color(particles, glow);

        ColorPad(node._gadget.gameObject, glow);
    }

    /// <summary>
    /// Colors the buttons / ring of gadget previews
    /// </summary>
    internal static void ColorPreview(Gadget? placeholder)
    {
        if (placeholder == null) return;

        var glow = TeleporterColors.For(placeholder.identType?.TryCast<GadgetDefinition>());
        if (glow != null) ColorPad(placeholder.gameObject, glow);
    }

    private static void ColorPad(GameObject gadget, Glow glow)
    {
        foreach (var renderer in gadget.GetComponentsInChildren<Renderer>(true))
        {
            if (renderer.TryCast<ParticleSystemRenderer>() == null)
                ColorRamp(renderer, glow);
        }
    }

    private static void ColorRamp(Renderer renderer, Glow glow)
    {
        var materials = renderer.sharedMaterials;
        var changed   = false;

        for (var i = 0; i < materials.Length; i++)
        {
            var material = materials[i];
            if (material == null || !material.HasProperty(GlowRamp)) continue;

            var key = (material.Pointer, glow);

            if (!Materials.TryGetValue(key, out var copy))
            {
                copy = WithRamp(material, glow);
                Materials[key] = copy;
            }

            if (copy.Pointer == material.Pointer) continue;

            materials[i] = copy;
            changed      = true;
        }

        if (changed) renderer.sharedMaterials = materials;
    }

    private static Material WithRamp(Material material, Glow glow)
    {
        var ramp = material.GetTexture(GlowRamp)?.TryCast<Texture2D>();
        if (ramp == null) return material;

        var key = (ramp.Pointer, glow);

        if (!Ramps.TryGetValue(key, out var colored))
        {
            colored = Recolor(ramp, glow);
            Ramps[key] = colored;
        }

        if (colored.Pointer == ramp.Pointer) return material;

        var copy = new Material(material) { name = material.name + "Glow", hideFlags = HideFlags.DontUnloadUnusedAsset };
        copy.SetTexture(GlowRamp, colored);

        return copy;
    }

    private static Texture2D Recolor(Texture2D ramp, Glow glow)
    {
        RenderTexture? target = null;
        var previous = RenderTexture.active;

        try
        {
            target = RenderTexture.GetTemporary(ramp.width, ramp.height, 0, RenderTextureFormat.ARGB32);
            Graphics.Blit(ramp, target);
            RenderTexture.active = target;

            var copy = new Texture2D(ramp.width, ramp.height, TextureFormat.RGBA32, false)
            {
                name      = ramp.name + "Glow",
                hideFlags = HideFlags.DontUnloadUnusedAsset,
                wrapMode  = ramp.wrapMode,
                filterMode = ramp.filterMode
            };
            copy.ReadPixels(new Rect(0, 0, ramp.width, ramp.height), 0, 0);

            var pixels = copy.GetPixels();

            for (var i = 0; i < pixels.Length; i++)
                pixels[i] = glow.Apply(pixels[i]);

            copy.SetPixels(pixels);
            copy.Apply();

            return copy;
        }
        catch (Exception ex)
        {
            Main.Log.Warning($"Couldn't color the glow ramp '{ramp.name}': {ex.Message}");
            return ramp;
        }
        finally
        {
            RenderTexture.active = previous;
            if (target != null) RenderTexture.ReleaseTemporary(target);
        }
    }
}