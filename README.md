   # Bunny Parkour

   3D mobile parkour game made in Unity 6 (URP).
   Play as a bunny, jump across floating islands, collect carrots and reach the portal.

   ## Final Exam - Team Qoyan Studio (CSS4008)

**Engine:** Unity 6000.6.0f1, URP. **Platform:** Android (IL2CPP, ARM64, min SDK 26).
**Package:** com.qoyanstudio.bunnyparkour, version 1.0.0.
**Git:** https://github.com/Zhanserk/BunnyParkour (each member works in an own branch and merges with a pull request).

| Member | Part | Main files |
|---|---|---|
| Zhanserik Zhumabaiuly (captain) | Enemies + AI: fox, goat, hedgehog, wolf, stomp | `Fox.cs`, `Goat.cs`, `Hedgehog.cs`, `Needle.cs`, `Stomp.cs`, `FoxStats`, `GoatStats`, `HedgehogStats`, `WolfStats`, `StompStats` |
| Serikzhan Rustam | Levels + balance: 3 levels, flags, timer and stars, jump pad, falling platform, switch bridge | `Checkpoint.cs`, `JumpPad.cs`, `FallingPlatform.cs`, `SwitchButton.cs`, `LevelManager.cs`, `LevelData`, `docs/BALANCE.md` |
| Zhakayev Zharylkasyn | Player + controls: fall to flag, Bounce, ground check, coyote time, jump buffer, double jump, dead zone | `PlayerController.cs`, `Health.cs`, `PlayerStats` |

**How to run:** open the folder in Unity Hub with Unity 6000.6.0f1, open `Assets/Scenes/MainMenu`, press Play.
Controls on the phone: joystick on the left, jump button on the right (double jump in the air).

**Licences:**
- 3D models: Kenney (Pets, Food), CC0 - `Assets/Models/License_Kenney_CC0.txt`
- Fonts: Lilita One and Noto Sans Black, SIL Open Font License - `Assets/Fonts/*OFL.txt`
- Sounds and music: own work, generated with a Python script (see "Sounds and music" below)
- Ads: Google AdMob with Google test IDs only

AI use (Claude Code, Claude chat, ChatGPT) is written in `DECISIONS.md` and `AI_LOG.txt`.

## Assignment 11 - Data and Saves

**Where the data is**

| What | Where |
|---|---|
| Balance numbers (speed, jump, HP, enemy times and ranges) | `Assets/Data/PlayerStats`, `FoxStats`, `HedgehogStats`, `GoatStats` |
| Levels (scene, spawn position, carrots goal, par time) | `Assets/Data/Level_01`, `Level_02`, `Level_03` |
| Data scripts (ScriptableObjects, SaveData, SaveSystem, SaveManager) | `Assets/Scripts/Data` |
| Level and menu scripts | `Assets/Scripts/LevelManager.cs`, `MainMenuUI.cs`, `MusicVolume.cs` |

To change the balance, select an asset in the Project window and edit it in the Inspector. No code change is needed.
How the scripts are connected: see `SCRIPT_MAP.md`. Decisions and AI use: `DECISIONS.md`, `AI_LOG.txt`. Video script: `VIDEO_SCRIPT.md`.

**Where `save.json` is** (`Application.persistentDataPath/save.json`; the Console prints the full path at start):

- Windows (also the Unity Editor): `C:\Users\<user>\AppData\LocalLow\<Company>\<Product>\save.json`
  (now `DefaultCompany\Midka3d`, taken from Player Settings)
- iPhone: `Documents/save.json` inside the app sandbox (`/var/mobile/Containers/Data/Application/<id>/Documents`)
- Android: `/storage/emulated/0/Android/data/<package name>/files/save.json`

What is saved: `version`, `unlockedLevel`, `bestTimes[3]`, `musicVolume`.

**Test "broken save file"**

1. Press Play, then Stop (this creates `save.json`). Find the path in the Console line `Save file path: ...`.
2. Open `save.json` in Notepad, replace everything with `{ not json`, save.
3. Press Play. The game does not crash. The Console shows a warning: `Save file is broken, using default values.`
   Only Level 1 is open. (The same happens if the file is empty or deleted.)
4. When you press Stop, the game writes a fresh valid `save.json` with default values.

## Sounds and music (Assignment 12)

