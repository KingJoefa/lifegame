# Life Journey: game spec

Status: accepted at G0, replaces `GAME_DESIGN.md` v1.1 as the design source. Owner: Game Director.
Binding data rules: `contracts/CONTENT.md`. Why the game exists: `PRODUCT.md`. All durations are design estimates until the slice is timed with real players.

## 1. Core loop

1. Walk right into a memory.
2. Handle a thing with your hands. The room changes. One line of text follows.
3. After three memories, pack the box. It holds three things.
4. Live briefly in the next place, furnished by what you packed.
5. Carry the box into the next chapter.

## 2. Central mechanic: one box, one place

**The rule.** Every memory is one physical object, and an object is in exactly one place. Packed, it leaves the house and turns up in your next room. Unpacked, it stays in the house and your next room does without it.

**What changes, when, and how the player notices**

| When | Packed | Left behind |
|---|---|---|
| While packing | Object moves into the visible box in the player's arms; a pale unfaded patch remains on the shelf | Object stays on the shelf under its own small light |
| In the new room | Object can be unpacked and used; its sound, light or movement returns | A daily action happens without it: eating standing up, a coat for a blanket |
| Last shot, back at the house | Pale patch | Object still there, light still on |

**Why the choice costs something**
- Nine things, three spaces, and the player has handled each one.
- **The box never gets bigger.** At the end of every later chapter the player packs again from the same three spaces, choosing between new things and those already carried. Keeping the tin bus until 50 means leaving something else each time.
- An empty box is a real choice. In the new room the player sits on it, and the window is open.

**Rules for edge cases**
- Only found memories can be packed. An unfound memory is a shape under a dust sheet: not packable, no echo, never listed as missed.
- Zero to three may be packed. Finding nothing still leads to a complete ending.
- Two runs that pack different objects must never produce the same new room.

## 3. Verbs

Input is left, right and one button. There are three verbs, and no timing or failure in any of them.

| Verb | Input | Behaviour |
|---|---|---|
| **Hold** | Hold the button | Progress runs while held and pauses on release. It never resets while the player is in range |
| **Draw** | Hold and walk | The object follows the player's position at half walk speed. Letting go leaves it where it is |
| **Stay** | Stand still, no button | The world comes to you. Moving away early is allowed and gets a small response |

- `kind: examine` starts with a press. `kind: approach` starts by being near, with no press.
- A memory is found when its action completes. Then its text shows. Effects apply once.
- A Draw starts inside the memory's radius and may finish outside it.
- Found objects can be played with again. The text can be shown again.

## 4. The nine memories

Only three are slice-critical, one per verb and one per moment. The other six must reuse a verb with one animated prop and one sound. If time runs out, each of the six falls back to a plain Hold.

| Memory | Verb | What the player does and sees | Object packed | Slice-critical |
|---|---|---|---|---|
| `home_bed` | Hold | Pull the blanket over your head. Light turns orange, sound goes dull. Let go to come out | Blanket | |
| `home_window` | **Draw** | Hold the curtain and walk 4.8 to 6.2 m. A band of light crosses the room with you and stays | Curtain | **Yes** |
| `home_toybox` | Hold | Lift the lid. A three-wheeled tin bus rolls out and curves left | Tin bus | |
| `home_table` | Hold | Lay plates, one per second. After three the hand stops at the fourth chair, then puts the plate back | Fourth plate | |
| `home_parent` | **Stay** | Stand by the parent at the sink. After 2 s they shift over; at 4 s they pass a towel; at 6 s you are drying. They pass up to five cups if you stay | Tea towel | **Yes** |
| `home_drawings` | Hold | Lift the sheets on the fridge one after another, newest to oldest | Drawing | |
| `home_garden` | Hold | Water the bed. The beans climb while you pour | Jar of beans | |
| `home_fence` | Draw | Run a stick along the pickets from 9 to 11.5 m. Each picket clicks | Stick | |
| `home_treehouse` | **Hold** | Climb, pausing if you let go. The camera lifts slowly. From the top: lit house windows to the left, a road to the right | Ladder rung | **Yes** |

The climb is an animation. The player's gameplay X does not change, so the X-only rule holds.

## 5. Stats: hidden, and on notice

