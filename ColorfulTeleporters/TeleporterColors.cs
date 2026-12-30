using Il2Cpp;
using Starlight.Prism.Creators;

namespace ColorfulTeleporters;

/// <summary>
/// The color each teleporter glows in
/// </summary>
internal static class TeleporterColors
{
    private static readonly Dictionary<string, Color> Vanilla = new()
    {
        ["TeleporterAmber"]        = Hex("DC7814"),
        ["TeleporterBerry"]        = Hex("7840F8"),
        ["TeleporterBlue"]         = Hex("08B0EC"),
        ["TeleporterButterscotch"] = Hex("E0A830"),
        ["TeleporterCocoa"]        = Hex("A8603C"),
        ["TeleporterGold"]         = Hex("E88C04"),
        ["TeleporterGreen"]        = Hex("00C444"),
        ["TeleporterGrey"]         = Hex("B4BCCC"),
        ["TeleporterPink"]         = Hex("E444C8"),
        ["TeleporterRed"]          = Hex("D0403C"),
        ["TeleporterSnowy"]        = Hex("C8ECFC"),
        ["TeleporterViolet"]       = Hex("BC60FC")
    };

    private static readonly Dictionary<string, Glow?> Glows = new();

    private static Color? sharedColor;

    /// <summary>
    /// The glow of a teleporter
    /// </summary>
    internal static Glow? For(GadgetDefinition? gadget)
    {
        if (gadget == null) return null;

        var name = gadget.name;

        if (Glows.TryGetValue(name, out var glow)) return glow;

        glow = Find(gadget) is { } color ? new Glow(color) : null;
        Glows[name] = glow;

        return glow;
    }

    /// <summary>
    /// The teleporter's color
    /// </summary>
    internal static Color? ColorOf(GadgetDefinition gadget) => Find(gadget);

    private static Color? Find(GadgetDefinition gadget)
    {
        if (Vanilla.TryGetValue(gadget.name, out var color)) return color;

        if (!PrismGadgetCreatorV02.IsCreated(gadget)) return null;

        sharedColor ??= SharedColor();

        return sharedColor is { } shared && gadget.color == shared ? null : gadget.color;
    }

    private static Color? SharedColor()
    {
        foreach (var type in Resources.FindObjectsOfTypeAll<GadgetDefinition>())
            if (type != null && type.name == "TeleporterAmber")
                return type.color;

        return null;
    }

    private static Color Hex(string hex)
    {
        var value = Convert.ToUInt32(hex, 16);

        return new Color32((byte)(value >> 16), (byte)(value >> 8), (byte)value, byte.MaxValue);
    }
}