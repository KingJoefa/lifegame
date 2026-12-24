"""Morning Light: attic bedroom at dawn. Safe, drowsy, everything too big."""
import math
import props
from kit import Part, boards, cloud, ellipse, hills, TAU

LENGTH = 12.0
ANCHORS = {"anchor_player_start": 1.0, "anchor_exit": 11.0,
           "anchor_home_bed": 2.5, "anchor_home_window": 5.5, "anchor_home_toybox": 8.5}
PALETTE = {
    "wall": "#EBC296", "wall_b": "#E3B384", "wood": "#A8724A", "wood_dark": "#6B4531", "cream": "#F6E8CE",
    "blue": "#87ABCC", "blue_deep": "#46698A", "rose": "#C98676", "amber": "#EDB84E", "sage": "#85A07C",
    "glow": ("#FFDFAE", 1.0),
}
CAMERA_X, HERO_X, HERO_H = 5.6, 5.0, 1.1
SUN = {"dir": (-.42, -1.0, -.80), "energy": 7.5, "colour": (1.0, .80, .56)}
FILL = {"energy": 760, "colour": (1.0, .84, .70)}
WORLD = ("#FFDDB8", .60)
LAMPS = [((5.4, 1.9, 2.3), 45, (1, .82, .55), .7), ((11.0, 2.0, 1.4), 60, (1, .85, .6), .4)]
WALL_Y = 2.6


def roof(x):
    """Gable: low at the ends, highest over the window."""
    return 4.12 - abs(x - 5.5) * (.30 if x < 5.5 else .26)


