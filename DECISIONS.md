# DECISIONS - Bunny Parkour, Assignment 10 (Three Enemy Types)

2026-11-09  Asked Claude Code to build enemy models (fox, hedgehog, goat) from
primitives, new islands and the NavMesh, without gameplay scripts. It moved Hero
above FoxIsland for testing - I moved it back to Island1.

2026-11-11  Wrote the Fox patrol myself with hints (enum, switch, SetState,
waypoints). Then asked Claude chat for the full Fox FSM (Patrol, Chase, Attack,
Rest). It was too complex for me to explain, so I asked for a simpler version
and moved the speed to the NavMeshAgent in the Inspector.

2026-11-12  Asked Claude chat for Hedgehog, Goat and Needle in the same FSM
pattern as my Fox. Added a rule: enemies attack only if the bunny has not
passed them yet, so there are no attacks from off-screen.

2026-11-12  Playtest: 1 tester (my sister) on the iPhone, [4] tries. She said
the phone controls are hard. Changed Goat windUp 0.7 -> 1.0 s and Hedgehog
aimTime 0.8 -> 1.0 s to give more time to react. Only one tester because of
time.


# DECISIONS - Bunny Parkour, Assignment 11 (Data and Saves)

2026-11-19  Asked Claude Code (an AI agent) to do the whole assignment from one prompt:
balance data in ScriptableObjects, three LevelData assets with a LevelManager, a JSON
save system, a menu with level select, music volume and reset, the documents, the git
commits and the merge to main. Claude Code wrote the code, created the assets, edited
the scenes and made the commits. I did not write these scripts myself.

