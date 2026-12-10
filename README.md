# osu!mania 2P (`osu-multiplayer-4k`)

Custom ruleset resmi untuk **osu!lazer** yang memungkinkan 2 pemain bermain **4K + 4K (8K)** di 1 PC dengan **note & Long Note (LN) yang 100% identik per klik** antara Player 1 (kiri) dan Player 2 (kanan), tanpa perlu convert file `.osz` secara manual.

## Fitur
- **Mod `2P` (`2P Identical (4K+4K)`):** Bisa dinyalakan/dimatikan langsung dari menu Mod Select (`F1` → Conversion). Otomatis mengonversi map apa saja ke 4K lalu menduplikasi setiap note & hold note secara identik ke kolom 1–4 (kiri) dan kolom 5–8 (kanan).
- **Custom Downscroll / Upscroll terpisah untuk 4K Kiri & 4K Kanan:** Player 1 dan Player 2 bisa memakai arah scroll berbeda (misal P1 Downscroll, P2 Upscroll), diatur langsung di **Settings → Rulesets → `osu!mania 2P`** atau di **Mod Customization** mod `2P`.
- **2 Mode Tampilan Stage:**
  - **Single 8K (Default):** Cocok dengan skin 8K yang diberi jarak tengah (`ColumnSpacing: 2,2,2,160,2,2,2`).
  - **Native Dual Stages (`4K + 4K`):** Opsi toggle di Mod Customization untuk memakai 2 stage 4K native osu!lazer (langsung cocok dengan skin 4K biasa).
- **Aman untuk akun:** Menggunakan sistem custom ruleset resmi osu!lazer (skor bersifat lokal/unranked).

## Cara Install (Pakai Release `.dll`)
1. Download `osu.Game.Rulesets.Mania2P.dll` dari halaman **Releases**.
2. Salin file `.dll` ke folder `rulesets` osu!lazer kamu:
   - **Linux:** `~/.local/share/osu/rulesets/`
   - **Windows:** `%AppData%\osu\rulesets\`
   - **macOS:** `~/Library/Application Support/osu/rulesets/`
3. Restart **osu!lazer**, lalu pilih ikon ruleset **`osu!mania 2P`** (ikon 👥) di toolbar pojok kiri atas.
4. Atur keybind di **Settings → Input → Key Binding Configuration → `osu!mania 2P`**:
   - Mode default: atur di **`8K`** (`Key 1`–`Key 4` = P1 kiri, `Key 5`–`Key 8` = P2 kanan).
   - Mode `Native Dual Stages`: atur di **`4K + 4K`** (`Key 1`–`Key 4` = P1 kiri, `Key 5`–`Key 8` = P2 kanan).
5. Atur arah scroll & scroll speed di **Settings → Rulesets → `osu!mania 2P`**.
6. Buka **Mod Select (`F1`) → Conversion**, lalu nyalakan mod **`2P`**.

## Cara Build dari Source
Membutuhkan **.NET 8 SDK**.

1. Salin 5 file referensi DLL berikut dari instalasi osu!lazer kamu (misal dari `osu.AppImage --appimage-extract` di Linux, atau folder instalasi osu!lazer di Windows) ke folder `refs/`:
   - `osu.Framework.dll`
   - `osu.Game.dll`
   - `osu.Game.Rulesets.Mania.dll`
   - `osuTK.dll`
   - `Realm.dll`
2. Build:
   ```bash
   dotnet build osu.Game.Rulesets.Mania2P.csproj -c Release
   ```
3. Salin hasil build `bin/Release/net8.0/osu.Game.Rulesets.Mania2P.dll` ke folder `rulesets/` osu!lazer.
