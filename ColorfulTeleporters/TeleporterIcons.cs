using Il2Cpp;
using Il2CppMonomiPark.SlimeRancher.World.Teleportation;
using Starlight.Prism.Lib;
using Starlight.Utils;

namespace ColorfulTeleporters;

/// <summary>
/// Gives teleporters icons and art their colors instead of green
/// </summary>
internal static class TeleporterIcons
{
    private static readonly Color IconLime = new(0.25f, 0.72f, 0f);
    private const float LimeRange   = 0.06f;
    private const float LimeFeather = 0.11f;

    private const float PaleSaturation = 0.25f;
    private const float PaleValue      = 0.35f;
    private const float Darker         = 0.75f;

    private static bool done;

    internal static void Recolor()
    {
        if (done) return;
        done = true;

        var count = 0;

        foreach (var gadget in Resources.FindObjectsOfTypeAll<GadgetDefinition>())
        {
            if (gadget == null || !gadget.CanBeRecolored() || !IsTeleporter(gadget)) continue;

            var glow = TeleporterColors.ColorOf(gadget);
            if (glow == null) continue;

            var shift = new ColorShift(IconLime, Centre(glow.Value)) { HueRange = LimeRange, Feather = LimeFeather, MatchTone = true };
            if (!shift.Changes) continue;

            gadget.icon = gadget.icon.Recolor(shift) ?? gadget.icon;
            gadget.RecolorArt(shift);
            count++;
        }

        Main.Log.Msg($"Recolored the icons and art of {count} teleporters");
    }

    private static bool IsTeleporter(GadgetDefinition gadget) =>
        gadget.prefab != null && gadget.prefab.GetComponentInChildren<GadgetTeleporterNode>(true) != null;

    private static Color Centre(Color glow)
    {
        Color.RGBToHSV(glow, out var h, out var s, out var v);

        return Color.HSVToRGB(h, s, s < PaleSaturation ? PaleValue : v * Darker);
    }
}