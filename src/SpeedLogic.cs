using System;

namespace ArrowSpeed;

/// <summary>The maths, kept free of game types so it can be tested outside the game.</summary>
public static class SpeedLogic
{
    public const float MinMultiplier = 1f;
    public const float MaxMultiplier = 3f;
    private const double Gravity = 9.81;

    /// <summary>The multiplier to use, safe against hand-edited config values.</summary>
    public static float EffectiveMultiplier(bool enabled, float multiplier) =>
        !enabled || float.IsNaN(multiplier) ? 1f : Math.Clamp(multiplier, MinMultiplier, MaxMultiplier);

    public static float Scale(float originalSpeed, bool enabled, float multiplier) =>
        originalSpeed * EffectiveMultiplier(enabled, multiplier);

    /// <summary>
    /// Drop of a level shot, in metres. Leaves out air drag, which is tiny for the game's arrows. Used for the log line.
    /// </summary>
    public static double DropMetres(float speed, float distance)
    {
        double flightSeconds = distance / speed;
        return 0.5 * Gravity * flightSeconds * flightSeconds;
    }
}
