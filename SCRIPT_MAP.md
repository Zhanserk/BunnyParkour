# SCRIPT_MAP - how scripts and data are connected (Assignment 11)

A simple map. Arrow `A --> B` means "A reads from B" or "A calls B".

## 1. Balance data (ScriptableObject assets in `Assets/Data`)

```
PlayerStats.asset     <-- PlayerController (speed, jump, fall height)
                      <-- Health (max HP, damage, heal, blinking)

FoxStats.asset        <-- Fox (view range, angle, windUp, rest ...)
HedgehogStats.asset   <-- Hedgehog (range, aim time, cooldown)
                      <-- Needle (speed, lifetime)
GoatStats.asset       <-- Goat (range, windUp, dash speed/time, stun time)
```

Each script has `[SerializeField] XStats stats;` and reads `stats.field`.
The numbers are not in the code any more. To change the balance: select the
asset in the Project window and edit it in the Inspector.

## 2. Levels (Level1 / Level2 / Level3 scenes)

```
Level_01.asset ┐
Level_02.asset ├──> LevelManager (one script, one object per level scene)
Level_03.asset ┘        │
                        ├─ puts Hero on spawnPosition
                        ├─ writes displayName into LevelText
                        ├─ tells PlayerController the carrotsGoal
                        ├─ counts the time
                        └─ Complete(): saves best time, unlocks next level
                                 ▲
PlayerController (Hero touches the portal "Exit" with enough carrots)
```

## 3. Saves

```
SaveManager (created once, DontDestroyOnLoad)
   ├─ Awake:            SaveSystem.Load()
   ├─ OnApplicationPause(true): SaveSystem.Save()
   └─ OnApplicationQuit:        SaveSystem.Save()

SaveSystem (static) ── Data : SaveData { version, unlockedLevel, bestTimes[3], musicVolume }
   ├─ Load()          reads save.json; missing / empty / broken file -> defaults + warning
   ├─ Save()          writes save.json (JsonUtility, pretty print)
   └─ ResetProgress() unlockedLevel = 1, bestTimes = 0

save.json = Application.persistentDataPath + "/save.json"
```

Who uses `SaveSystem.Data`:

```
LevelManager.Complete()  --> writes unlockedLevel, bestTimes, then Save()
MainMenuUI               --> reads unlockedLevel, bestTimes (level buttons)
                         --> writes musicVolume (slider), ResetProgress()
MusicVolume (on Music)   --> reads musicVolume, sets AudioSource.volume
```

## 4. Main menu

```
MainMenu scene
  Canvas / SafeArea
    PlayButton, QuitButton        --> MenuButtons (old script)
    LevelButton1..3               --> MainMenuUI.LoadLevel(0..2) --> SceneManager.LoadScene(sceneName)
    MusicSlider                   --> MainMenuUI.OnMusicChanged --> SaveSystem + SoundManager.ApplyVolumes()
    SfxSlider                     --> MainMenuUI.OnSfxChanged   --> SaveSystem + SoundManager.ApplyVolumes()
    ResetButton                   --> MainMenuUI.ShowConfirm(true)
    ConfirmPanel: Yes / No        --> MainMenuUI.ConfirmReset() / ShowConfirm(false)
```

## 5. Sound (Assignment 12)

(`MusicVolume` from Assignment 11 was removed; the mixer does this job now.)

```
AudioRoot (Resources prefab, created before the first scene, DontDestroyOnLoad)
  MusicManager  <-- SceneMusic (one per scene: track) ; 1 s crossfade ; sources -> Tracks
  SoundManager  <-- Health.Die (death + lose)          ; sources -> SFX
                <-- PlayerController exit (win)         ; SFX
                <-- UiClickSound (every Button)         ; UI
                <-- MainMenuUI sliders (ApplyVolumes)   --> mixer MusicVol / SFXVol (dB)

Hero AudioSource (SFX, 2D)    <-- PlayerController: jump, land, carrot, heart
                              <-- Health: hurt
Fox AudioSource (SFX, 3D)     <-- Fox: enter Attack
Hedgehog AudioSource (3D)     <-- Hedgehog: enter Aim, shot
Goat AudioSource (3D)         <-- Goat: enter WindUp, enter Dash

PauseMenu --> mixer snapshots Paused / Normal (0.3 s, unscaled time)
RandomSound (class): random clip, not the same twice, pitch 0.92-1.08
```

## 6. Old scripts

`CameraFollow`, `MovingPlatform`, `SafeArea`, `MenuButtons` are the same as before.
New sound changes in old scripts are marked with `// Assignment 12`.


## 7. Juice (Assignment 13)

```
Health.Hurt()      --> JuiceSwitch.Spawn(FX_Hit)     (sparks)
                   --> HitFlash.Flash()              (_FlashAmount 1 -> 0 via MaterialPropertyBlock)
                   --> CameraShake.Shake()           (0.2 s, strength 0.15)
                   --> HitStop.Do()                  (timeScale 0 for 0.05 s, Realtime wait)
Health.Die()       --> coroutine Restart(): FX_Death + CameraShake, wait 0.4 s (Realtime), LoadScene
PlayerController   --> JuiceSwitch.Spawn: FX_Dust (jump, land), FX_Carrot, FX_Heart
                   --> exit: FX_Confetti, wait 0.6 s (Realtime), LoadScene (next)
Needle             --> OnTriggerEnter (Ground or Health): JuiceSwitch.Spawn(FX_NeedleHit), Destroy
PauseMenu.SetPaused(true) --> HitStop.Cancel()      (a hit stop must not undo the pause)

JuiceSwitch.On (static)  <-- every script above asks it first; button "FX ON/OFF" --> JuiceSwitch.Toggle()
                         --> turns Volume components on / off
CameraShake (Main Camera, execution order 100): Update removes old offset -> CameraFollow.LateUpdate -> LateUpdate adds new
FpsCounter:  TMP text, updates every 0.5 s; static Setup() sets targetFrameRate 60
JuiceSetup (Assets/Editor, editor only): builds FX prefabs, Volume profile, fills Hero, Needle and the 5 scenes
```
New changes in old scripts are marked with `// Assignment 13`.

## Release (Assignment 14-15): ads, saves, languages, pooling

```
Ads (auto-created, DontDestroyOnLoad)
  Start -> UMP consent -> CanRequestAds? -> MobileAds.Initialize -> load Rewarded + Interstitial
  sceneLoaded -> MainMenu/Win: Banner ON, levels: Banner OFF

Health.Die --> DeathScreen.Show (timeScale 0)
  "+1 life (ad)" --> Ads.ShowRewarded(GiveLife) --reward callback only--> Health.Revive (hp 1, back to start if fell)
  "Restart"      --> reload scene

PlayerController (portal) --> LevelManager.Complete --> SaveSystem.Save (save.json)
                          --> Ads.ShowInterstitialBetweenLevels (only if 3 min since last ad) --> next scene

LanguageButton --> Loc.Next --> SaveSystem.Data.language --> SaveSystem.Save --> reload scene
Loc (sceneLoaded) --> every TMP_Text: English text = key --> kk / ru / en
Health, PlayerController, MainMenuUI --> Loc.T("HP"), Loc.T("Carrots"), Loc.T("LEVEL") for texts set in code

Hedgehog --> ObjectPool<Needle>.Get (instead of Instantiate)
Needle   --> pool.Release (instead of Destroy) after lifetime or hit
```
