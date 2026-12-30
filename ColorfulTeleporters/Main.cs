using MelonLoader;
using MelonLoader.Logging;
using Starlight.Expansion;
using Starlight.Enums;
using Starlight.Storage;

namespace ColorfulTeleporters;

[StarlightLoadExpansion]
public sealed class Main : StarlightExpansionV01
{
    internal static readonly MelonLogger.Instance Log = new(BuildInfo.Name, ColorARGB.FromArgb(120, 200, 255));

    protected override StarlightPackageInfo info => new()
    {
        ID           = BuildInfo.ID,
        Name         = BuildInfo.Name,
        Author       = BuildInfo.Author,
        CoAuthors    = BuildInfo.CoAuthors,
        Contributors = BuildInfo.Contributors,
        Description  = BuildInfo.Description,
        SourceCode   = BuildInfo.SourceCode,
        Version      = BuildInfo.Version,
        Nexus        = BuildInfo.Nexus,
        Discord      = BuildInfo.Discord,
        UsePrism     = BuildInfo.UsePrism,

        LoadTime               = ExpansionLoadTime.Startup,
        UnloadTime             = ExpansionUnloadTime.Never,
        MultiplayerRequirement = MultiplayerRequirement.Client
    };

    public override void AfterSaveDirector(Il2CppMonomiPark.SlimeRancher.AutoSaveDirector saveDirector)
    {
        try
        {
            TeleporterIcons.Recolor();
        }
        catch (Exception ex)
        {
            Log.Error($"Couldn't recolor the teleporter icons: {ex}");
        }
    }

    public override void OnSceneWasLoaded(int buildIndex, string sceneName)
    {
        if (sceneName == "SystemCore")
            StartupCheck.Initialize();
    }
}