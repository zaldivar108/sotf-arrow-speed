using System;
using RedLoader;

namespace ArrowSpeed;

public static class Config
{
    private const float DefaultMultiplier = 1.5f;

    public static ConfigCategory Category { get; private set; } = null!;
    public static ConfigEntry<bool> Enabled { get; private set; } = null!;
    public static ConfigEntry<float> Multiplier { get; private set; } = null!;

    public static void Init(Action onChanged)
    {
        Category = ConfigSystem.CreateFileCategory("ArrowSpeed", "Arrow Speed", "ArrowSpeed.cfg");
        Enabled = Category.CreateEntry("enabled", true, "Enabled", "Off: arrows use the game's own speed.");
        Multiplier = Category.CreateEntry("speed_multiplier", DefaultMultiplier, "Speed multiplier",
            "How much faster bow arrows fly. Faster arrows drop less: 1.5 cuts the drop by about half, 2 by three quarters. 1 is the game's own speed.");
        Multiplier.SetRange(SpeedLogic.MinMultiplier, SpeedLogic.MaxMultiplier);

        Enabled.OnValueChanged.Subscribe((_, _) => onChanged());
        Multiplier.OnValueChanged.Subscribe((_, _) => onChanged());
    }
}
