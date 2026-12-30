using HarmonyLib;
using Il2CppMonomiPark.SlimeRancher.Player.FirstPersonScreenEffects;
using Il2CppMonomiPark.SlimeRancher.Player.PlayerItems;
using Il2CppMonomiPark.SlimeRancher.World.Teleportation;

namespace ColorfulTeleporters.Patches;

/// <summary>
/// Colors a teleporter's glow
/// </summary>
[HarmonyPatch(typeof(TeleporterNode), nameof(TeleporterNode.UpdateFX))]
internal static class TeleporterGlowPatch
{
    public static void Prefix(TeleporterNode __instance)
    {
        try
        {
            TeleporterEffects.Color(__instance);
        }
        catch (Exception ex)
        {
            Main.Log.Error($"Couldn't color a teleporter's glow: {ex}");
        }
    }
}

/// <summary>
/// Colors the preview of a teleporter being placed
/// </summary>
[HarmonyPatch(typeof(GadgetItem), "SetHeldGadget")]
internal static class TeleporterPreviewPatch
{
    public static void Postfix(GadgetItem __instance)
    {
        try
        {
            TeleporterEffects.ColorPreview(__instance._gadgetPlaceholderInstanceGadget);
        }
        catch (Exception ex)
        {
            Main.Log.Error($"Couldn't color a teleporter's preview: {ex}");
        }
    }
}

/// <summary>
/// Remembers which teleporter the player arrives at
/// </summary>
[HarmonyPatch(typeof(TeleporterNode), nameof(TeleporterNode.OnArrive))]
internal static class TeleporterArrivePatch
{
    public static void Prefix(TeleporterNode __instance)
    {
        try
        {
            ScreenFlash.Arriving = TeleporterEffects.GlowOf(__instance);
        }
        catch (Exception ex)
        {
            ScreenFlash.Arriving = null;
            Main.Log.Error($"Couldn't find an arriving teleporter's color: {ex}");
        }
    }

    public static void Finalizer() => ScreenFlash.Arriving = null;
}

/// <summary>
/// Starts the "flash" in the arriving teleporter's color
/// </summary>
[HarmonyPatch(typeof(FirstPersonScreenEffectsHooks), nameof(FirstPersonScreenEffectsHooks.DoOneshotEffect))]
internal static class ScreenFlashPatch
{
    public static void Prefix(FirstPersonScreenEffectsHooks __instance, FirstPersonScreenEffects.ScreenEffectsOneShot oneShot)
    {
        if (oneShot != FirstPersonScreenEffects.ScreenEffectsOneShot.sparks) return;

        try
        {
            ScreenFlash.Start(__instance.firstPersonScreenEffects, ScreenFlash.Arriving);
        }
        catch (Exception ex)
        {
            Main.Log.Error($"Couldn't color the teleport flash: {ex}");
        }
    }
}

[HarmonyPatch(typeof(FirstPersonScreenEffects), nameof(FirstPersonScreenEffects.DoSparks))]
internal static class FlashPatch
{
    public static void Prefix(FirstPersonScreenEffects __instance)
    {
        try
        {
            ScreenFlash.Start(__instance, null);
        }
        catch (Exception ex)
        {
            Main.Log.Error($"Couldn't reset the flash: {ex}");
        }
    }
}

/// <summary>
/// Keeps a teleport flash's color while it plays
/// </summary>
[HarmonyPatch(typeof(FirstPersonScreenEffects), "Update")]
internal static class ScreenFlashUpdatePatch
{
    public static void Postfix(FirstPersonScreenEffects __instance)
    {
        try
        {
            ScreenFlash.Update(__instance);
        }
        catch (Exception ex)
        {
            Main.Log.Error($"Couldn't keep the teleport flash's color: {ex}");
        }
    }
}