# Game Design Document — Life Journey

> **Version:** 1.1  
> **Status:** Canonical  
> **Last Updated:** 2026-01-16

---

## 1. High-Level Concept

A 2D, side-scrolling, left-to-right life journey game. The player experiences one canonical life on the first playthrough, framed as a sequence of locations and pivotal moments. Replay later reveals probabilistic alternate outcomes ("100 possible lives").

**Mental model:** Walking through a life you've already lived, one memory at a time.

### Design Pillars
1. **Contemplative Pacing** — No rush, no fail states. The journey is the reward.
2. **Emotional Resonance** — Every scene evokes a specific feeling through composition and interaction.
3. **Symbolic Abstraction** — Challenges are metaphorical, not literal combat.

---

## 2. Game Structure

### Macro-Areas (Chronological, Left → Right)

| # | Area | Ages | Theme |
|---|------|------|-------|
| 1 | Home | 0–18 | Safety, innocence, first discoveries |
| 2 | College | 18–22 | Identity, peers, possibility |
| 3 | City | 22–30 | Ambition, love, struggle |
| 4 | Work | 30–50 | Purpose, responsibility, meaning |
| 5 | Florida | 50+ | Slowing down, reflection, warmth |
| 6 | Future | — | Life review, acceptance, legacy |

Each macro-area contains:
- **3 required chronological story Moments**
- **1 abstract "Overcome" battle at the end**

### Sub-Areas
- Exist to add texture and pacing
- Examples: fields, school, gym, forest, roads
- No branching logic
- Forest/road transitions emphasize walking and time passing
- Optional recurring **Vacation** area: single-moment visits, revisitable, returns to main flow

### Hierarchy
```
Game
└── Macro-Area (e.g., "Home", "College", "City")
    ├── Sub-Area (optional, transitional)
    └── Moment (individual memory scene)
        └── Interactables (objects, characters, triggers)
    └── Overcome Battle (abstract challenge at area end)
```

---

## 3. Core Gameplay Loop

- Side-scrolling movement (left → right only)
- Exploration of authored scenes
- Dialogue and internal monologue
- Light survival pressure (stress / exhaustion as soft modifiers)
- Abstract combat encounters (symbolic, winnable)

**No fail states.** Losing an Overcome battle retries with encouragement.

---

## 4. Player Stats

### Long-Term Stats (Tracked Across Game)
| Stat | Description |
|------|-------------|
| Health | Physical/mental wellbeing |
| Money | Financial stability |
| Focus | Ability to pursue goals |
| Curiosity | Openness to discovery |
| Relationships | Connection strength |
| Reputation | How others perceive you |

### Session Stats (V1)
| Stat | Description | Source |
|------|-------------|--------|
| Memories Collected | Total interactables examined | All Moments |
| Memories Kept | Choices made in Overcome | Overcome Battle |
| Time in Moment | Seconds spent per scene | Passive tracking |
| Journey Progress | Moments/Areas completed | Progression |

### Stress & Exhaustion
- Function as **soft modifiers**, not loss conditions
- Affect visual presentation and dialogue options
- Never block progression

---

## 5. Time & Aging

- **Aging advances** after completing the 3 Moments in each macro-area
- "Days" exist only as named memorable moments
- **Seasons are cosmetic and narrative only** — no systemic effects
- Left = past, Right = future (never violated)

---

## 6. Combat / Overcome System

- Occurs between areas or as a final "Overcome" encounter per macro-area
- **Abstract, symbolic, not literal enemies**
- Represents internal struggles: fear, doubt, grief, letting go
- Cannot permanently damage a run
- **Losing retries with encouragement** — no punishment

### Overcome Battle: Design Pattern
1. Player enters abstract void space
2. Collected memories from the macro-area float as objects
3. Player chooses which memories to "keep" (limited slots)
4. Unchosen memories fade gently; chosen ones become permanent
5. All choices are valid — no wrong answers

---

## 7. V1 Vertical Slice — "Home"

### Macro-Area: Home (Ages 0–18)
Represents childhood memories in a family home.

#### Moment 1: Morning Light
- **Setting:** Bedroom, dawn light streaming through window
- **Emotional tone:** Safety, innocence
- **Interactables:**
  - Bed (examine): "Everything felt so big back then."
  - Window (examine): Light particles dance.
  - Toy box (examine): "My first treasures."

#### Moment 2: Kitchen Warmth
- **Setting:** Kitchen, family breakfast scene
- **Emotional tone:** Belonging, nourishment
- **Interactables:**
  - Table (examine): "The smell of toast still brings me back."
  - Parent silhouette (approach): Brief warmth effect.
  - Refrigerator drawings (examine): "I was so proud of these."

