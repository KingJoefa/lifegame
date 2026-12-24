# Project review, 2026-12-24

Commit reviewed: `3b25e69` (the only commit, January 2026). Run in Godot 4.4.1 on Linux with a scripted player. Evidence marks: **[ran]** observed running, **[read]** read in source.

**Verdict: keep the idea and the content structure. Replace the presentation, the interactions and the engine.**

![Scripted playthrough](review/godot-v1-playthrough.png)

*Left to right, top to bottom: title, bedroom, memory text, kitchen, backyard, choice screen, choice screen after selecting, end screen.*

## What fails

| # | Finding | Evidence |
|---|---|---|
| 1 | **The chapter can't be finished with a mouse.** Memory cards start at (480, 250) and Confirm sits at (810, 850) in a 320×180 view. The screen looks black. Cards accept mouse clicks only | [ran], [read] `overcome_base.gd:104` |
| 2 | Title menu and memory text are partly off-screen. The UI was laid out for 1920×1080 but runs at 320×180 | [ran] |
| 3 | Loading a save resets curiosity, focus, relationships and the other core stats | [ran] curiosity 75 → 50 |
| 4 | Examining a memory again applies its stat effects again | [read] `interactable.gd:48` |
| 5 | After finishing, Continue reopens the choice screen, labelled "Moment 4" | [read] `game_manager.gd:78`, `main_menu.gd:41` |
| 6 | The January docs marked Build complete. Browser and export checks were never run, so nobody saw 1 or 2 | [read] `TASKBOARD.md` |

## What's weak even when it works

- Every interaction is the same: walk, press, read a sentence.
- Keeping or releasing a memory changes nothing.
- Six stats move invisibly and mean nothing.
- Home lasts under a minute when played straight through (49 seconds counted by the game).
- There's no art or audio. Every asset folder is empty.

## What's worth keeping

- The premise: walk through a life one memory at a time, choose what to carry, later see the lives you didn't live.
- Setup, rupture, resolution as the shape of each chapter.
- No fail states. Left is past, right is future.
- Chapters as data, checked by a validator.
- Several lines of the writing.
