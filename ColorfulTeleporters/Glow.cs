namespace ColorfulTeleporters;

/// <summary>
/// Turns the green of the game's teleporter effects into a teleporter's color
/// </summary>
internal sealed class Glow
{
    private const float GreenHue      = 0.33f;
    private const float HueRange      = 0.2f;
    private const float MinSaturation = 0.12f;

    private const float HueVariation = 0.3f;

    private const float GreenSaturation = 0.85f;

    private readonly float hue;
    private readonly float saturationScale;

    internal Glow(Color color)
    {
        Color.RGBToHSV(color, out hue, out var saturation, out _);

        saturationScale = Mathf.Clamp(saturation / GreenSaturation, 0f, 1.2f);
    }

    internal Color Apply(Color color)
    {
        Color.RGBToHSV(color, out var h, out var s, out var v);

        if (s < MinSaturation) return color;

        var offset = Mathf.Repeat(h - GreenHue + 0.5f, 1f) - 0.5f;
        if (Mathf.Abs(offset) > HueRange) return color;

        var shifted = Color.HSVToRGB(Mathf.Repeat(hue + offset * HueVariation, 1f), Mathf.Clamp01(s * saturationScale), v, true);
        shifted.a = color.a;

        return shifted;
    }
}