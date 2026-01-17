# Life Journey — Task Board

> **Last Updated:** 2026-01-16  
> **Current Phase:** Build  
> **V1 Target:** Home vertical slice (playable start → end)

---

## Legend

| Symbol | Status |
|--------|--------|
| ✅ | Complete |
| 🔄 | In Progress |
| 🔲 | Not Started |
| ⏸️ | Blocked |
| ❌ | Cancelled |

---

## Phase 1: Discover

| Task | Status | Notes |
|------|--------|-------|
| Confirm assumptions and log in README | ✅ | 10 assumptions logged |
| Choose simple combat abstraction | ✅ | "Overcome" = memory selection, not minigame |
| Define stat ranges and defaults | ✅ | 0–100 range, see below |

### Stat Defaults (Locked)
```
health: 100       # Physical/mental wellbeing
money: 0          # Financial stability  
focus: 50         # Ability to pursue goals
curiosity: 50     # Openness to discovery
relationships: 50 # Connection strength
reputation: 50    # How others perceive you
```

---

## Phase 2: Design

| Task | Status | Notes |
|------|--------|-------|
| Define JSON schemas | ✅ | Moments, Dialogue, Stats, SaveState — contract in `home.json._schema` |
| Scene graph plan | ✅ | See hierarchy below |
| InputMap plan | ✅ | In `project.godot` |
| Progression gating logic | ✅ | Right boundary triggers, one-way gates |
| Data-driven overcome paths | ✅ | `overcome_scene` in area JSON, zero code edits to add areas |
| Content validation | ✅ | `moment_validator.gd` runs on boot, prints schema errors |

### JSON Schemas

#### Moment Schema (`data/moments/{area}.json`)
```json
{
  "id": "string",
  "display_name": "string",
  "ages": "string",
  "theme": "string",
  "total_memories": "int",
  "max_kept": "int",
  "moments": [
    {
      "id": "string",
      "name": "string",
      "scene_width": "int (320)",
      "scroll_width": "int (320–640)",
      "ground_y": "int",
      "player_start_x": "int",
      "emotional_tone": "string",
      "palette": {
        "dominant": "#hex",
        "accent": "#hex",
        "mood": "string"
      },
      "interactables": [
        {
          "id": "string",
          "type": "examine | approach",
          "name": "string",
          "x": "int",
          "y": "int",
          "width": "int",
          "height": "int",
          "color": "#hex",
          "text": "string",
          "stat_deltas": { "stat_name": "int" },
          "trigger_effect": "string (optional)"
        }
      ],
      "ambient": {
        "particles": "dust_motes | steam | leaves",
        "particle_count": "int"
      }
    }
  ],
  "overcome": {
    "id": "string",
    "name": "string",
    "metaphor": "string",
    "max_keep": "int",
    "instruction": "string",
    "palette": {
      "background": "#hex",
      "selected": "#hex",
      "faded": "#hex"
    }
  }
}
```

#### SaveState Schema
```json
{
  "version": 1,
  "timestamp": "ISO string",
  "current_area": "string",
  "current_moment": "int",
  "overcome_complete": "bool",
  "stats": {
    "health": "int",
    "money": "int",
    "focus": "int",
    "curiosity": "int",
    "relationships": "int",
    "reputation": "int",
    "memories_collected": "int",
    "memories_kept": ["string"],
    "collected_memories": [{ "id", "text", "area", "moment" }],
    "total_time": "float",
    "moment_times": { "area_moment": "float" },
    "areas_completed": ["string"]
  }
}
```

### Scene Graph
```
Main (entry point)
└── MainMenu
    └── [New Game] → MomentRuntime (home, 0)
    └── [Continue] → MomentRuntime (saved position)

MomentRuntime (data-driven)
├── Background (from palette)
├── Ground
├── Interactables[] (from JSON)
├── Player
├── CinematicCamera
├── RightBoundary → next moment
└── DialogueOverlay

OvercomeLettingGo
├── UI/MemoryContainer
├── UI/InstructionLabel
├── UI/ConfirmButton
└── → EndOfStage

EndOfStage
└── [Continue] → next area or MainMenu
```

### InputMap
| Action | Keyboard | Gamepad |
|--------|----------|---------|
| `move_left` | A, ← | LStick Left, D-Pad Left |
| `move_right` | D, → | LStick Right, D-Pad Right |
| `interact` | Space, E | A (Xbox), X (PS) |
| `pause` | Escape | Start |

---

## Phase 3: Build