The six stats are cut from the player's view: no HUD, no numbers, no end-screen totals. The old ones changed nothing, and a visible number would turn "which object?" into "which score?".

`effects` stay in the JSON because the contract requires them. They are applied once and saved and restored correctly, but **nothing in the slice reads them**. If no College feature needs them, remove them from the contract. The record that matters is found, packed and put back.

## 6. Slice script

Target 7 to 9 minutes for an unhurried first run. Skipping every memory should take under 2 minutes and still end properly.

The same faceless figure is used throughout at three heights: 1.1 m, 1.35 m and 1.7 m. Bedroom furniture is built about 1.3 times normal size. Growing up costs a scale value, not a new character.
### Title (0:15)
The house at night with one window lit. "Begin", plus "Continue" when a save exists. The first press also unlocks web audio.
### Morning Light, about age 6 (1:30)
1. The room is dark blue. The blanket is nearest and teaches Hold with a button icon that fills.
2. The curtain teaches Draw. **Beat:** the player's own walk brings up the daylight.
3. The bus rolls out and curves left, back the way the player came. To the right, the door stands open to kitchen light.
### Kitchen Warmth, about age 10 (1:45)
1. Four chairs. The fourth plate goes back. Nothing explains why.
2. The parent stands at the sink with their back to us. No prompt appears. **Beat:** the first time the game asks for nothing, and waiting is what works.
3. The fridge sheets go back through the years. The exit is a screen door with late sun behind it.
   If the player passes the parent without stopping, the parent looks up and slides a cup along. Nothing else.
### Backyard Discovery, about age 17 (2:00)
1. The beans grow under the water. Shadows lengthen as the player moves right.
2. The stick on the fence is loud and pointless. This is the light relief.
3. **Beat:** the climb. Hold at the top as long as you like. Only here can the player see the house and the road together.
4. Walk right through the gate.

### Letting Go (1:15, section 7) and The New Room (1:45, section 8)
### End card (0:15)
Two rows of small object drawings: "Carried" and "Left at home". No numbers. Buttons: **Pack again**, **Start over**, **Title**. All three work with the keyboard and stay inside the screen.

"Pack again" returns to Letting Go with the same found memories. It is the cheapest honest way to show another life, so it is in the slice.

## 7. The choice scene: Letting Go

Not a void and not a menu. It is the emptied front room on moving day, played with the same walk and Hold. Nothing times, scores or comments on the choice.

- Length 16 m, start X 1. Nine places on one long shelf at X = 2.5 + 1.3n, n = 0 to 8, in JSON order. Front door at X = 15.
- The player carries an open box, always visible, with three spaces.
- Stand at an object and Hold 0.6 s to pack it. Hold at its empty place to put it back.
- With three packed, a fourth Hold lifts the object to the box, finds no room and sets it down. Text: "Full. Put one back first."
- Nearest object wins. The current one is lifted slightly, outlined and named, so light is not the only cue.
- Hold at the door for 1.5 s to finish. The prompt names what is in the box, or "Leave with an empty box". There is no separate Confirm button to lose off-screen.
- `choice.instruction` shows on entry and stays until the first object is packed. The pause menu repeats it.
- The game remembers the last object put back in each moment group. The new room uses it.

## 8. The epilogue: The New Room

One small rented room, four floors up, seen over several days. Length 14 m, start X 1. The player arrives holding the box and walks right past three stations. The light moves on at each one: evening, a later afternoon, then night.

| Station | X | Memories it answers | Everyday action |
|---|---|---|---|
| Counter | 4 | table, parent, drawings | Eat and wash up |
| Ledge | 7.5 | garden, fence, treehouse | Sit at the window |
| Bed | 11 | bed, window, toybox | Lie down; ends the chapter |

**What happens at a station**
1. For each packed object in its group, in JSON order: Hold to unpack it. It takes its place, does its one thing and shows `keptEcho`.
2. Hold for the everyday action. If any found object in the group was left behind, show one `releasedEcho`.
3. Which one: the last object put back while packing, otherwise the first left behind in JSON order. If nothing in the group was left behind, no line shows.

That gives at most six lines and at least zero. Echoes never stack; each needs its own action.

**What each object does.** The kept column is required. The left-behind column uses only existing room props.

