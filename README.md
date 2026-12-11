# osu!mania 2P (`osu-multiplayer-4k`)

An official-style custom ruleset for **osu!lazer** that lets two players play **4K + 4K (8K)** locally on one PC with **100% identical notes and Long Notes (LNs) per click** between Player 1 (left) and Player 2 (right) — no manual `.osz` beatmap conversion required.

## Features
- **`2P` Mod (`2P Identical (4K+4K)`):** Toggle on/off directly from Mod Select (`F1` → Conversion). Automatically converts any beatmap to 4K and duplicates every note and hold note identically to columns 1–4 (left) and columns 5–8 (right).
- **Independent Left / Right Downscroll & Upscroll:** Player 1 and Player 2 can each use their preferred scroll direction (e.g., P1 Downscroll + P2 Upscroll), configurable in **Settings → Rulesets → `osu!mania 2P`** or overridden per play in **Mod Customization**.
- **Split In-Lane Judgements & Independent Combos:** Judgements (`MAX / 300 / 200 / 100 / 50 / MISS` using your active skin) and combo counters are split and centered independently over Left 4K (P1) and Right 4K (P2) — a miss on one side won't reset the other player's combo.
- **End-of-Play P1 vs P2 Match Results:** After finishing a map, click the score card on the Results screen to view the **`2P Match Results (P1 vs P2)`** comparison (winner banner, score, accuracy, max combo, and full hit breakdown).
- **Optional Live 2P Scoreboard:** Toggle **`Show 2P Scoreboard (Left & Right)`** in **Settings → Rulesets → `osu!mania 2P`** to display live corner score cards during gameplay.
- **Two Stage Layout Modes:**
  - **Single 8K (Default):** Works with 8K skins that add a center gap (e.g., `ColumnSpacing: 2,2,2,160,2,2,2`).
  - **Native Dual Stages (`4K + 4K`):** Toggleable in Mod Customization to use osu!lazer's native dual 4K stages (works out of the box with standard 4K skins).
- **Account-Safe:** Uses osu!lazer's official custom ruleset plugin system (scores are local/unranked).

## Installation (Pre-built `.dll`)
1. Download `osu.Game.Rulesets.Mania2P.dll` from the **[Releases](https://github.com/hoshikv/osu-multiplayer-4k/releases)** page.
2. Place the `.dll` into your osu!lazer `rulesets` directory:
   - **Linux:** `~/.local/share/osu/rulesets/`
   - **Windows:** `%AppData%\osu\rulesets\`
   - **macOS:** `~/Library/Application Support/osu/rulesets/`
3. Restart **osu!lazer** and select the **`osu!mania 2P`** icon (👥) in the top-left toolbar.
4. Configure keybindings in **Settings → Input → Key Binding Configuration → `osu!mania 2P`**:
   - Default mode: bind **`8K`** (`Key 1`–`Key 4` = P1 left, `Key 5`–`Key 8` = P2 right).
   - `Native Dual Stages` mode: bind **`4K + 4K`** (`Key 1`–`Key 4` = P1 left, `Key 5`–`Key 8` = P2 right).
5. Configure scroll directions and scroll speed in **Settings → Rulesets → `osu!mania 2P`**.
6. Open **Mod Select (`F1`) → Conversion** and enable the **`2P`** mod.

## Building from Source
Requires **.NET 8 SDK**.

1. Copy the following 5 reference DLLs from your osu!lazer installation (e.g., via `osu.AppImage --appimage-extract` on Linux, or the osu!lazer install directory on Windows) into `refs/`:
   - `osu.Framework.dll`
   - `osu.Game.dll`
   - `osu.Game.Rulesets.Mania.dll`
   - `osuTK.dll`
   - `Realm.dll`
2. Build:
   ```bash
   dotnet build osu.Game.Rulesets.Mania2P.csproj -c Release
   ```
3. Copy `bin/Release/net8.0/osu.Game.Rulesets.Mania2P.dll` to your osu!lazer `rulesets/` directory.
