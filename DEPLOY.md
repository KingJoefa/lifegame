# Deploy Checklist — Life Journey V1

> **Target:** Home vertical slice, web-first

---

## Pre-Deploy: Smoke Test Checklist

Run in Godot Editor (F5) and verify each item:

### Main Menu
- [ ] Game launches to main menu
- [ ] "New Journey" button works
- [ ] "Continue" button appears only if save exists
- [ ] No console errors on startup

### Moment 1: Morning Light
- [ ] Player spawns at left side
- [ ] Camera follows player horizontally only
- [ ] Player walks at ~45 px/s (contemplative pace)
- [ ] Can backtrack (walk left) within scene
- [ ] 3 interactables highlight on approach
- [ ] Dialogue overlay appears on interact
- [ ] Dialogue closes on Space/E
- [ ] Stat changes logged in console (curiosity, health)
- [ ] Right boundary triggers transition

### Moment 2: Kitchen Warmth
- [ ] Scene loads without errors
- [ ] Different color palette (golden/orange)
- [ ] Parent silhouette has warmth effect on approach
- [ ] Cannot return to Moment 1 (one-way gate)

### Moment 3: Backyard Discovery
- [ ] Largest scroll width (~640px)
- [ ] Camera limits enforced (no overscroll)
- [ ] Treehouse is rightmost interactable
- [ ] Right boundary triggers Overcome

### Overcome: Letting Go
- [ ] Shows all collected memories
- [ ] Can select up to 3
- [ ] Can deselect and reselect
- [ ] Confirm button works with 0-3 selections
- [ ] Non-selected memories fade
- [ ] Transitions to End Screen

### End of Stage Screen
- [ ] Shows "Home" chapter complete
- [ ] Displays memories discovered/kept
- [ ] Shows time spent
- [ ] Continue button returns to menu

### Save/Load
- [ ] Save file created in `user://`
- [ ] Quit and relaunch
- [ ] "Continue" resumes from correct moment
- [ ] Stats persist

### Camera Constraints
- [ ] NO vertical camera movement
- [ ] NO camera shake
- [ ] Only slow pan/zoom on transitions

---

## HTML5 Export

### Prerequisites
1. Install Godot 4.2+ with export templates
2. Ensure `export_presets.cfg` is present

### Export Command
```bash
# From project root
godot --headless --export-release "Web" export/web/index.html
```

Or via Editor:
1. Project → Export
2. Select "Web" preset
3. Click "Export Project"
4. Save to `export/web/index.html`

### Output Files
```
export/web/
├── index.html
├── index.js
├── index.wasm
├── index.pck
├── index.png (icon)
└── index.worker.js
```

---

## Browser Testing

### Test Matrix
| Browser | Input | Save | Camera | Status |
|---------|-------|------|--------|--------|
| Chrome 120+ | | | | |
| Firefox 120+ | | | | |
| Safari 17+ | | | | |
| Edge 120+ | | | | |

### Test Items

#### Input
- [ ] WASD movement works
- [ ] Arrow keys work
- [ ] Space/E interact works
- [ ] Tab toggles Stats HUD (if enabled)
- [ ] No focus issues on canvas

#### Save Persistence
- [ ] Make progress, collect memories
- [ ] Refresh page (F5)
- [ ] Click "Continue"
- [ ] Progress and stats restored

#### Camera Constraints
- [ ] Vertical position locked
- [ ] No jitter or drift
- [ ] Smooth follow on player movement

#### Performance
- [ ] Consistent 60 FPS
- [ ] No memory leaks on scene transitions
- [ ] Particles render correctly

---

## Browser Limitations

### localStorage Quota
- Save data uses localStorage (~5MB limit)
- V1 save is <10KB, no concern
- Clear with: `localStorage.removeItem("life_journey_save")`

### Audio (V1: Not Implemented)
- Web Audio API requires user interaction to start
- First click/key unlocks audio context
- No audio in V1, so not applicable

### SharedArrayBuffer
- Required for multi-threading
- Needs CORS headers if self-hosting:
  ```
  Cross-Origin-Opener-Policy: same-origin
  Cross-Origin-Embedder-Policy: require-corp
  ```
- itch.io handles this automatically

### Mobile (Not Supported in V1)
- Touch input not implemented
- 320×180 base may scale oddly
- Virtual keyboard disabled

---

## Hosting Options

### itch.io (Recommended)
1. Create new project
2. Upload `export/web/` folder as ZIP
3. Set "Kind of project" to "HTML"
4. Enable "SharedArrayBuffer support"
5. Publish

### Vercel/Static Hosting
1. Upload `export/web/` contents
2. Add `_headers` file:
   ```
   /*
     Cross-Origin-Opener-Policy: same-origin
     Cross-Origin-Embedder-Policy: require-corp
   ```
3. Deploy

### Local Testing
```bash
cd export/web
python3 -m http.server 8000
# Open http://localhost:8000
```

Note: Some features may not work without CORS headers.

---

## Post-Deploy Verification

- [ ] Game loads in target browser
- [ ] Full playthrough completes
- [ ] Save persists across refresh
- [ ] No console errors
- [ ] Performance acceptable

---

## Stats HUD (Optional)

Minimal HUD showing health, focus, curiosity, relationships.

**Status:** Implemented, OFF by default  
**Toggle:** Press Tab key  
**Files:** `scripts/ui/stats_hud.gd`, `scenes/ui/stats_hud.tscn`

To enable by default, add to any moment scene:
```gdscript
var hud = preload("res://scenes/ui/stats_hud.tscn").instantiate()
hud.start_visible = true
add_child(hud)
```
