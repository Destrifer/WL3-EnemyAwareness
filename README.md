# Enemy Awareness (Wasteland 3, MelonLoader)

Multiplies the NPC detection radius in Wasteland 3: the red circle that starts combat when you step into it. The default multiplier is 2×.

- **Steeltown gates.** Rangers take the first turn when siding with Crow or Markham.
- **Cheyenne entrance.** The opening cultists use a maximum of 2.2× so their approach dialogue can trigger before combat. Other NPCs use the configured multiplier.

## Requirements
- [MelonLoader](https://github.com/LavaGang/MelonLoader) 0.7.x installed into Wasteland 3.

## Install
1. Download `EnemyAwareness-0.2.0.zip` from [Releases](../../releases).
2. Replace `Mods/EnemyAwareness.dll` with the copy from the ZIP. Remove the old `Mods/SteeltownGatesFirstTurn.dll` if installed.
3. Start the game once. Then edit `Wasteland 3/UserData/MelonPreferences.cfg`:
   ```
   [EnemyAwareness]
   RadiusMultiplier = 2.0
   ```
   1 = vanilla, 2 = twice as far, 3 = three times... (0.1 to 10). Restart the game or reload a save after changing it.

## How it works
An NPC's perception radius is rebuilt in `Stats.RecalculateAllStatsNpc` as
`PerceptionScaling.GetPerceptionRadius(level, rank, class) + bonusStats.perception`,
or taken from `Spawner.perceptionOverride` when the spawner forces it. The mod scales the final value in both cases via Harmony patches.

## Uninstall
Delete `Mods/EnemyAwareness.dll`.
