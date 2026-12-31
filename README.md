# Duskvault • Unity 6.3

This branch contains the Unity remake. The original C# solution is preserved in `Legacy/` on GitHub. The Unity project runs from the repository root.

For Windows, extract the whole Windows ZIP and launch Duskvault.exe. In the local Unity project the new player is in Windows-v2/Duskvault.exe. Close previous versions before playing. The game autosaves to %LOCALAPPDATA%\Duskvault\run.xml. Continue preserves a legacy ten-boss run and its original damage spread. Play starts a fresh shuffle of all 17 champions with the new class stats. Replacing an active run asks for confirmation.

## Controls

Click the action cards or press A, S or D. Hover over a move or potion for its effect and shortcut. The blue circle shows energy cost. Strike is free and has a 65% chance to restore 2 energy on hit. The Ranger instead gains 2 energy every third attack, including misses and abilities. The meter holds 6. After three consecutive Strikes, a boss guards while your energy is full. Further Strikes deal half damage and lose 25 percentage points of accuracy unless a guaranteed hit applies. Spend 3 energy on your hero's middle move or 6 on a signature to reset the chain. Enemy evasion reduces basic accuracy by one point every two victories, up to 12. Basic accuracy caps at 84% before guaranteed hits. Extra accuracy can offset evasion. Keys 1–3 use quick potions. I opens Inventory with equipment, potions and sets. L toggles the log during battle. B opens the current champion's special and second phase. Escape closes panels or returns to the menu. M toggles sound.

The bestiary unlocks entries as you meet opponents. Each champion enters phase II at half health. Golden, Corrupted and Enraged variants provide bonus rewards. After completing the full roster, continue into Endless or finish the run.

## Combat

The blue section of the boss bar protects part of its health for the first five attacks. Every attack, hit or miss, removes a segment for the next turn. Potions do not count. A boss can fall on turn six or later. A signature that reaches the protected boundary grants a guaranteed next hit. The Ranger's Kill Shot is also limited to half the boss's maximum HP, even with a critical and a brew.

Six-energy attacks start at 97% accuracy. Deadeye starts at 95%. Each three points of added accuracy raise those chances by one percentage point, up to 100% before debuffs. True Sight guarantees the next attack and is consumed even by a signature.

Hover over a fighter for stats or an attack for its type. One point of armor reduces physical damage by 3%. Magic resistance (MR) does the same for magic. Both cap at 60% reduction. Penetration subtracts from the corresponding boss defense down to zero. Attack cards account for protection and defenses. Periodic damage and retaliation use their listed amounts.

## God-tier passives

- Sunsteel guarantees a hit after two consecutive misses.
- Dawn crown revives you once per run with half HP.
- Void heart turns excess on-hit healing into a shield capped at 25, reset each fight.
- Fate shard guarantees a critical hit every fourth landed attack of each fight.

Extra copies add stats. Their unique passives do not stack.

## Project

Open this folder in Unity Hub with 6000.3.14f1. Open Assets/Scenes/Duskvault.unity and press Play. The Duskvault > Build Windows command regenerates the scene and builds to Windows-v2. Save any work before using it. Tests are in Assets/Tests. The game uses IMGUI, procedural music, and audio clips. Art.cs and Guardians.cs draw the heroes and bosses on the same pixel grid. No reference photos are required. Run Duskvault > Simulate combat in the Editor to exercise damage previews, minimum fight length, accuracy stacking and the Kill Shot cap across 21,000 simulated runs.

## Set bonuses

Equipment lists gear you own. Set bonuses lists all six combinations. Pick a set to see which items you own and what each does. Any two different items in that set unlock its bonus once for the run. For example, Flint star and Storm drum together give +19 signature damage and unlock Overcharge for +1 starting energy.