#### Moment 3: Backyard Discovery
- **Setting:** Small backyard, afternoon
- **Emotional tone:** Wonder, first exploration
- **Interactables:**
  - Garden (examine): "Life was so simple and fascinating."
  - Fence (approach): "The edge of my known world."
  - Treehouse ladder (examine): "One day I'd be brave enough."

#### Overcome Battle: Letting Go
- **Metaphor:** Releasing childhood to move forward
- **Mechanic:** Player chooses memories to "keep" (3 max) from collected moments
- **Visual:** Unchosen memories gently fade; chosen ones become permanent stats
- **No fail state:** All choices are valid

#### V1 Scope
- 3 Moments + 1 Overcome battle
- Stats HUD (minimal)
- Save/load system
- End-of-stage screen
- Scaffold transition to College (placeholder)

---

## 8. Narrative Framing

- **Silent protagonist** — internal, implied perspective
- **No explicit branching shown** during first playthrough
- After completion, show **probability distribution of possible lives**
- Alternative paths are contextualized, not replayed during V1
- Text appears as memory/internal monologue, not spoken dialogue

---

## 9. Movement & Interaction

### Movement
- Horizontal movement only (left/right)
- Walk speed: **45 px/s** at 320×180 base (validated: 10–14 sec traversal per moment)
- No jumping (grounded, literal interpretation)
- Automatic scene transitions at right boundary
- **Micro-backtracking allowed** within current vignette (spatial, not temporal)

### Interaction
- Single "interact" button
- Proximity-based highlighting
- Text appears in non-intrusive overlay
- Some interactions trigger brief visual effects

---

## 10. Progression & Save System

### Auto-Save Triggers
- Entering a new Moment
- Completing an Overcome battle
- Exiting to menu

### Save Data (V1)
```json
{
  "current_area": "home",
  "current_moment": 2,
  "stats": {
    "memories_collected": 5,
    "memories_kept": [],
    "total_time": 180,
    "health": 100,
    "money": 0,
    "focus": 50,
    "curiosity": 75,
    "relationships": 60,
    "reputation": 50
  },
  "overcome_completed": false
}
```

### Load Behavior
- Resume from last Moment entered
- Stats persist across sessions

---

## 11. End-of-Stage Screen

Displays after Overcome battle:

```
╔════════════════════════════════════╗
║         CHAPTER COMPLETE           ║
║              "Home"                ║
╠════════════════════════════════════╣
║  Memories Discovered: 9/9          ║
║  Memories Kept: 3                  ║
║  Time Spent: 4:32                  ║
╠════════════════════════════════════╣
║  [Continue to College]             ║
╚════════════════════════════════════╝
```

---

## 12. Platform & Scope

- **Platform:** Web first, desktop second
- **Input:** Keyboard required; controller support if low effort
- **V1 target playtime:** ~1 hour for full life playthrough
- **V1 scope:** Home macro-area only (vertical slice)

---

## 13. Technical Requirements

- **Engine:** Godot 4.x (2D)
- **Base Resolution:** 320×180 (integer upscale to 1920×1080)
- **Frame rate:** 60 FPS target
- **Input:** Keyboard + Gamepad support

---

## 14. Constraints (What This Game Is NOT)

- No fail states
- No death mechanics
- No time pressure
- No literal combat (Overcome is symbolic)
- No inventory management
- No currency systems (money is a stat, not spendable)
- No skill trees
- No crafting
- No open world exploration
- Minimal UI during gameplay

---

## 15. Visual & Audio Direction

- Cinematic pixel scenes (see `ART_DIRECTION.md`)
- Fixed camera with subtle parallax
- Music changes by macro-area and season
- Ambient audio reflects environment and mood

---

## 16. Future Development (Post-V1)

### Remaining Macro-Areas
| Area | Moments | Overcome Theme |
|------|---------|----------------|
| College | Dorm, Campus, Graduation | Finding Identity |
| City | Apartment, Streets, Rooftop | Chasing Dreams |
| Work | Office, Home, Hospital | Finding Purpose |
| Florida | Beach, Porch, Sunset | Letting Go Again |
| Future | Abstract, Memory Garden | Acceptance |

### Replay System ("100 Lives")
- After first completion, reveal that choices created one of many possible paths
- Show probability distribution of outcomes
- Encourage replay to discover alternate life branches
- Not implemented in V1
