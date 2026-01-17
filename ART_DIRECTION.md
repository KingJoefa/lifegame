# Art Direction Document — Life Journey

> **Version:** 1.1  
> **Status:** Canonical  
> **Last Updated:** 2026-01-16

---

## 1. Core Intent

This game presents life as a sequence of remembered locations, not a simulated world. Each scene is authored, framed, and paced like a memory you walk through. Visual clarity and mood take priority over interactivity density.

**Mental model: interactive pixel museum hallway.**

**Priority order: Mood → Memory → Motion → Mechanics**

---

## 2. Visual Reference

**Primary inspiration:** Dave the Diver–style cinematic pixel scenes (scene composition, sprite scale, lighting, parallax)

**Secondary influence (tone only):** Cozy, seasonal warmth similar to Stardew Valley, without world simulation

Additional references:
- **Gris** — Emotional color storytelling, minimal but expressive
- **Kentucky Route Zero** — Theatrical staging, shadow play
- **A Short Hike** — Warm, approachable character design

---

## 3. Pixel Scale & Resolution

- **Base resolution:** 320×180 (preferred) or 426×240
- **Integer upscale only:** 4× / 5× / 6× to target display
- **Player sprite height:** 48–64 px
- **NPCs:** Similar or slightly smaller
- **Interactable objects:** 24–48 px
- **Environments:** Hand-authored scenes; minimal tiling

---

## 4. Camera Rules (Strict)

### Allowed
- Fixed side-on Camera2D
- Player anchored slightly left of center
- Smooth horizontal follow only
- Slow pans during story Moments
- Subtle zoom-ins for emotional beats
- Parallax layers for depth

### Never
- Free camera control
- Vertical exploration
- Camera shake
- Fast zooms
- Breaking the horizontal plane

---

## 5. Scene Composition

### Directional Metaphor
**Left = Past, Right = Future** — This rule is never violated.

### Composition Principles
- Each macro-area is a curated vignette
- Finite walking distance (no endless scrolling)
- Strong foreground silhouettes, implied depth
- Backgrounds suggest more world than is reachable
- **Rule of thirds:** Key emotional elements at intersections
- **Breathing room:** 30% of frame should be "quiet" space

### Layer Structure (Front to Back)
```
Layer 0: UI Overlay (when needed)
Layer 1: Foreground silhouettes (grass, furniture edges)
Layer 2: Interactive layer (player, objects)
Layer 3: Midground set pieces
Layer 4: Background architecture
Layer 5: Far background (sky, distant elements)
Layer 6: Parallax sky/atmosphere
```

### Parallax Rates
| Layer | Scroll Rate | Notes |
|-------|-------------|-------|
| Foreground | 1.2× | Slight depth pop |
| Interactive | 1.0× | Camera follows player |
| Midground | 0.7× | Set dressing |
| Background | 0.4× | Architecture |
| Far BG | 0.2× | Atmosphere |
| Sky | 0.05× | Near-static |

---

## 6. Color Philosophy

### Emotional Palette System
Each Macro-Area has a dominant palette that shifts across its Moments:

#### Home (V1)
| Moment | Dominant | Accent | Mood |
|--------|----------|--------|------|
| Morning Light | Warm amber | Soft blue | Safe, drowsy |
| Kitchen Warmth | Golden yellow | Warm orange | Nourishing |
| Backyard Discovery | Soft green | Sky blue | Curious |

### Depth Through Color
1. **Foreground:** Higher saturation, clearer edges
2. **Midground:** Player layer, balanced values
3. **Background:** Desaturated, softer, atmospheric
4. **Interactive objects:** Subtle highlight pulse (±5% brightness)

### Time & Seasons
- Seasons are visual and authored per Moment
- Expressed through color grading, particles, ambient lighting
- No systemic simulation or stat effects

---

## 7. Character Design

### Player Character
- **Style:** Simple silhouette, minimal detail
- **Scale:** 48–64 px tall
- **Animation frames:** 
  - Idle: 4 frames, gentle breathing
  - Walk: 8 frames, unhurried gait
  - Interact: 6 frames, reaching gesture
- **Color:** Slightly desaturated to blend with memories
- **No face details:** Player projects onto character

