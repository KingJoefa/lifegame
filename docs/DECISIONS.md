# Decisions

**Status: accepted** by the project's creator at gate G0, 2026-12-24. Newest first.

| ID | Decision | Why | Undo |
|---|---|---|---|
| D06 | "One box, one place" is the central mechanic | It makes keeping or leaving a memory visible | Gate G2 tests it with five players |
| D05 | Leave the Godot files in place until the Unity slice is accepted, then remove them in one commit | Nothing is lost and there's a reference to compare with | Git history |
| D04 | Vertical slice is the Home chapter only | One finished chapter answers whether the idea works | Widen the scope at gate G2 |
| D03 | Build models from Blender Python scripts | They run in the cloud, can be reviewed as text and are repeatable | Any FBX at the same path replaces them |
| D02 | Side-on 3D dioramas instead of 320×180 pixel art | Hand-drawn pixel animation is the hardest part for a solo creator with agents. Scripted 3D gives depth, light and reusable parts | Art sits behind one file contract |
| D01 | Move from Godot 4 to Unity 6.3 LTS (`6000.3.30f1`) | See below | Game rules are plain C#, so they aren't tied to Unity |

## D01: Unity or Godot

**The engine didn't cause the failure.** The bugs in [REVIEW.md](REVIEW.md) are layout and logic mistakes, and Godot could be fixed.

| | Unity 6.3 | Godot 4 |
|---|---|---|
| Creator's preference | **Yes** | No |
| 3D look, lighting, asset supply | **Stronger** | Good enough for this game |
| First-party link to coding agents | **Yes** (Unity CLI and MCP, reported by third-party guides, not yet tried here) | Community only |
| Runs in our cloud sessions | No. Hosts blocked and a Personal licence needs sign-in | **Yes, proven** |
| Web build size and speed | Heavier | **Lighter** |

**Recommendation: Unity.** The creator's preference and the 3D direction outweigh the rest. The cost is real: agents can't see the Unity build from the cloud.

**How we contain that cost:** rules live in plain C# tested in the cloud, art is built and rendered in the cloud, and only a thin Unity layer needs a Mac.

**Reconsider if** gate G1 fails twice, or the web build misses its budget at G2. Content, models and rules would carry over; the Unity layer would be rewritten.
