using System;
using ArrowSpeed;

int failed = 0;
void Check<T>(string name, T expected, T actual)
{
    bool ok = Equals(expected, actual);
    if (!ok) failed++;
    Console.WriteLine($"{(ok ? "ok  " : "FAIL")} {name}{(ok ? "" : $": expected {expected}, got {actual}")}");
}

Check("1.5x speeds up the crafted arrow", 48f, SpeedLogic.Scale(32f, true, 1.5f));
Check("1x is the game's own speed", 32f, SpeedLogic.Scale(32f, true, 1f));
Check("disabled restores the game's own speed", 32f, SpeedLogic.Scale(32f, false, 3f));
Check("hand-edited huge value is capped", SpeedLogic.MaxMultiplier, SpeedLogic.EffectiveMultiplier(true, 500f));
Check("hand-edited low value is raised to 1x", 1f, SpeedLogic.EffectiveMultiplier(true, 0f));
Check("negative value is raised to 1x", 1f, SpeedLogic.EffectiveMultiplier(true, -2f));
Check("NaN falls back to 1x", 1f, SpeedLogic.EffectiveMultiplier(true, float.NaN));
Check("crafted arrow drops 4.3 m at 30 m", 4.3, Math.Round(SpeedLogic.DropMetres(32f, 30f), 1));
Check("crafted arrow at 1.5x drops 1.9 m at 30 m", 1.9, Math.Round(SpeedLogic.DropMetres(48f, 30f), 1));

Console.WriteLine(failed == 0 ? "ALL PASSED" : $"{failed} FAILED");
return failed == 0 ? 0 : 1;
