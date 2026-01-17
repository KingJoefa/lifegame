# Life Journey — Godot 4 Project

> A contemplative 2D side-scrolling life-journey game

---

## Hard Acceptance Criteria

These rules are **locked** and must not be violated by any implementation:

### 1. No Mechanic Can Hard-Block Progression

> **Stress, exhaustion, and all stats are soft modifiers only.**

- Stats affect visual presentation (e.g., color grading, animation speed)
- Stats may unlock optional dialogue variations
- Stats may apply tiny deltas to other stats
- **Stats NEVER prevent the player from continuing**
- There are no fail states, game overs, or blocked paths

### 2. Left→Right Chronology Enforced; Micro-Backtracking Allowed

> **The player moves through time by moving right. Local exploration doesn't violate this.**

- Moment boundaries are one-way gates (cannot return to previous moment)
- Within a single vignette, player CAN walk left to explore
- This is **spatial** backtracking, not **temporal** — the memory is still "now"
- Scene layout and collision enforce this; no player choice bypasses it

---

## Quick Start

1. Open project in Godot 4.2+
2. Run `main.tscn` (F5)
3. Use Arrow Keys/WASD to move, Space/E to interact

---

## Technical Specifications

### Resolution
- **Base:** 320×180 (Dave the Diver style pixel art)
- **Scaling:** Integer upscale to 1920×1080 (6×)
- **Aspect:** Keep (no stretch distortion)

### Movement Calibration
At 320×180 base with scroll widths 480–640px:

| Speed | Traversal Time | Feel |
|-------|----------------|------|
| 20 px/s | 24–32 sec | Too slow |
| **45 px/s** | 10–14 sec | **Contemplative** ✓ |
| 60 px/s | 8–10 sec | Brisk |

Current setting: **45 px/s**

### Camera Constraints (per ART_DIRECTION.md)
- Fixed side-on horizontal follow only
- Player anchored slightly left of center
- **NEVER:** Vertical roam, camera shake, fast zooms
- **ALLOWED:** Slow pans, subtle zoom on moment triggers

---

## Data-Driven Architecture

### Moment Data
All moments are defined in JSON, not hardcoded:

```
data/moments/home.json
```

This single file contains:
- All 3 Home moments (Morning Light, Kitchen Warmth, Backyard Discovery)
- Interactable definitions (position, size, color, dialogue, stat_deltas)
- Palette per moment (dominant, accent, mood)
- Ambient particle configuration
- Camera cues (scroll_width, player_start_x)
- Overcome encounter configuration

**Adding College later = new `data/moments/college.json` + scene shell. No code changes.**

### Overcome Encounters
The "abstract void with floating memories" is an **optional visual metaphor**, not a separate minigame.

Core mechanic:
1. Player sees collected memories
2. Player selects which to keep (tap/click)
3. Player confirms
4. Game progresses

No scoring. No fail state. No retry loop. All choices valid.

---

## Project Structure

```
Game/
├── project.godot              # 320×180 viewport, integer scaling
├── GAME_DESIGN.md             # Canonical (DO NOT MODIFY)
├── ART_DIRECTION.md           # Canonical (DO NOT MODIFY)
├── README.md                  # This file (acceptance criteria)
│
├── data/
│   └── moments/
│       └── home.json          # ← All Home area data
│
├── scripts/
│   ├── autoload/
│   │   ├── game_manager.gd    # State, transitions, stats
│   │   ├── save_manager.gd    # JSON save/load
│   │   └── moment_data.gd     # JSON moment loader
│   ├── camera/
│   │   └── cinematic_camera.gd # Strict "never" rules
│   ├── player/
│   │   └── player_controller.gd # 45 px/s, backtrack allowed
│   ├── areas/
│   │   ├── moment_base.gd     # Builds scene from JSON
│   │   └── overcome_base.gd   # Memory selection (not minigame)
│   ├── components/
│   │   └── interactable.gd    # Memories + stat deltas
│   └── ui/
│
├── scenes/
│   ├── main.tscn
│   ├── areas/
│   │   ├── moment_runtime.tscn # Generic moment container
│   │   └── home/
│   │       └── overcome_letting_go.tscn
│   └── ui/
│
└── assets/
```

---

## V1 Vertical Slice

**Macro-Area:** Home (ages 0–18)

| Component | Data Source | Status |
|-----------|-------------|--------|
| Moment 1: Morning Light | `home.json` | ✅ |
| Moment 2: Kitchen Warmth | `home.json` | ✅ |
| Moment 3: Backyard Discovery | `home.json` | ✅ |
| Overcome: Letting Go | `home.json` | ✅ |
| Transition to College | Placeholder | 🔲 |

---

## Assumptions Log

| # | Assumption | Rationale |
|---|------------|-----------|
| 1 | Godot 4.2+ | Stable web export |
| 2 | 320×180 base | Dave the Diver style |
| 3 | 45 px/s walk speed | Validated against scene widths |
| 4 | No audio in V1 | Scope control |
| 5 | Placeholder art | Systems first |
| 6 | Single save slot | Minimal complexity |
| 7 | Auto-save only | Reduce UI |
| 8 | 3 memories max kept | Meaningful choice |
| 9 | Backtrack within vignette | Home feels explorable |
| 10 | Overcome is not minigame | Single reflection moment |

---

## Canonical Documents

⚠️ **Do not modify without discussion:**

| File | Purpose |
|------|---------|
| `GAME_DESIGN.md` | Game systems, structure, progression |
| `ART_DIRECTION.md` | Visual standards, camera rules |
| `README.md` | Hard acceptance criteria (this file) |
| `PROJECT_PROMPT.md` | AI implementation partner role |

---

---

## Deploy Notes

### Browser Support
| Browser | Status | Notes |
|---------|--------|-------|
| Chrome 120+ | ✅ Supported | Primary target |
| Firefox 120+ | ✅ Supported | |
| Safari 17+ | ⚠️ Limited | May need SharedArrayBuffer headers |
| Edge 120+ | ✅ Supported | Chromium-based |
| Mobile | ❌ Not supported | No touch input in V1 |

### Known Limitations

1. **localStorage Quota** — Save data uses localStorage (~5MB limit). V1 saves are <10KB.

2. **SharedArrayBuffer** — Required for threading. Self-hosted builds need CORS headers:
   ```
   Cross-Origin-Opener-Policy: same-origin
   Cross-Origin-Embedder-Policy: require-corp
   ```
   itch.io handles this automatically.

3. **Audio** — Web Audio API requires user interaction to start. Not applicable to V1 (no audio).

4. **Integer Scaling** — 320×180 base scales to 1920×1080 (6×). Non-standard displays may show letterboxing.

### Recommended Hosting
- **itch.io** — Handles CORS headers, easy upload
- **Vercel** — Add `_headers` file for CORS
- See `DEPLOY.md` for full instructions

---

## Next Steps (Post-V1)

1. Add `data/moments/college.json` with 3 moments
2. Create `overcome_identity.tscn` for College
3. Connect Home→College transition
4. Art pass on placeholder visuals
5. Audio integration
