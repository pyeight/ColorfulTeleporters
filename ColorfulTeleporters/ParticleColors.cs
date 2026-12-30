using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;

namespace ColorfulTeleporters;

/// <summary>
/// Recolors a particle system's start / lifetime color
/// </summary>
internal static class ParticleColors
{
    private const string GetLifetimeColorName = "UnityEngine.ParticleSystem/ColorOverLifetimeModule::get_colorBlittable_Injected";
    private const string SetLifetimeColorName = "UnityEngine.ParticleSystem/ColorOverLifetimeModule::set_colorBlittable_Injected";

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private unsafe delegate void LifetimeColorFn(IntPtr* module, ParticleSystem.MinMaxGradientBlittable* color);

    private static LifetimeColorFn? getLifetimeColor;
    private static LifetimeColorFn? setLifetimeColor;

    private static bool resolved;

    /// <summary>
    /// Recolors a particle system's green with the new glow color
    /// </summary>
    /// <returns> Whether the particle system was recolored </returns>
    internal static bool Color(ParticleSystem particles, Glow glow)
    {
        if (particles == null) return false;

        try
        {
            var main   = particles.main;
            var color = main.startColor;

            Color(color, glow);
            main.startColor = color;

            ColorLifetime(particles, glow);

            return true;
        }
        catch (Exception ex)
        {
            Main.Log.Warning($"Left the '{particles.name}' particles green: {ex.Message}");
            return false;
        }
    }

    private static unsafe void ColorLifetime(ParticleSystem particles, Glow glow)
    {
        if (!Resolve()) return;

        var module    = particles.Pointer;
        var blittable = default(ParticleSystem.MinMaxGradientBlittable);

        getLifetimeColor!(&module, &blittable);

        var color = ParticleSystem.MinMaxGradientBlittable.ToMinMaxGradient(ref blittable);
        Color(color, glow);

        blittable = ParticleSystem.MinMaxGradientBlittable.FromMixMaxGradient(ref color);
        setLifetimeColor!(&module, &blittable);
    }

    private static void Color(ParticleSystem.MinMaxGradient color, Glow glow)
    {
        switch (color.m_Mode)
        {
            case ParticleSystemGradientMode.Color:
                color.m_ColorMax = glow.Apply(color.m_ColorMax);
                break;

            case ParticleSystemGradientMode.TwoColors:
                color.m_ColorMin = glow.Apply(color.m_ColorMin);
                color.m_ColorMax = glow.Apply(color.m_ColorMax);
                break;

            case ParticleSystemGradientMode.Gradient:
            case ParticleSystemGradientMode.RandomColor:
                Color(color.m_GradientMax, glow);
                break;

            case ParticleSystemGradientMode.TwoGradients:
                Color(color.m_GradientMin, glow);
                Color(color.m_GradientMax, glow);
                break;
        }
    }

    private static void Color(Gradient? gradient, Glow glow)
    {
        if (gradient == null) return;

        var keys = gradient.colorKeys;

        for (var i = 0; i < keys.Length; i++)
        {
            var key = keys[i];
            key.color = glow.Apply(key.color);
            keys[i]   = key;
        }

        gradient.colorKeys = keys;
    }

    private static bool Resolve()
    {
        if (resolved) return getLifetimeColor != null && setLifetimeColor != null;

        resolved = true;

        var get = IL2CPP.il2cpp_resolve_icall(GetLifetimeColorName);
        var set = IL2CPP.il2cpp_resolve_icall(SetLifetimeColorName);

        if (get == IntPtr.Zero || set == IntPtr.Zero)
        {
            Main.Log.Warning("The engine has no color over lifetime calls");
            return false;
        }

        getLifetimeColor = Marshal.GetDelegateForFunctionPointer<LifetimeColorFn>(get);
        setLifetimeColor = Marshal.GetDelegateForFunctionPointer<LifetimeColorFn>(set);

        return true;
    }
}