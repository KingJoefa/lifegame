# Art bible: Home slice

Replaces the pixel-art rules in the root `ART_DIRECTION.md`. Camera calm, faceless hero and "left is past, right is future" still stand.
Renders: `docs/review/art/`. Pipeline: `art/README.md`.

## The look in one line
A handmade model theatre: painted card, balsa and folded cloth, lit like a stage by one believable light.

## Rules that make it work
1. **One wall, one floor, one light.** Each set is a shallow box with a flat back. The cut edge of floor, roof beam and end posts shows, so it reads as a model.
2. **Red belongs to the protagonist.** No prop, wall or flower uses the coat red. Use dusty rose or orange instead.
3. **The exit glows.** Every set has a brighter opening in the back wall on the right.
4. **Keep the walk line clear.** Foreground objects in front of the hero stay under about 0.45 m. `check.py` fails anything from 0.6 to 2 m high.
5. **One idea per object.** A star on the toy box, a cat on the fridge, painted pickets. If it needs a label, redraw the outline.
6. **Packed objects keep their colours.** `props.py` uses the same colour names in every set, so the bus is recognised later.
7. **Leave quiet space.** The upper wall carries text and mood. Crowd the memory, not the wall.

## Camera
Vertical FOV 16.5 degrees, 17 m back, 4.15 m up, tilted down 8 degrees. In Unity: position `(x, 4.15, -17)`, rotation `(8, 0, 0)`.
It shows about 8.8 by 4.9 m. Follow X only; stop about 3.8 m from each end. The treehouse lift is the one exception.

## Palette and light

| Set | Main colours | Key light | Feeling |
|---|---|---|---|
| Morning Light | peach `EBC296`, quilt blues `87ABCC` `46698A`, amber `EDB84E` | Low sun through the window from behind, warm lamp | Safe, drowsy |
| Kitchen Warmth | butter `EFC878`, teal `5E8C8A`, orange `E08A48`, parent mauve `8C7A9C` | Late sun over the sink, pool of light on the table | Loved, already slipping |
| Backyard Discovery | greens `7FA05F` `5B8157` `A9B965`, peach sky `FBD3A4`, cream fence | Low golden sun from the left, long shadows to the right | Ready and afraid |
| Letting Go | faded `DBC8A6`, `EADCC2` patches, card brown | Plain noon through bare windows | Emptied |
| New Room | blue-grey `A9B4BC`, dusk `8FA6CF`, lit windows `FFC569` | Amber streetlight on the floor, bare bulb | Small, possible |

Exact values live in each `moments/*.py` file. Morning Light is rendered after the curtain is drawn. The spec opens it in dark blue, which is a lighting state, not new art.

## Scale
- 1 unit is 1 m. Bedroom furniture is about 1.3 times real size; other sets are real size.
- Packable props are drawn 1.1 to 1.45 times life size, or they vanish at 1280x720.

## Materials
- Flat colour, roughness 0.85, no textures. Bevels catch the light and do the work of detail.
- Slight misalignment is deliberate, under 2 degrees or 2 cm. More looks like a bug.
- Foliage is faceted. Cloth and people are smooth. Nothing is glossy.

## Characters
- **Protagonist:** no face, ever. Red coat, cream scarf trailing to the past, satchel, dark hair. Faces +X; turn about 28 degrees towards the camera when walking.
- Built like a jointed puppet: `protagonist` with children `head`, `arm_L`, `arm_R`, `leg_L`, `leg_R`, pivoted at the joints. Swing 20 to 25 degrees; no skeleton needed.
- Ages by scale. Set the `head` scale first, then the root so total height matches:

| Age | Height | `head` scale | Root scale |
|---|---|---|---|
| 6 | 1.1 m | 1.0 | 0.89 |
| 10 | 1.35 m | 0.92 | 1.12 |
| 17 | 1.7 m | 0.76 | 1.49 |

- **Other people:** simpler than the hero, muted colour, turned away. The parent is told by posture: bowed head, towel on the shoulder.

## Budgets (web first)
Per set: under 50,000 triangles, 11 materials or fewer. Current sets use 8,000 to 26,000 triangles and 10 or 11 materials.
Submeshes (about one draw call each before shadows) run from 16 to 53. If web is slow, move to one material with a colour strip texture before cutting shapes.

## Unity will not look like these renders
The renders use Cycles, which bounces light. URP on the web does not, so expect darker corners and flatter shadows at first.
- Bake lightmaps or use light probes; without either, use gradient ambient light tinted to the set.
- One directional light with soft shadows, matching each file's `SUN` direction. Window patches depend on the wall casting shadows and `set_sky` not casting.
- Add screen-space ambient occlusion if the web frame rate allows. Contact shadow is most of the miniature feel.
- Tonemapping: Neutral. The renders use the Khronos neutral curve, so ACES would shift the colours.
- Glow panels and lamps are emissive. Emission may need setting by hand after import; add slight bloom.
- Dust, steam, leaves and light shafts are Unity effects and are not in the models.

## Avoid
Outlines, gloss, photo textures, black shadows, pure white, busy patterns behind the hero, faces, camera shake, extra props "for realism".

## Needs a human or an artist
- A person's judgement on mood, above all the parent and the packing room.
- Walk, climb and Hold animation. Rotated limbs pass at this size; the ladder climb and sitting on the ledge will not.
- The age-17 figure: a scaled child, not a teenager. The first thing an artist should replace.
- Curtain and blanket movement: the meshes can slide, scale or lift but have no cloth motion.
- Colour-blind and low-contrast checks inside the real game.