def build(m, rng):
    P = lambda n, piv=(0, 0, 0), parent=None: Part(n, m, piv, rng, parent)

    sky = P("set_sky")
    sky.cut([(-12, -14), (24, -14), (24, 10), (-12, 10)], 11, "glow", .05)
    cloud(sky, .4, 9.5, 4.9, 1.2, "cream"); cloud(sky, 9.8, 9.8, 4.9, 1.5, "cream")
    cloud(sky, 4.6, 8.5, 2.5, .75, "wall_b")
    hills(sky, -12, 24, 8.8, 1.2, .5, "blue", 3)
    hills(sky, -12, 24, 7.6, .7, .45, "sage", 8)
    sky.done()

    room = P("set_room")
    # floor boards run along the walk so the eye travels right; ends are ragged like a model base
    for i in range(9):
        y = -1.55 + i * .5
        cuts = sorted([-.3 + rng.uniform(-.03, .03), 12.3 + rng.uniform(-.03, .03)]
                      + [rng.uniform(2, 5), rng.uniform(6.5, 10)])
        for a, b in zip(cuts, cuts[1:]):
            room.box((b - a - .012, .488, .10), ((a + b) / 2, y, -.05 - rng.uniform(0, .004)), "wood", bevel=.012)
    room.box((12.7, 4.6, .16), (6, .45, -.20), "wood_dark", bevel=.02)
    room.box((12.9, 4.8, 1.2), (6, .45, -.90), "wall_b", bevel=.04)
    boards(room, 0, 12, .62, roof, WALL_Y, ("wall", "wall_b"),
           holes=[(4.55, 6.45, 1.05, 2.95), (10.5, 11.5, 0, 2.15), (5.5, 5.5, 0, 0)])   # last one only splits a board at the ridge
    room.box((10.4, .07, .2), (5.25, WALL_Y - .05, .10), "cream", bevel=.02)
    room.box((.42, .07, .2), (11.77, WALL_Y - .05, .10), "cream", bevel=.02)
    # roof beams make the house outline readable
    for x0, x1 in ((-.35, 5.5), (5.5, 12.35)):
        dx, dz = x1 - x0, roof(x1) - roof(x0)
        room.box((math.hypot(dx, dz) + .1, .75, .15), ((x0 + x1) / 2, WALL_Y - .15, (roof(x0) + roof(x1)) / 2 + .06),
                 "wood_dark", rot=(0, -math.degrees(math.atan2(dz, dx)), 0), bevel=.03)
    for x in (0, 12):  # end posts of the section cut
        room.box((.16, .34, roof(x)), (x, WALL_Y - .08, roof(x) / 2), "wood_dark", bevel=.03)
    # half-open door to the right: the future is lit
    for x in (10.45, 11.55):
        room.box((.13, .2, 2.25), (x, WALL_Y - .06, 1.125), "cream", bevel=.02)
    room.box((1.36, .22, .15), (11, WALL_Y - .06, 2.25), "cream", bevel=.02)
    room.place((11.48, WALL_Y - .1, 0), (0, 0, 62))
    room.box((.94, .06, 2.1), (-.47, 0, 1.08), "blue_deep", bevel=.015)
    for z, h in ((.58, .75), (1.5, .85)):
        room.box((.6, .09, h), (-.47, 0, z), "blue", bevel=.03)
    room.ball(.045, (-.85, -.08, 1.05), "amber")
    room.place()
    room.box((1.7, .05, 2.6), (11.0, WALL_Y + .75, 1.25), "glow", bevel=0)      # lit hall beyond
    # rug: concentric ovals, on the walk line
    for i, (rx, mat) in enumerate(((1.75, "blue_deep"), (1.5, "cream"), (1.25, "blue"), (.8, "cream"), (.55, "rose"))):
        room.lathe([(1, 0), (1, .012)], (5.6, .1, .001 + i * .008), mat, 28, scale=(rx, rx * .42, 1))
    # wall life: shelf, books, pictures, height chart
    room.box((1.5, .3, .06), (8.5, 2.42, 1.95), "wood_dark", bevel=.015)
    for x in (7.95, 9.05):
        room.box((.05, .22, .2), (x, 2.46, 1.83), "wood_dark", bevel=.01)
    x = 7.85
    for i in range(9):
        w, h = rng.uniform(.06, .11), rng.uniform(.26, .4)
        room.box((w, .2, h), (x + w / 2, 2.42, 1.98 + h / 2), ("rose", "blue_deep", "cream", "sage", "amber")[i % 5],
                 rot=(0, 9 if i == 8 else 0, 0), bevel=.01)
        x += w + .008
    room.lathe([(.1, 0), (.13, .02), (.15, .2), (.12, .2)], (9.0, 2.42, 1.98), "rose", 10)
    for k in range(7):
        a = TAU * k / 7
        room.rod((9.0, 2.42, 2.15), (9.0 + .19 * math.cos(a), 2.42 + .1 * math.sin(a), 2.5 + .08 * math.sin(a * 2)),
                 .03, "sage", 5, .012)
    for px, pz, w, h, mat in ((3.3, 2.35, .5, .62, "sage"), (1.35, 2.35, .62, .48, "blue")):
        room.box((w, .05, h), (px, WALL_Y - .06, pz), "wood_dark", rot=(0, rng.uniform(-3, 3), 0), bevel=.015)
        room.box((w - .1, .04, h - .1), (px, WALL_Y - .085, pz), "cream", bevel=.005)
        room.cut(ellipse(px, pz - .08, w * .32, h * .25, 12, 0, math.pi), WALL_Y - .125, mat, .02)
        room.cut(ellipse(px + .1, pz + .12, .055, .055, 10), WALL_Y - .125, "amber", .02)
    for i in range(7):   # growth marks beside the door
        room.box((.16 if i % 2 else .1, .02, .018), (10.12, WALL_Y - .03, .75 + i * .11), "wood_dark", bevel=0)
    # bedside stool with lamp
    room.cyl(.27, .05, (4.22, 1.75, .56), "wood_dark", 14)
    for a in (.5, 2.6, 4.7):
        room.rod((4.22 + .24 * math.cos(a), 1.75 + .2 * math.sin(a), 0), (4.22 + .12 * math.cos(a), 1.75 + .1 * math.sin(a), .57), .028, "wood_dark")
    room.lathe([(.09, 0), (.1, .03), (.03, .07), (.025, .26)], (4.22, 1.75, .61), "rose", 10)
    room.lathe([(.2, .22), (.11, .46), (.1, .46), (.19, .22)], (4.22, 1.75, .61), "glow", 14)
    # paper stars hang from the beam
    for i, (sx, sz) in enumerate(((1.0, 2.05), (2.15, 2.95), (9.9, 2.6), (7.35, 3.05), (3.62, 3.0))):
        room.cut(props.star(sx, sz, .13), 1.5 + .1 * i, "amber", .03)
        room.rod((sx, 1.52 + .1 * i, sz + .1), (sx, 1.52 + .1 * i, roof(sx) + .02), .006, "cream", 4)
    for sx in (3.35, 3.6):   # slippers
        room.lathe([(.055, 0), (.065, .03), (.04, .07), (0, .08)], (sx, .55, 0), "blue", 9, scale=(1, 1.9, 1))
    room.done()

    # --- memories ---------------------------------------------------------
    bed = P("mem_home_bed", (2.5, 1.5, 0))
    by = 1.55     # oversized: mattress top is chest high on the child
    for x, h in ((.75, 1.75), (3.72, 1.05)):
        bed.box((.13, 1.55, h - .35), (x, by, h / 2 + .1), "wood_dark", bevel=.03)
        for y in (by - .75, by + .75):
            bed.box((.17, .17, h), (x, y, h / 2), "wood_dark", bevel=.03)
            bed.ball(.12, (x, y, h + .08), "wood_dark")
    bed.box((3.0, 1.42, .24), (2.23, by, .42), "wood_dark", bevel=.03)
    bed.box((2.88, 1.44, .36), (2.23, by, .70), "cream", bevel=.09, seg=3)
    bed.box((.62, 1.0, .30), (1.22, by, 1.02), "cream", rot=(0, -24, 3), bevel=.13, seg=3)
    # soft rabbit on the pillow
    bed.place((1.42, by - .42, 1.13), (0, -14, 0))
    bed.ball(.15, (0, 0, .1), "rose", (1, .9, 1.1)); bed.ball(.115, (.01, -.02, .32), "rose")
    for s in (-1, 1):
        bed.ball(.045, (.05 * s, 0, .50), "rose", (.8, .6, 2.6), rot=(0, 12 * s, 0))
        bed.ball(.055, (.11 * s, -.1, .03), "rose", (1, 1.5, .9)); bed.ball(.045, (.14 * s, -.06, .18), "rose", (1, 1, 1.5))
    bed.ball(.05, (0, -.13, .1), "cream", (1.3, .6, 1.5))
    bed_ob = bed.done()
    # quilt is separate so Unity can lift it: puffed squares, folded open at the pillow
    q = P("part_blanket", (2.5, by, .9), bed_ob)
    cols = ("blue", "blue_deep", "cream", "blue", "rose", "blue", "blue_deep", "sage")
    for i in range(5):
        for j in range(4):
            q.box((.40, .385, .15), (1.88 + i * .39, by - .57 + j * .38, .93 + rng.uniform(-.012, .012)),
                  cols[(i * 3 + j * 2) % 8], bevel=.055, seg=2)
        for r_ in range(2):
            q.box((.40, .12, .36), (1.88 + i * .39, by - .80, .76 - r_ * .35), cols[(i * 5 + r_ * 3 + 1) % 8],
                  rot=(-3, 0, 0), bevel=.05, seg=2)
    q.box((.34, 1.62, .15), (1.72, by - .03, 1.04), "cream", rot=(0, -10, 0), bevel=.07, seg=3)
    q.done()

    win = P("mem_home_window", (5.5, WALL_Y, 0))
    y = WALL_Y - .04
    for x in (4.52, 6.48):
        win.box((.14, .24, 2.1), (x, y, 2.0), "cream", bevel=.025)
    win.box((2.2, .26, .16), (5.5, y, 3.0), "cream", bevel=.025)
    win.box((2.4, .44, .12), (5.5, y - .1, 1.02), "cream", bevel=.03)
    win.box((.07, .08, 1.9), (5.5, y + .05, 2.0), "cream", bevel=.015)
    for z in (1.65, 2.32):
        win.box((1.9, .07, .06), (5.5, y + .05, z), "cream", bevel=.015)
    win.rod((4.0, y - .28, 3.12), (7.0, y - .28, 3.12), .03, "wood_dark", 8)
    for x in (4.0, 7.0):
        win.ball(.07, (x, y - .28, 3.12), "amber")
    # sill: a jar with a sprig, a paper boat
    win.lathe([(.06, 0), (.07, .02), (.07, .14), (.05, .17), (.05, .19)], (5.02, y - .18, 1.08), "blue", 10)
    for dx, h in ((-.09, .30), (.02, .40), (.1, .28)):
        win.rod((5.02, y - .18, 1.2), (5.02 + dx, y - .18, 1.2 + h), .01, "sage", 4)
        win.ball(.045, (5.02 + dx, y - .18, 1.2 + h), "rose", (1, .6, 1), sub=1)
    win.cut([(5.80, 1.17), (6.16, 1.17), (6.08, 1.08), (5.88, 1.08)], y - .22, "blue_deep", .09)
    win.cut([(5.90, 1.18), (6.06, 1.18), (5.98, 1.36)], y - .19, "blue_deep", .02)
    win_ob = win.done()
    # The Draw verb: shown drawn open at the right. Pivot is its left edge on the rail; Unity scales or slides it.
    c = P("part_curtain", (6.25, y - .28, 3.12), win_ob)
    c.drape(6.25, 6.95, .58, 3.12, y - .28, "cream", folds=5, gather=.2, lean=.08, depth=.05)
    for i in range(6):
        c.ball(.035, (6.29 + i * .125, y - .28, 3.12), "amber", sub=1)
    c.done()

    toy = P("mem_home_toybox", (8.5, 1.2, 0))
    ty = 1.25
    toy.box((1.35, .06, .62), (8.5, ty - .36, .36), "amber", bevel=.02)
    toy.box((1.35, .06, .62), (8.5, ty + .36, .36), "amber", bevel=.02)
    for x in (7.85, 9.15):
        toy.box((.06, .7, .62), (x, ty, .36), "amber", bevel=.02)
    toy.box((1.3, .7, .3), (8.5, ty, .3), "wood_dark", bevel=0)
    toy.box((1.45, .82, .09), (8.5, ty, .045), "wood_dark", bevel=.02)
    toy.cut(props.star(8.5, .38, .19), ty - .43, "blue_deep", .05)
    toy.ball(.2, (8.13, ty, .72), "blue"); toy.lathe([(.202, -.035), (.206, 0), (.202, .035)], (8.13, ty, .72), "cream", 16, rot=(20, 30, 0))
    toy.place((8.62, ty, .62))
    toy.ball(.17, (0, 0, .06), "wood"); toy.ball(.15, (0, -.02, .32), "wood")
    for s in (-1, 1):
        toy.ball(.055, (.11 * s, 0, .45), "wood"); toy.ball(.06, (.19 * s, -.08, .14), "wood", (1, 1, 1.5), rot=(0, -40 * s, 0))
    toy.ball(.06, (0, -.15, .29), "cream", (1.1, .7, .85))
    toy.place()
    toy.cut([(9.0, .78), (9.22, 1.12), (9.06, 1.42), (8.86, 1.1)], ty + .1, "rose", .02)
    toy.rod((9.0, ty + .09, .72), (9.06, ty + .09, 1.42), .012, "wood_dark", 4)
    for i, (bx_, bz, mat, r_) in enumerate(((7.32, .09, "blue", 8), (7.52, .09, "rose", -14), (7.42, .27, "cream", 5))):
        toy.box((.17, .17, .17), (bx_, ty - .55, bz), mat, rot=(0, 0, r_), bevel=.018)
    toy_ob = toy.done()
    lid = P("part_toybox_lid", (8.5, ty + .39, .70), toy_ob)     # pivot on the hinge
    lid.box((1.45, .07, .74), (8.5, ty + .56, 1.0), "amber", rot=(-18, 0, 0), bevel=.03)
    lid.done()
    b = P("part_bus", (9.65, ty - .55, 0), toy_ob)
    b.place((9.65, ty - .55, 0), (0, 0, 172), 1.15)             # nose to the left: it curves back to the past
    props.bus(b)
    b.done()

    # low foreground, kept away from anchors
    fg = P("set_foreground")
    z = 0
    for w, h, mat in ((.62, .12, "blue_deep"), (.52, .09, "cream"), (.56, .11, "wood_dark"), (.40, .08, "rose")):
        fg.box((w, .4, h), (.15 + rng.uniform(-.04, .04), -1.35, z + h / 2), mat, rot=(0, 0, rng.uniform(-9, 9)), bevel=.012)
        z += h
    for i, (x, r_) in enumerate(((6.9, .07), (7.2, .06), (3.45, .07))):   # marbles
        fg.ball(r_, (x, -1.3 + .05 * i, r_), ("blue", "amber", "sage")[i])
    for x, z, mat, r_ in ((11.75, .085, "blue", 20), (12.0, .085, "amber", -10), (11.88, .255, "rose", 40)):
        fg.box((.17, .17, .17), (x, -1.28, z), mat, rot=(0, 0, r_), bevel=.018)
    fg.done()