| Memory | Kept | Left behind |
|---|---|---|
| bed | Blanket on the bed; the room goes orange when you lie down | Coat pulled over the covers |
| window | Curtain hung; streetlight falls amber | Streetlight falls hard white |
| toybox | Bus rolls to the low corner | One rolling sound overhead |
| table | Second plate set opposite yours | Figure eats standing |
| parent | Cup dried and hung | Cup left in the sink |
| drawings | Sheet taped inside the cupboard | Bare wall with pin holes |
| garden | Bean in a glass, leaning to the light | Keys on the ledge |
| fence | Stick rattles along the radiator | Radiator knocks twice |
| treehouse | Rung becomes a shelf | Figure stays back from the window |

**Empty box.** The player sets it down and sits on it. The window is open and the street can be heard. This variant is authored, not a missing state.

**Last shot, 8 seconds.** The front room again, reusing the packing set: packed objects are pale patches, the rest are where they were, lit. Then the end card. This proves the rule in section 2 without words.

With all nine found there are 130 possible packings (1 + 9 + 36 + 84). None needs a unique script; the rooms are assembled from nine object states and three stations.

## 9. Six-chapter outline

Not approved for production. Every later chapter keeps three moments, nine memories, one packing scene, one new room and the same three verbs. Each diorama reserves three places for carried objects, which appear and make their one sound without new text.

- **1. Home (0-18).** What you take from a house. Bedroom, kitchen, yard. Ends in a rented room.
- **2. College (18-22).** Trying on other people's habits. Shared room, long night on campus, the last day of a lease. Several memories are borrowed things that belong to someone else. Packing asks whether to give them back. Ends in a flat with a stranger's furniture.
- **3. City (22-30).** Wanting things and wanting someone. Small apartment, night street, rooftop. Another person's objects start to share the shelf. Packing asks what survives being two people, or one again. Ends in a half-empty wardrobe.
- **4. Work (30-50).** Time goes to whoever asks loudest. Office, a home seen mostly after dark, a hospital corridor. Stay returns as the hard verb because phones keep ringing during it. Ends at a desk being cleared.
- **5. Florida (50+).** Too much room and more time. Beach, porch, one long sunset. Objects return worn, and some verbs run slower. Packing is now mostly about who to give things to. Ends on the porch with the box open.
- **6. Future.** No new objects. The player walks a street of every room they have lived in, still going right, each lit by what was left there. The last three things are unpacked, one at a time, into someone else's hands. The final frame is an empty box.

## 10. Other lives, honestly

- **In the slice:** "Pack again" lets the player live the room they did not choose.
- **After the full life:** a building front at night. Each lit window is one of the player's own finished runs, drawn from its saved packing. Unlit windows are packings the rules could produce but the player has not lived. Opening one shows a computed room labelled "A room you didn't choose".
- Any probability must come from a described simulation and say so, for example "in 1,000 random packings". No simulation is planned.
- Never show or imply data about other players. We do not collect any.
- "100 possible lives" is retired as a claim.

Each finished run saves: chapter ID, found IDs, packed IDs, last put-back ID per group. This stays on the device.

## 11. Accessibility

- Arrow keys or A/D to move; Space, E or Enter to interact; Esc to pause (the first build returns to the title instead). Keys can be remapped. A gamepad works.
- **Hold can be a toggle:** press to start, press to stop. **Draw can become a Hold** that walks for you.
- Text stays until the player moves away or presses the button. It never times out.
- Text sizes 100, 125 and 150 percent. Body text is at least 28 px on a 1080p screen. Contrast is at least 4.5:1 on a solid backing.
- Prompts use shape and words as well as light and colour.
- Captions for sounds that carry meaning, such as "[something rolls overhead]". The game is complete with sound off.
- Reduced motion replaces the treehouse camera lift with a fade and stops drifting particles. There is no shake or flashing.
- Every menu shows keyboard focus. The current objective is available from pause.

## 12. Audio direction

- **Objects are the score.** Each has one short, recognisable sound: curtain rings, tin wheels, plates, a wet cup, paper, water, pickets, ladder wood, cloth. A packed object brings its exact sound to the new room.
- Each location has one room tone. The kitchen has the most life in it. The new room begins nearly silent, so one familiar sound is noticeable.
- Music is one sparse phrase, on the title and in the last shot. None during packing.
- No swelling strings, voices or heartbeat effects. Budget: about 9 object sounds, 5 room tones, 8 utility sounds and 1 phrase.
- All sound is original or cleared for commercial use, with sources recorded.