| Task | Status | File(s) |
|------|--------|---------|
| Player movement + camera | ✅ | `player_controller.gd`, `cinematic_camera.gd` |
| Interaction hotspots | ✅ | `interactable.gd` |
| Dialogue UI with cosmetic choices | ✅ | `dialogue_overlay.gd`, `.tscn` |
| Stats system + HUD | 🔄 | Stats in `game_manager.gd`, HUD 🔲 |
| Moment system (data-driven) | ✅ | `moment_data.gd`, `moment_base.gd` |
| Gating between Moments | ✅ | Right boundary in `moment_base.gd` |
| Save/load (local) | ✅ | `save_manager.gd` |
| Abstract battle scene | ✅ | `overcome_base.gd`, `overcome_letting_go.tscn` |
| End-of-stage screen | ✅ | `end_of_stage.gd`, `.tscn` |

### Build Subtasks

#### Stats HUD (Not Started)
- [ ] Minimal overlay showing key stats
- [ ] Only visible on pause or end-of-moment
- [ ] Per ART_DIRECTION: "invisible when possible"

#### Dialogue Cosmetic Choices (Partial)
- [x] Text display overlay
- [x] Fade in/out transitions
- [ ] Optional response buttons (V2, not V1 scope)

---

## Phase 4: Deploy

| Task | Status | Notes |
|------|--------|-------|
| Smoke test checklist | ✅ | See `DEPLOY.md` |
| Stats HUD (optional) | ✅ | Off by default, Tab to toggle |
| HTML5 export verified | 🔲 | Godot not installed on system |
| Browser testing | 🔲 | Pending export |
| README deploy notes | ✅ | Browser limitations documented |
| DEPLOY.md created | ✅ | Full checklist + hosting guide |

### Export Command (when Godot available)
```bash
godot --headless --export-release "Web" export/web/index.html
```

### Browser Test Matrix
- [ ] Chrome 120+ — input, save, camera
- [ ] Firefox 120+ — input, save, camera
- [ ] Safari 17+ — input, save, camera (may need headers)
- [ ] Refresh persistence test

---

## Phase 5: Support & Scale

| Task | Status | Notes |
|------|--------|-------|
| Notes for adding macro-areas | 🔲 | Document in this file |
| Vacation area reuse | 🔲 | Design single-moment revisitable pattern |
| V2 probability graph plan | 🔲 | "100 Lives" system design |

### Adding a New Macro-Area (Zero Code Edits)

```bash
# 1. Create data file
cp data/moments/home.json data/moments/college.json
# Edit: id, display_name, moments[], overcome, overcome_scene path

# 2. Create overcome scene
cp scenes/areas/home/overcome_letting_go.tscn scenes/areas/college/overcome_identity.tscn
# Set area_name export in scene

# 3. Update overcome_scene in college.json
"overcome_scene": "res://scenes/areas/college/overcome_identity.tscn"

# 4. Done — zero code changes required
# MomentData auto-loads all data/moments/*.json
# GameManager reads overcome_scene from data
# MomentValidator catches errors on boot
```

### Vacation Area Pattern (Design Notes)
- Single-moment, no overcome
- Revisitable from any macro-area
- Returns player to main flow after
- Could be: Beach, Cabin, Mountain
- Stat recovery function (health, focus)
- Not in V1 scope

### V2 Probability Graph ("100 Lives")
- After first completion, reveal branching paths
- Show probability distribution: "73% of players kept the Toy Box memory"
- Encourage replay to discover alternate outcomes
- Implementation: server-side aggregate stats or local simulation
- Not in V1 scope

---

## Current Sprint

### Active (This Session)
1. ✅ Smoke test checklist created (`DEPLOY.md`)
2. ✅ Stats HUD implemented (off by default, Tab toggle)
3. ⏸️ HTML5 export — blocked (Godot not installed)
4. ⏸️ Browser verification — blocked (needs export)

### Blocked
- Godot 4.2+ not installed on system
- User action required: run export and browser tests manually

### Next Up (After Deploy Verified)
- Placeholder art pass (colored shapes → pixel art)
- Audio integration
- College macro-area

---

## File Quick Reference

| Purpose | File |
|---------|------|
| Project config | `project.godot` |
| Game design | `GAME_DESIGN.md` |
| Art direction | `ART_DIRECTION.md` |
| Acceptance criteria | `README.md` |
| Task tracking | `TASKBOARD.md` (this file) |
| Moment data | `data/moments/home.json` |
| Global state | `scripts/autoload/game_manager.gd` |
| Save system | `scripts/autoload/save_manager.gd` |
| Data loader | `scripts/autoload/moment_data.gd` |
| Player | `scripts/player/player_controller.gd` |
| Camera | `scripts/camera/cinematic_camera.gd` |
| Moments | `scripts/areas/moment_base.gd` |
| Overcome | `scripts/areas/overcome_base.gd` |
| Interactables | `scripts/components/interactable.gd` |