All files below were **generated for this project with a Python synthesis script** (sine, square, saw,
triangle waves and filtered noise). No samples from other people are used. Source: own work (made with
the help of Claude Code, see `AI_LOG.txt`). License: own work, free to use in this project.
The old sound files of unknown origin were deleted.

| File | Event | Folder |
|---|---|---|
| `jump1.wav`, `jump2.wav`, `jump3.wav` | jump (random variant) | `Assets/Audio/SFX` |
| `land.wav` | landing | `Assets/Audio/SFX` |
| `pickup1.wav`, `pickup2.wav`, `pickup3.wav` | carrot (random variant) | `Assets/Audio/SFX` |
| `heal.wav` | heart | `Assets/Audio/SFX` |
| `hurt1.wav`, `hurt2.wav`, `hurt3.wav` | damage (random variant) | `Assets/Audio/SFX` |
| `death.wav`, `lose.wav` | bunny dies, then lose jingle | `Assets/Audio/SFX` |
| `win.wav` | portal reached | `Assets/Audio/SFX` |
| `ui_click.wav` | every UI button | `Assets/Audio/SFX` |
| `fox_windup.wav` | fox warning before the bite | `Assets/Audio/SFX` |
| `hedgehog_aim.wav`, `needle_shot.wav` | hedgehog aiming, shot | `Assets/Audio/SFX` |
| `goat_windup.wav`, `goat_dash.wav` | goat warning, dash | `Assets/Audio/SFX` |
| `music_menu.wav` | calm loop: MainMenu and Win | `Assets/Audio/Music` |
| `music_level.wav` | faster loop: Level1-3 | `Assets/Audio/Music` |

**Mixer** `Assets/Audio/GameMix.mixer`: `Master > Music > Tracks`, `Master > SFX`, `Master > UI`.
Exposed: `MusicVol`, `SFXVol`, `MasterVol`. Snapshots `Normal` and `Paused` (muffled music, -6 dB).
Volumes are saved in `save.json` (`musicVolume`, `sfxVolume`). An old save without `sfxVolume` uses 1.
Repeated sounds use a random clip (not the same one twice) and a random pitch 0.92-1.08.


## Juice (A13)

Small effects that make hits and pickups feel better. Made with the help of Claude Code, see `AI_LOG.txt`.
The button **FX ON / FX OFF** (bottom center in every level) switches all of it off for before/after video.
FPS counter is next to it (big text, for Unity Remote). The game is limited to 60 FPS.

| Event | Effect | Where |
|---|---|---|
| Bunny hurt (fox bite, needle, goat hit, spikes) | orange sparks, white flash, shake 0.2 s, hit stop 0.05 s | `Health.Hurt()`, `FX_Hit` |
| Carrot | small gold sparkles, no shake | `PlayerController`, `FX_Carrot` |
| Heart | pink sparkles, no shake | `PlayerController`, `FX_Heart` |
| Jump and landing | dust under the feet | `PlayerController`, `FX_Dust` |
| Death (HP 0 or fall) | red burst, shake, 0.4 s pause, then restart | `Health.Die()`, `FX_Death` |
| Portal (win) | confetti, 0.6 s pause, then next scene | `PlayerController`, `FX_Confetti` |
| Needle hits ground or bunny | small puff, needle disappears | `Needle`, `FX_NeedleHit` |
| Always | Bloom, Color Adjustments, Vignette on a Global Volume | `JuiceVolumeProfile`, camera Post Processing on |

Particle prefabs are in `Assets/Prefabs/FX`: Looping off, Stop Action Destroy, Rate over Time 0, one Burst (12-30),
Start Lifetime 0.2-0.5 s, Max Particles 50, alpha 255 -> 0 and size 1 -> 0 over lifetime, material URP Particles Unlit
(Transparent, Additive). Volume: Bloom (threshold 1, intensity 0.4, Downscale Quarter, High Quality Filtering off),
Color Adjustments (contrast 10, saturation 10), Vignette 0.25.

The white flash needs the Shader Graph **BunnyFlash** made by hand: see `SHADER_GRAPH_STEPS.md`. Before that the flash
does nothing (the game still works). Everything was built by the editor script `Bunny/Setup Juice` and can be checked
with `Bunny/Check Juice`. Not tested yet on the iPhone.
