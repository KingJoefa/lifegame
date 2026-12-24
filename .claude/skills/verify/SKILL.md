---
name: verify
description: Use after any change to rules, content, art or the Unity layer, and before calling work done or opening a pull request.
---

# Verify Life Journey

Run what matches the change. Run steps 1-3 before any gate.

1. **Rules and content.** Needs the .NET 8 SDK (`apt-get update && apt-get install -y dotnet-sdk-8.0` in a cloud session).
   `tools/test.sh`. Expect `Failed: 0` and two stub builds with 0 errors.
2. **Art.** Needs Python 3.13 and `pip install -r art/requirements.txt`. Follow `art/README.md` to rebuild, then run the check script. Expect every model to pass on anchors, names and budgets.
3. **Look at it.** Open the renders in `docs/review/art/`. A passing check doesn't mean it looks right.
4. **Unity, only on a computer with `6000.3.30f1`.** Follow the commands in `docs/ARCHITECTURE.md`. Play three runs on keyboard and controller:
   - normal: find all nine, pack three
   - failure case: find nothing, leave with an empty box
   - edge case: quit in the new room, reopen, Continue
   Expect no console errors, all text on screen, and packed objects visible in the new room.
5. **Report** what you ran, what you saw and what you couldn't check.

Known limits: a cloud session can't open Unity. The stub build catches C# mistakes only, not missing packages, imports, visuals, input or performance.
