# Architecture

Status: rules verified by tests in the cloud. **The Unity layer has never been opened in Unity.** It only compiles against stubs.

## Shape

```
UnityProject/Assets/LifeGame/
  Core/      All rules. Pure C# 9, .NET Standard 2.1, no engine references. Tested.
  Unity/     Reads input, calls Core, draws the result. Makes no decisions.
  Editor/    Creates the scene, URP assets and builds from code.
  Resources/Content/   Chapter JSON (Game Director)
  Art/       Models (Art Director). Missing models fall back to greybox.
  Generated/ Made by "LifeGame/Create Home Scene". Commit it after the first run.
tests/       Core.Tests, a fixture chapter, and the stub compile check
```

## Core

| File | Job |
|---|---|
| `ContentLoader`, `ContentValidator` | Read chapter JSON and enforce `contracts/CONTENT.md`. Every problem is listed at once |
| `GameSession` | State machine and the only owner of progress. Saves after every change |
| `ScenePlay` | Walking, targeting and text. `MomentPlay`, `PackingPlay` and `NewRoomPlay` differ only in what completing something does |
| `Verbs` | `HoldVerb`, `DrawVerb`, `StayVerb`. `drawMetres` comes from content; Hold and Stay times are constants. Add a verb with one class and one row in `Verbs.Known` |
| `SaveData`, `SaveService` | Format and safety rules. Storage sits behind `ISaveStorage` |

```
Title -> Moment x3 -> Packing -> NewRoom -> LastShot -> EndCard
                         ^------- Pack again ------------'
```

## Rules the code guarantees

- An object is in one place: unfound, house, box or new room (`GameSession.PlaceOf`).
- Effects apply once per life. Finding again, reloading and packing again never repeat them.
- Continue resumes the saved phase. A finished chapter resumes at its ending; only "Pack again" reopens packing.
- Finished runs are never rewritten and survive "Start over". The newest 200 are kept.
- Letting go or walking away pauses a verb. Nothing resets it until the scene is left.

## Saves

- One JSON slot, `life`, with `version: 1`. Progress is stored by ID.
- **Corrupt or impossible:** copied to `life.corrupt`, then a new life can start.
- **Newer version, or storage that cannot be read:** never overwritten. The game plays on and says it is not saving.
- Desktop writes a temporary file and swaps it in. Web uses PlayerPrefs.
- Changing the format: raise `CurrentVersion` and convert old versions in `SaveData.TryParse`.

## Models

- Dioramas match by file name (`<moment_id>`, `letting_go`, `new_room`). Props match by node name (`prop_<memory_id>`, `box_open`, `dust_sheet`).
- Content X is authoritative. Anchors more than 0.05 m off are logged as errors and not followed.
- A model whose exit is left of its start is turned 180 degrees, which corrects default Blender export axes.
- In `new_room`, `kept_<memory_id>` shows only once unpacked and `left_<memory_id>` only when not packed. Without them, props sit near their station.
- `DioramaMotion` moves `part_*` nodes from verb progress and brightens the target's `mem_*` node. Found objects load in their finished pose. Missing nodes are skipped; a memory with no `mem_*` node gets a floor marker.
- `SetLighting` holds each set's sun and gradient ambient, copied from `SUN` and `WORLD` in `art/blender/moments/*.py`. Update both together. Intensities are untuned guesses.
- The hero ages with the head and root scales in `ART_BIBLE.md`.

## Commands

Cloud or Mac, .NET 8 SDK only:

```
tools/test.sh
```

Mac, from the repository root:

```
U=/Applications/Unity/Hub/Editor/6000.3.30f1/Unity.app/Contents/MacOS/Unity
$U -batchmode -quit -projectPath UnityProject -executeMethod LifeGame.Editor.ProjectSetup.CreateHomeScene -logFile -
$U -batchmode -quit -projectPath UnityProject -executeMethod LifeGame.Editor.ProjectSetup.BuildMac -logFile -
$U -batchmode -quit -projectPath UnityProject -executeMethod LifeGame.Editor.ProjectSetup.BuildWeb -logFile -
```

The first command must run alone, because switching on the Input System needs an editor restart; builds refuse to run until it is on. If it logs that it could not switch it on, follow the instruction in the log.

Running it again, or building, keeps an existing `Home.unity` and only refreshes its model references. The menu item asks before replacing it. URP and player settings are written once, when the pipeline asset is first made, so later tuning survives. Builds stop if an open scene has unsaved changes.

Commit `Generated/`, `ProjectSettings/`, `packages-lock.json` and every `.meta` file it creates.

## Not built yet

Animation, audio, pause menu, key remapping, text sizes, reduced motion, captions, Draw-as-Hold, and carrying the box between chapters.