### NPCs (Memory Figures)
- **Style:** Silhouettes with soft glow edges
- **Detail level:** Less than player (they're memories)
- **Animation:** Minimal, loop-based ambient motion
- **Interaction:** Brief glow intensification on approach

---

## 8. Environmental Art

### Home Macro-Area Specifications

#### Moment 1: Morning Light
- **Dimensions:** 320×180 base (960×180 with scroll)
- **Key elements:**
  - Oversized bed (childhood perspective)
  - Dust motes in light beams (particle effect)
  - Soft toy on pillow
  - Window with gauze curtains
- **Lighting:** Strong directional light from window, long shadows

#### Moment 2: Kitchen Warmth
- **Dimensions:** 320×180 base (1280×180 with scroll)
- **Key elements:**
  - Round family table (center focal point)
  - Parent silhouettes at counter
  - Steam rising from mugs (particle effect)
  - Refrigerator with drawings
- **Lighting:** Warm overhead, soft fill from window

#### Moment 3: Backyard Discovery
- **Dimensions:** 320×180 base (1600×180 with scroll)
- **Key elements:**
  - Patchy grass, simple garden
  - Wooden fence at right edge
  - Single tree with basic treehouse
  - Sandbox or simple play area
- **Lighting:** Afternoon sun, dappled tree shadows

---

## 9. Animation Principles

### Timing Guidelines
- **Contemplative pace:** All animations slightly slower than "normal"
- **Ease-in/ease-out:** Always, never linear motion
- **Anticipation:** Subtle, grounded (no cartoon squash)
- **Follow-through:** Gentle, natural (clothes, hair settle)

### Interaction Feedback
| Action | Visual Response |
|--------|-----------------|
| Approach interactable | Soft glow fade-in (0.3s) |
| Examine object | Brief brightness pulse + particles |
| Read text | Slight vignette focus |
| Complete interaction | Gentle sparkle dissipation |

### Ambient Animation
- **Curtains:** Gentle sway, 4-second loop
- **Dust motes:** Random float, 8-second cycle
- **Steam/smoke:** Rise and fade, 3-second loop
- **Light beams:** Subtle intensity fluctuation

---

## 10. UI Art Direction

### Philosophy
- **Invisible when possible:** UI should feel like part of the memory
- **Organic shapes:** Avoid hard rectangles
- **Hand-crafted feel:** Slightly imperfect edges

### Elements

#### Interaction Prompt
- Appears above interactable objects
- Simple icon (circle with dot) + optional text
- Fade in/out, no snap

#### Dialogue/Text Overlay
- Bottom third of screen
- Semi-transparent backing (40% black)
- Serif font for timeless feel
- Fade transitions (0.5s)

#### End-of-Stage Screen
- Center-aligned card design
- Textured paper background
- Handwritten-style headers
- Clean stats typography

---

## 11. Overcome Battle Visuals

### Letting Go (Home)
- **Environment:** Abstract void with floating memory fragments
- **Memory objects:** Stylized versions of collected interactables
- **Selection:** Objects glow when hovered
- **Kept memories:** Rise and crystallize
- **Released memories:** Gently fade and drift away
- **Color shift:** Scene desaturates except for chosen memories

---

## 12. Technical Art Specifications

### Asset Formats
- **Sprites:** PNG with alpha
- **Animations:** Sprite sheets or individual frames
- **Recommended tool:** Aseprite for pixel/sprite work

### Resolution Standards
- **Base resolution:** 320×180
- **Upscale method:** Integer scaling only (nearest neighbor)
- **Export targets:** 1280×720 (4×), 1600×900 (5×), 1920×1080 (6×)

### Performance Considerations
- **Max particles per scene:** 100
- **Max parallax layers:** 6
- **Sprite atlasing:** Required for web build
- **Animation frame budget:** 40 total frames per character

---

## 13. What This Game Is Not

- Not an open world
- Not a sandbox
- Not tile-dense
- Not crafting- or minigame-driven
- Not twitchy or reflex-based
- Not failure-oriented

**This is a curated, authored experience.** Every pixel is intentional.

---

## 14. Placeholder Art Guidelines

For V1 development, use:
- Simple colored rectangles for scene blocking
- Basic shapes for characters (capsule + circle)
- Solid color backgrounds with gradient overlays
- Text labels for interactable identification

### Placeholder Color Code
| Element | Color |
|---------|-------|
| Player | `#5B8A72` (sage green) |
| Interactable | `#E8B34B` (amber) |
| NPC | `#9B8AA6` (dusty purple) |
| Ground | `#6B5B4F` (warm brown) |
| Sky | `#87ABCC` (soft blue) |
