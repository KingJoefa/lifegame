# Plan

**Goal:** a stranger plays Home start to finish in a browser, and can say afterwards what they kept and what it changed.

Each phase ends at a gate. Work on the next phase waits until its gate is accepted.

| Phase | Outcome | Runs | Gate |
|---|---|---|---|
| **P0 Foundation** | Review, spec, tested rules, scripted dioramas, Unity project files | Cloud | **G0** Creator accepts the direction, engine and look |
| **P1 First light** | Project opens in Unity. Home plays end to end with dioramas, however rough | Mac for Unity, cloud for fixes | **G1** Creator finishes Home in the Editor using a keyboard, then a controller. No console errors |
| **P2 The mechanic** | The keep/release consequence works and the three key interactions feel good. Audio sketch | Both | **G2** Five new players try it. Four can name something their packing changed. Web build loads within 20 s on home broadband and holds 60 fps on the creator's Mac |
| **P3 Finish Home** | Lighting, animation, sound, text, accessibility, private web link | Both | **G3** Five new players. Four finish unaided. Creator would show it publicly |
| **P4 College** | Second chapter built from the same kit | Mostly cloud | **G4** Takes under half the effort of Home. If not, fix the kit before going on |
| **P5 Whole life** | City, Work, Florida, Future, then other lives | Both | Scoped after G4 |

The numbers in the gates are starting targets, not measurements.

## P1 in order

1. Open `UnityProject` in Unity `6000.3.30f1`. Fix package or compile errors.
2. Run **LifeGame → Create Home Scene**, restart the Editor (the input setting needs it), then press Play.
3. Check the dioramas load at the right scale and direction, with working materials. Missing ones fall back to greybox.
4. Play the chapter through on keyboard, controller and mouse.
5. Commit the scene, `.meta` files and package lock from that machine.
6. Add a repeatable screenshot check: one command in the Editor captures all five sets, each at a fixed camera position and a fixed state, into `docs/review/proof/13/`. Re-run it after any visual change, save that job's before and after under its own number, and give the pair to `critic`. It shows what Unity draws, which the Blender renders don't, and lets cloud sessions review it.
7. Make a web build and record its size, load time and frame rate.

## Stop rules

- Two failed attempts at a gate: stop and rethink the approach.
- No new chapter, system or stat before G2.
- An agent never marks a gate as passed.
