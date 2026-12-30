using Il2CppMonomiPark.SlimeRancher.Player.FirstPersonScreenEffects;

namespace ColorfulTeleporters;

/// <summary>
/// The "flash" a teleporter plays on the screen when the player enters it
/// </summary>
internal static class ScreenFlash
{
    private static readonly int SparksColor = Shader.PropertyToID("_sparksColor");

    private static readonly Color GameColor = new(0.39f, 1f, 0.98f, 0f);

    /// <summary>
    /// The glow of the teleporter the player is arriving at
    /// </summary>
    internal static Glow? Arriving { get; set; }

    /// <summary>
    /// The glow of the flash that is playing
    /// </summary>
    private static Glow? playing;

    /// <summary>
    /// Starts a "flash" in the teleporter's color
    /// </summary>
    internal static void Start(FirstPersonScreenEffects? effects, Glow? glow)
    {
        playing = glow;
        Apply(effects);
    }

    /// <summary>
    /// Keeps the color on the flash while it plays
    /// </summary>
    internal static void Update(FirstPersonScreenEffects effects)
    {
        if (playing == null) return;

        if (!effects.sparksActive)
        {
            playing = null;
        }

        Apply(effects);
    }

    private static void Apply(FirstPersonScreenEffects? effects)
    {
        var block = effects?.sparksMaterialPropertyBlock;
        if (block == null) return;

        var own = OwnColor(effects!);

        block.SetColor(SparksColor, playing?.Apply(own) ?? own);
    }

    private static Color OwnColor(FirstPersonScreenEffects effects)
    {
        var material = effects.firstPersonCustomPass?.sparksEffectMaterial;

        return material != null && material.HasProperty(SparksColor) ? material.GetColor(SparksColor) : GameColor;
    }
}