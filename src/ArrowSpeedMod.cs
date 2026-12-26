using System;
using System.Collections.Generic;
using RedLoader;
using Sons.Items.Core;
using Sons.Weapon;
using SonsSdk;
using SUI;
using UnityEngine;

namespace ArrowSpeed;

/// <summary>
/// Scales the launch speed that the game reads from each arrow type's ammo data. Gravity and damage are unchanged.
/// Changes live in memory only, never in the save. Undo: delete ArrowSpeed.dll and the ArrowSpeed folder from Mods.
/// </summary>
public class ArrowSpeedMod : SonsMod
{
    private sealed record TrackedArrow(ProjectileInfo Info, float OriginalSpeed);

    private const float LogDistanceMetres = 30f;

    // Carbon fiber, crafted and 3D printed arrows. Crossbow bolts are fast already and stay as they are.
    private static readonly int[] ArrowIds = { 373, 507, 618 };

    // Always scale from the game's own speed, so changing the setting twice never stacks.
    private static readonly Dictionary<int, TrackedArrow> Tracked = new();

    protected override void OnInitializeMod() => Config.Init(ApplyToAll);

    protected override void OnSdkInitialized() => SettingsRegistry.CreateSettings(this, null, typeof(Config));

    protected override void OnGameStart()
    {
        foreach (int id in ArrowIds)
        {
            try
            {
                Track(id);
            }
            catch (Exception ex)
            {
                RLog.Error($"[ArrowSpeed] Could not read arrow {id}: {ex}");
            }
        }

        ApplyToAll();
    }

    private static void Track(int id)
    {
        ItemData item = ItemDatabaseManager.ItemById(id);
        AmmoProperties? ammo = item == null ? null : item.Ammo;
        ProjectileInfo? info = ammo == null ? null : ammo.ProjectileInfo;
        if (info == null)
        {
            RLog.Warning($"[ArrowSpeed] The game has no ammo data for item {id}. Its speed is unchanged.");
            return;
        }

        // The same data object survives a return to the main menu, already scaled. Keep the first reading then.
        if (Tracked.TryGetValue(id, out TrackedArrow? known) && known.Info.Pointer == info.Pointer)
        {
            return;
        }

        var added = new TrackedArrow(info, info.maxSpeed);
        Tracked[id] = added;
        float speed = SpeedLogic.Scale(added.OriginalSpeed, Config.Enabled.Value, Config.Multiplier.Value);
        RLog.Msg($"[ArrowSpeed] Found {item!._name} ({id}): speed {added.OriginalSpeed} to {speed} m/s, drop at {LogDistanceMetres} m "
            + $"{SpeedLogic.DropMetres(added.OriginalSpeed, LogDistanceMetres):0.0} to {SpeedLogic.DropMetres(speed, LogDistanceMetres):0.0} m.");
    }

    /// <summary>Runs on game start and when a setting changes, so the slider works without a restart.</summary>
    private static void ApplyToAll()
    {
        if (Tracked.Count == 0)
        {
            return;
        }

        try
        {
            foreach (TrackedArrow arrow in Tracked.Values)
            {
                arrow.Info.maxSpeed = SpeedLogic.Scale(arrow.OriginalSpeed, Config.Enabled.Value, Config.Multiplier.Value);
            }

            RefreshAimPreviews();
        }
        catch (Exception ex)
        {
            RLog.Error($"[ArrowSpeed] Could not apply the arrow speed: {ex}");
        }
    }

    /// <summary>A weapon keeps its own copy of the speed for the aim curve (Precise Bow Aim), so update that too.</summary>
    private static void RefreshAimPreviews()
    {
        foreach (RangedWeapon weapon in UnityEngine.Object.FindObjectsOfType<RangedWeapon>(true))
        {
            RangedWeapon.Ammo? ammo = weapon._ammo;
            if (ammo != null && weapon._simulatedBulletInfo != null && Tracked.TryGetValue(ammo._type, out TrackedArrow? arrow))
            {
                weapon._simulatedBulletInfo.maxSpeed = arrow.Info.maxSpeed;
            }
        }
    }
}