2026-11-19  My unfinished enemy rewrite was committed first as "WIP: rewrite enemies" and
pushed to the branch rewrite-enemies. That branch is NOT merged into main. The work for this
assignment is on feature/data-saves, which starts from main (the Fox, Hedgehog, Goat and Needle
from pull request #3), not from my rewrite. So my own rewrite is not in this assignment.

2026-11-19  Balance numbers moved into four assets in Assets/Data: PlayerStats, FoxStats,
HedgehogStats, GoatStats. Values were taken from the Inspector in the scenes and prefabs;
they are the same as the old defaults in the code, so the game plays as before.

2026-11-19  Numbers that were hidden in the code were also moved: Fox arriveDistance (0.3 m),
biteExtraRange (0.3 m), eyeHeight (1 m); Goat hitDistance (1.2 m); Health damage and heal
amount (1 and 1) and the blink count and interval. NavMeshAgent speed is not in the code,
it stays on the NavMeshAgent component in the Inspector.

2026-11-19  Left in the code on purpose: the 0.1 stick threshold in PlayerController
(input, not balance) and the SaveSystem constants (3 levels, default volume 0.8).

2026-11-19  OPEN QUESTION FOR ME: the Assignment 10 playtest note above says Goat windUp
became 1.0 s and Hedgehog aimTime 1.0 s. In Level3 on main the Inspector still has 0.7 and 0.8.
Claude Code kept the Inspector values (0.7 and 0.8), because the prompt said the Inspector wins.
I must check which numbers are right and change them in GoatStats and HedgehogStats if needed.

2026-11-19  Level3 spawn is (0, 0.05, 0) and not (0, 0, 0). Level1 and Level2 already
use 0.05 so the collider does not start inside the island. Same idea here.

2026-11-19  carrotsGoal is the real number of carrots in each scene (3, 3, 3), read by the
editor script when the assets were made. parTime (60, 90, 150 s) is a guess by Claude Code,
not measured. parTime is only printed in the Console after a level; gameplay does not use it yet.

2026-11-19  SaveManager is created by [RuntimeInitializeOnLoadMethod] before the first scene,
not placed in MainMenu. Reason: it also works when I press Play directly in Level3.

2026-11-19  Music volume = the volume set in each scene (0.3 / 0.25 / 0.7) x the slider value.
The default slider value is 0.8, so the music is about 20% quieter than before. Simple formula
chosen on purpose. The volume is saved on every slider move (the file is tiny).

2026-11-19  Reset Progress keeps the music volume (it is a setting, not progress).
The Play button still starts Level 1; Level Select is the way to jump to another level.

2026-11-19  MainMenu got a SafeArea panel and its Canvas Scaler Match changed from 0.5 to 1
(same as the level scenes), because the longer menu would be cut on wide phones.

2026-11-19  Tests done by Claude Code in Unity batch mode: 9 SaveSystem checks (no file,
empty file, broken file, wrong bestTimes size, values out of range, missing fields, save and
load again, reset): all passed. Compile: no errors. All new fields in the scenes are filled
(no None). NOT tested: the game on iPhone, playing the levels by hand, and how the menu looks
(preview screenshots in batch mode were empty). I must check these myself.

STUDENT REVIEW: ...


# DECISIONS - Bunny Parkour, Assignment 12 (Sound Pass)

2026-11-26  Asked Claude Code (AI agent) to do the whole Sound Pass from one prompt: sounds,
mixer outputs, music manager, volume sliders, pause snapshot, event sounds, documents, commits
and the merge to main. I made the mixer GameMix.mixer myself before that. Claude Code wrote the
code, generated the sounds, edited the scenes and made the commits. I asked for commits without
a Claude co-author line; the use of AI is recorded here and in AI_LOG.txt.

2026-11-26  My earlier commit "Delete Comment" had also removed DECISIONS.md, SCRIPT_MAP.md and
VIDEO_SCRIPT.md. Claude Code restored DECISIONS.md and SCRIPT_MAP.md from git because this
assignment needs them. VIDEO_SCRIPT.md (Assignment 11) was not restored.

2026-11-26  Sounds are synthesized with a Python script instead of downloading Kenney packs.
Claude Code did not try the download: synthesis gives clear ownership and license. They sound
simple (retro style). I can replace any of them later.

2026-11-26  A new prefab Assets/Resources/AudioRoot is created before the first scene and is not
destroyed: MusicManager (2 sources, 1 s crossfade on unscaled time) and SoundManager (death,
lose, win, click, volumes). So death, lose and win sounds are not cut by a scene reload, and no
script creates AudioSources for single sounds. The old Music objects are disabled, not deleted.

2026-11-26  On death both sounds play: death, then lose 0.6 s later. Win plays at the portal on
every level. The Win scene uses the calm menu music. The landing sound plays only if the bunny
falls faster than 2 m/s.

2026-11-26  Enemy audio is 3D with linear rolloff, full volume up to 5 m, silent after 40 m (the
camera is the listener and is far from the enemy). Warning sounds start when the warning
starts: Fox enters Attack, Hedgehog enters Aim, Goat enters WindUp.

2026-11-26  The sliders control Music and SFX only; button clicks (UI group) are not changed by
them. Music default 0.8 is about -2 dB. The old per-scene music volumes (0.25-0.7) are not used
now, loudness is set inside the files and by the mixer. The main menu was rearranged (title a
bit smaller) to fit two sliders, each 120 px high.

2026-11-26  Checked in Unity batch mode: compile 0 errors; every AudioSource has a mixer group;
one AudioListener per scene; all 21 buttons have the click sound; no empty sound fields; menu
layout has no overlaps; old save.json without sfxVolume gives sfx = 1. NOT checked: how it
sounds, the crossfade, the pause muffling, and anything on the iPhone. I must listen myself.


STUDENT REVIEW 2026-11-26: I made the AudioMixer myself (groups, exposed
volumes, Normal and Paused snapshots). I listened to every sound in the game
and checked the sliders, the pause and the crossfade. I set the hedgehog
cooldown back to 1.0 s to match my Assignment 10 playtest.

# DECISIONS - Bunny Parkour, Assignment 13 (Juice Pass)

2026-12-03  Asked Claude Code (AI agent) to do the whole Juice Pass from one prompt: particles on 8 events,
hit flash, camera shake, hit stop, post-processing, FPS counter and an FX ON/OFF switch. It wrote the scripts,
an editor script (Bunny/Setup Juice) that built the prefabs and filled the scenes, and the documents. I did not
type these scripts myself. I asked for commits without a Claude co-author line.

2026-12-03  RISKY 1, new Material: the hit flash uses MaterialPropertyBlock (_FlashAmount), so no material copy is
created. If the material has no _FlashAmount (still URP/Lit), HitFlash does nothing and the game works. The flash is
visible only after I build the BunnyFlash Shader Graph by hand (SHADER_GRAPH_STEPS.md) and put it on PetChar.mat.

2026-12-03  RISKY 2, WaitForSeconds: hit stop sets timeScale to 0, and a normal WaitForSeconds would never finish
then, so it uses WaitForSecondsRealtime. OnDisable always sets timeScale back to 1, and PauseMenu calls
HitStop.Cancel() so a pause pressed during a hit stop is not undone. The death (0.4 s) and win (0.6 s) delays also use
Realtime and set timeScale = 1 before LoadScene.

2026-12-03  RISKY 3, shake vs CameraFollow: CameraFollow moves the camera from its current position every frame, so a
shake left in the position would pull the camera away. CameraShake removes its offset in Update (before CameraFollow)
and adds a new one in LateUpdate with execution order 100 (after CameraFollow). Shake only on damage and death.

2026-12-03  The Needle used to fly through the bunny and the ground; now it disappears with a puff when it touches the
ground or the bunny. Bunny can still be hurt by it as before. NOT tested: I did not play the game, not in the editor
and not on the iPhone or Unity Remote. Only checked: compile with 0 errors and the Bunny/Check Juice script
(prefab settings, empty fields, Volume and the camera Post Processing flag in all 5 scenes).

STUDENT REVIEW: ...


# DECISIONS - Assignment 14-15 (Release Sprint)

2026-12-10  Started the release from main (full game weeks 9-13), new branch release/sprint. My hand-written
A11 branch myy-11assidment stays for practice, it does not have sound (A12) and juice (A13).

2026-12-10  A: Asked Claude for AdMob. Checked every ID starts with ca-app-pub-3940256099942544 (Google test IDs).
The reward (+1 life) is given ONLY inside rewarded.Show(reward => ...), not in OnAdFullScreenContentClosed,
so closing the ad early gives nothing and the death screen stays. One ad life per level try (usedLife).
Interstitial only after a level is finished (LoadNext), and lastFullScreenAd starts at 0, so the first one
comes after 3 minutes of play, not right after level 1. Banner only in MainMenu and Win, destroyed in levels
so it never covers the joystick, jump button or HP.

2026-12-10  B: Pooled the hedgehog needles (ObjectPool<Needle>, max 10). Needle Start() -> OnEnable() so the
life timer resets every time it leaves the pool; Destroy -> pool.Release with an activeSelf guard against double
release. Kept a usePool checkbox on Hedgehog to measure the Profiler before/after. Keystore lives outside the
project folder; *.keystore, *.jks, *.aab, *.apk are in .gitignore.

2026-12-10  C: The agent suggested the Unity Localization package. I chose a small own Loc class instead: the
English text already in the scene is the key, Loc translates all TMP texts after a scene loads. Less setup, I can
explain every line. LilitaOne has no Cyrillic, so Noto Sans Black (OFL, checked all 9 Kazakh letters) is added as
a fallback font. Kazakh texts: [I read them myself / changed: ...].

2026-12-10  Editor work: the agent wrote Assets/Editor/ReleaseSetup.cs (menu Bunny/Release/1..6) so the manual
steps from RELEASE_STEPS.md (App ID, Kazakh font, menu buttons, death screen in 3 levels, Player Settings) are done by
code instead of by mouse. Only compiled in batch mode (0 error CS); the menu items were NOT run by the agent, I run them.
Problems on the way: the ads plugin class GoogleMobileAdsSettings is internal, so the script uses reflection; Unity 6.6
does not accept min SDK below 26 (API 24 is obsolete), so the check says 26, not 24. [after I run it: what went wrong / what I fixed]

STUDENT REVIEW (A14-15): [write what you tested on the 2 phones and what you fixed]

2026-12-10  Ads did not start at all: the agent called MobileAdsEventExecutor.ExecuteInUpdate before
MobileAds.Initialize, but that executor only exists after Initialize. Fixed: the consent callback sets a flag,
Ads.Update() starts the ads. In the Editor the Google test banner, interstitial and rewarded now show.

2026-12-10  The Android build failed: the project path had Cyrillic letters ("Рабочий стол"), Android tools need
ASCII. Moved the project to C:\Projects\BunnyParkour. Keystore passwords are not saved by Unity, I type them
before each build. APK and signed AAB (IL2CPP, ARM64, version 1.0.0, code 1) are built.

2026-12-10  No Android phone was available. Ads, languages and the death screen were tested in the Unity Editor;
touch controls on my iPhone with Unity Remote. The APK is NOT tested on a real Android phone yet.


# DECISIONS - Final Exam

2026-12-11  Zhanserik: asked Claude Code to make the three levels bigger without changing game scripts. It built them in a
copy of the project with a Unity editor script (not in the repo) and added islands, spinners, hammers, spike traps,
mountains and clouds. Carrots per level went from 3 to 5 / 6 / 7. The moving obstacles use Animator clips, no new scripts.

2026-12-11  Checked in the Unity Editor by a test bot: it jumped between the new islands, rode the new platforms and was
hurt by each new obstacle type. NOT tested yet: playing the levels by hand, FPS and the game on a phone. Open problem:
the levels are long now, but a fall still restarts the level, so Rustam and Zharylkasyn add checkpoints.

### 2026-12-12 — Zharylkasyn: Player & Controls

- Implemented checkpoint respawning, fall damage, and bounce mechanics.
- Fixed ground detection using collision contact normals.
- Added coyote time, jump buffer, double jump, and joystick deadzone.
- Tested player mechanics in Test_Player. Integration with actual checkpoint flags and trampolines is still pending.

### 2026-12-11 — Rustam: Levels & Balance

2026-12-11  Fog. I asked Claude Code for light fog on the levels without scripts. Fog was already on, but it started
at 40 m, so it was almost invisible. Level1 and Level2 now use 15-120 m. On Level3 the dark purple fog was lost against
the night mountains, so I asked to redo it: a lighter colour and 10-100 m.

2026-12-11  Heart pickup. I asked for a red heart shape instead of the pink ball. Claude Code made a heart mesh
(Assets/Art/Map/Heart.asset) and changed only the prefab, so all hearts on the levels changed at once. No new scripts.

2026-12-11  Bug I found: after the rewarded ad the bunny came back in the air, where it died. I wanted it to come back
on the last platform. Claude Code's first fix compiled, but I played and nothing had changed. The second time it
looked at the running game in my Unity and found the cause: the Rigidbody uses Interpolate, so physics moved the bunny
back to the old place. Now Health.cs remembers the last platform with the tag Ground, and Revive() turns Interpolate off
while it moves the bunny. Checked on Level1: fall, ad, the bunny is on the same island.

2026-12-11  For that bug Claude Code started to make a copy of the project for tests. I stopped it and told it to
delete the copy and test in the open Unity instead.

### 2026-12-12 — Rustam: Levels & Balance

2026-12-12  Moving platforms. The blue cube became a bunny platform: pink top, gold frame, white paw, glowing engine.
Only the prefab and materials changed; movement, size and colliders are the same. Checked on Level1 only.

2026-12-12  Merged feature/player-final into my branch, because the flags need SetRespawn from Zharylkasyn. Claude Code
solved the conflict in Health.cs: his return to the flag and my return after the ad now both use one method, MoveTo().
For PlayerStats I took his values (jump 8, double jump 6). Zharylkasyn must know that his file changed.

2026-12-12  Checkpoints. Checkpoint.cs: the bunny touches the flag, the flag turns green and saves the return point.
The bool "active" makes each flag work once, so going back to flag 1 does not replace flag 2. I placed 7 flags:
2 / 2 / 3. Checked on Level3 in Play: after a fall HP goes from 3 to 2 and the bunny returns to the flag.

2026-12-12  Timer and stars. The stars are counted in LevelData.Stars(time): up to parTime 3 stars, up to
parTime x 1.5 2 stars, slower 1 star. The menu shows them from the saved best time. The timer uses Time.deltaTime, so
it is the same at 30 and 60 FPS. The menu gave a NullReferenceException before the star rows were set in the
Inspector; fixed with an empty array as the default value.

2026-12-12  Jump pads, one per level. JumpPad.cs calls Bounce() of the player. The speed is in PlatformStats, so I can
change it without code. We took 12 and not 14: with 14 the bunny flies about 10 m up and can miss the islands, with 12
about 7 m. Checked on Level1 only.

2026-12-12  Falling platforms, one on Level2 and one on Level3. FallingPlatform.cs is an enum with four states: Idle,
Shaking (0.5 s), Falling (1 s), Waiting (2 s). One enum instead of several bools, because the platform must always be in
exactly one state. Claude Code noticed that the bunny could come back after the ad on a platform that had already
fallen, so I agreed to one more line in Health.cs: falling platforms are not remembered as the last platform.

2026-12-12  Claude Code had put the falling platforms next to moving ones, and they got in each other's way. I noticed
it and asked to keep only the falling ones. Two moving platforms were removed, the falling ones moved to the middle of
the gap. They are now the only way there. Claude Code did this in my Unity Editor and checked the jumps on both levels.

2026-12-12  Switch and secret bridge on Level2 and Level3. SwitchButton.cs lowers the button and turns on the bridge
with SetActive(true). The script is on the button, not on the bridge, because an inactive object gets no touches.
Checked on both levels: press, bridge, secret island, heart.

2026-12-12  Balance. The old parTime (60 / 90 / 150 s) was a guess from Assignment 11. I have 9 finished runs in the
Unity Console, 3 per level, and all of them gave 3 stars. Claude Code collected the times and suggested 40 / 55 / 75 s.
Now 4 of the 9 runs give 3 stars and 5 give 2. The table is in docs/BALANCE.md. The levels were changed between
the runs, so the numbers are not final.

2026-12-12  How we worked: Claude Code wrote the scripts and prefabs. After each step it asked me two questions about
the code and corrected my answers, so that I can explain it at the exam.

2026-12-12  NOT done yet: new enemies on the levels and new time runs with them.
NOT tested: the game on a phone with these changes. Claude Code did not check the jump pads on Level2 and Level3, the
number of stars shown in the menu, or the whole Level2 and Level3 after the platforms were moved.

### 2026-12-13 — Rustam: Levels & Balance

2026-12-13  Enemies on the levels. I asked for one enemy type per level: the fox on Level1 (Island10, before the portal),
the goat on Level2 (Island13), hedgehogs on Level3. The old fox and goat were removed from Level3. Each island with a
walking enemy has its own NavMeshSurface. The enemy scripts and prefabs of the fox and the goat are Zhanserik's.

2026-12-13  Wolf at the end of Level3 (Arena), no new scripts. It uses the same Fox.cs with other numbers (WolfStats:
sees 8 m, 3 stomps to defeat). The walk animation comes with the Kenney model. Claude Code made the attack animation: a
Timeline on the red WarnRing. Fox.cs turns the ring on only in the Attack state, so the attack plays at the right moment.
Weak point: without a script the wolf also moves its legs while it rests or is stunned.

2026-12-13  Claude Code first put one hedgehog behind the grey rock, where it was not visible but could shoot. It saw
this in Play and moved the hedgehog to the side. It placed everything with a temporary editor tool, which is deleted.
Checked in the Editor, with the bunny moved next to each enemy: all enemies attack, 3 stomps defeat the wolf.
NOT tested: the whole levels from start to end with enemies, new time runs, the phone.

2026-12-13  I noticed that the hedgehog shot through the grey rock on Level3. Needle.cs stops a needle only at objects
with the tag Ground, and the rock was Untagged. Fix without code: the tag of the rock is now Ground. Checked in Play: the
bunny stood behind the rock for about 9 seconds and HP stayed 3. The red aim line still goes through the rock.

2026-12-13  I asked for a bigger fox island on Level1 and a shorter Level3. Level1: Island10 is now 16x16 m (was 10x10),
with a grey wall in the middle like the one from Level3; the fox walks around it. Level3: only one hedgehog is left. The
other two and their islands (FoxIsland with the grey rock, GoatIsland) are removed and the rest is moved closer, so the
level is 35 m shorter. Claude Code did it with a temporary editor tool, which is deleted. The first try also moved the
secret heart island to the wrong place; it saw this in the Game view and put it back.
Checked in Play, with the bunny moved to each place: the fox patrols, chases and bites, the jump to the hedgehog island
works, the hedgehog shoots, the wolf chases. NOT tested: both whole levels from start to end, new time runs, the phone.



### 2026-12-12 — Zhanserik: Enemies + AI

2026-12-12  Stomp. I typed Stomp.cs and StompStats myself, Claude Code only gave the steps. It did not work at first:
I wrote OCollisionEnter (no "n"), so Unity never called it and there was no error. Claude Code read my file and found it.
The hero pivot is at the feet: from the side dy is about 0, from above 1.08, so headHeight = 0.8.

2026-12-12  Fox and goat: first stomp = Stunned, second = defeated (stompsToDefeat in FoxStats and GoatStats).
I forgot "break" in the new Stunned case and got error CS8070, fixed it. At first the goat could be stomped only
while Stunned, but it was too hard to play, so now it works like the fox. The hedgehog has no stomp, you dodge it.

2026-12-13  After the merge Stomp calls Bounce() from Zharylkasyn's PlayerController instead of setting the speed
itself, so the double jump works again after a stomp. The fox and goat on Level3 had two Fox/Goat scripts after the
merge (one from the scene, one from the prefab). I copied the values and removed the scene one.

2026-12-13  Wolf needles without new code: the wolf has Fox.cs (WolfStats) and also Hedgehog.cs (WolfNeedleStats:
fov 360, cooldown 2.5 s). Claude Code set up the prefab for me. Checked in Play: it chases, bites, shoots, 3 stomps
defeat it. Weak point: both scripts turn the wolf. NOT tested: the whole game on an Android phone.



2026-12-13  First time runs with enemies, in the Editor: Level1 41.6 and 38.9 s, Level2 88.7 s, Level3 97.7 and 98.5 s.
Only one Level1 run gives 3 stars, and the Level2 run gives 1 star. That is only one or two runs per level, so I did not
change parTime yet. The last Level3 run was made before the wolf got needles. The table is in docs/BALANCE.md.

2026-12-13  Bug after a merge: on Level3 the bunny lost 1 HP at the start. The Hero was saved near the arena after a wolf
test, and it fell before the level began. Claude Code found it in Play and set the Hero back to 0, 0, 0. HP is 3 again.



### 2026-12-13 — Zharylkasyn: Player & Controls

- Asked ChatGPT to improve player controls and checkpoint respawning.
- The initial coyote time and jump buffer were difficult to verify. I temporarily increased the timers to 0.5 seconds and used debug logs to investigate the problem.
- After testing, I removed the debug logs and restored both timers to 0.12 seconds.
- After merging, I tested checkpoint respawning and jump pads in the integrated game. I also recorded gameplay on an Android phone.