## 13. Acceptance criteria for the slice
### Machine-checkable
1. `home.json` parses and matches the contract: 3 moments, 9 memories, listed IDs, X positions and lengths, valid effect keys and ranges, non-empty text and both echoes.
2. Every memory anchor exists and matches `x` within 0.05 m.
3. An automated run using only left, right and interact goes from title to end card with all nine found and three packed.
4. The same run succeeds with no memories found and with nothing packed.
5. For all 130 packings with nine found: each object is in exactly one of box/new room or house, and the new room completes.
6. Each packed memory shows its `keptEcho` once per playthrough of the room; no left-behind memory does.
7. Each station shows the `releasedEcho` chosen by section 8's rule, or none when the rule says none.
8. A fourth object cannot be packed. Packing and putting back any object restores the starting state.
9. At 1280x720, 1920x1080 and 1024x768, at all three text sizes, every menu, prompt, line and button is fully inside the viewport and no text is cut off.
10. Saving and reloading in each scene restores the scene, all six stats, found, packed and put-back IDs. Effects are not applied twice.
11. Letting go midway through a Hold, waiting 10 s and resuming never loses progress or fails.
12. Hold-as-toggle and Draw-as-Hold complete all nine memories.
13. "Pack again" keeps found memories, clears the box and does not reapply effects.
14. A web build and a Mac build complete criterion 3 with no errors logged.
### Human playtest (five new players, no coaching)
15. Five of five reach the end card without help.
16. Median first run is between 6 and 10 minutes.
17. Four of five name a difference in the new room caused by what they packed.
18. Three of five discover the parent's Stay without being told. If not, strengthen the parent's gesture before adding a prompt.
19. Three of five hesitate, swap an object or mention one they left.
20. Three of five mention something they did before any line of text.
21. Nobody asks which three were the right ones to pack.

Screenshots of all five locations are reviewed by a person. A passing script does not prove the game looks right: v1's logic ran end to end while its choice screen was black.

## 14. Old rules retired

| Old rule | Now | Why |
|---|---|---|
| Godot, 320x180 pixel art, 45 px/s | Unity 2.5D dioramas; walk about 1.3 m/s, tune by playtest | Owner's decision |
| "Overcome battle", retry on loss | Packing a box | Nothing was fought or lost; the label promised another game |
| Abstract void with floating objects | Moving day in a real room | The void removed the game world at its most important moment |
| Six visible stats and stress or exhaustion | Hidden stats; stress cut | They changed nothing |
| Kept memories "become permanent stats" | They become objects in the next room | A player can see an object |
| Score-style chapter screen | Carried and left objects | Counting memories made keeping a score |
| Mood ranked above mechanics | Do first, read second | This ranking produced captions beside rectangles |
| No vertical camera at all | One slow lift at the treehouse | The climb is the chapter's peak; reduced motion turns it off |
| Probability of possible lives | The player's own runs or labelled computed rooms | There was no data behind it |
| About 1 hour for a full life | No claim until measured | Home took 49 s in a scripted run |
| No audio in V1 | Small object-led sound set | Returning sounds are part of the mechanic |
| Vacation areas, seasons, transition walks | Cut | No effect on the loop |

Kept: no fail states, silent protagonist, left is past and right is future, one-way moments, free movement inside a moment.

## 15. Build order and cuts

Build the choice and new room with grey boxes before polishing any memory. If the ending does not land in grey boxes, art will not save it.

Cut in this order if late: music phrase, left-behind animations (keep the text), custom actions for the six non-critical memories, "Start over". Never cut: the three critical verbs, packing, the new room's kept objects, the last shot, "Pack again", accessibility options for Hold and Draw.

## 16. Open questions for the user

1. The family is invented: a fourth person stops coming to the table and nobody says why. Is that the right level of sadness, or should the kitchen be happier?
2. Should this stay a fictional life anyone can step into, or later become based on yours? The public repository assumes fiction.
3. Is "Florida" a fixed chapter, or may it become a less specific warm place?
