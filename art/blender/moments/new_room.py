"""The New Room: small, rented, four floors up. Bare until the box is unpacked.

kept_<memory_id> meshes show each packed object in use; hide the ones not packed.
left_home_bed is the coat that stands in for the blanket.
"""
import math
import props
from kit import Part, boards, TAU

LENGTH = 14.0
ANCHORS = {"anchor_player_start": 1.0, "anchor_station_counter": 4.0, "anchor_station_ledge": 7.5, "anchor_station_bed": 11.0}
PALETTE = {
    "wall": "#A9B4BC", "wood": "#8E6A50", "wood_dark": "#4B3D3B", "cream": "#F1E8D8", "blue": "#87ABCC", "blue_deep": "#46698A",
    "rose": "#C98676", "amber": "#EDB84E", "sage": "#7F9C72", "dusk": ("#8FA6CF", .75), "lamp": ("#FFC569", 2.2),
}
CAMERA_X, HERO_X, HERO_H = 8.75, 8.95, 1.7
SUN = {"dir": (.30, -1.0, -.72), "energy": 5.0, "colour": (1.0, .66, .32)}      # the streetlight
FILL = {"energy": 330, "colour": (.72, .82, 1.0)}
WORLD = ("#A9BCE0", .42)
LAMPS = [((4.0, .95, 2.3), 20, (1, .74, .42), .12), ((11.95, 1.75, 1.35), 22, (1, .7, .38), .1)]
WALL_Y = 2.4
KEPT_FOR_REVIEW = ("home_window", "home_garden", "home_toybox")


def ceil(x):
    """Under the eaves: the ceiling comes down over the bed."""
    return 3.75 if x < 8.8 else 3.75 - (x - 8.8) * .26


def build(m, rng):
    P = lambda n, piv=(0, 0, 0): Part(n, m, piv, rng)
    sky = P("set_sky")
    sky.cut([(-12, -14), (26, -14), (26, 10), (-12, 10)], 14, "dusk", .05)
    r = rng
    x = -6.0
    while x < 21:        # rooftops, some windows lit
        w, h, d = r.uniform(1.1, 2.0), r.uniform(.6, 1.9), r.uniform(8, 10.5)
        mat = r.choice(("blue_deep", "wood_dark", "blue_deep"))
        sky.box((w, .4, h + 5), (x + w / 2, d, (h - 5) / 2), mat, bevel=.02)
        if r.random() < .6:
            sky.cut([(x - .08, h), (x + w + .08, h), (x + w / 2, h + w * .38)], d - .2, "wood_dark", .4)
        else:
            sky.box((.16, .2, .4), (x + w * .3, d, h + .2), "wood_dark", bevel=.01)
        for i in range(max(2, int(w / .4))):
            for k in range(5):
                if r.random() < .42:
                    sky.box((.13, .02, .2), (x + .22 + i * .38, d - .22, h - .35 - k * .45), "lamp" if r.random() < .75 else "cream", bevel=0)
        x += w * r.uniform(.75, 1.05)
    sky.done()

    room = P("set_room")
    for i in range(9):
        y = -1.55 + i * .46
        cuts = sorted([-.3 + r.uniform(-.03, .03), 14.3 + r.uniform(-.03, .03), r.uniform(2, 6), r.uniform(7.5, 12)])
        for a, b in zip(cuts, cuts[1:]):
            room.box((b - a - .012, .448, .10), ((a + b) / 2, y, -.05 - r.uniform(0, .004)), "wood", bevel=.012)
    room.box((14.7, 4.4, .16), (7, .35, -.20), "wood_dark", bevel=.02); room.box((14.9, 4.6, 1.2), (7, .35, -.90), "wall", bevel=.04)
    boards(room, 0, 14, 1.17, ceil, WALL_Y, ("wall",), holes=[(6.45, 8.55, .95, 2.95)], jitter=.008)
    room.box((9.2, .6, .25), (4.27, WALL_Y - .1, 3.79), "wood_dark", bevel=.03)
    dx, dz = 14.3 - 8.8, ceil(14.3) - ceil(8.8)
    room.box((math.hypot(dx, dz) + .12, .6, .17), ((8.8 + 14.3) / 2, WALL_Y - .1, (3.75 + ceil(14.3)) / 2 + .055), "wood_dark", rot=(0, -math.degrees(math.atan2(dz, dx)), 0), bevel=.03)
    for x in (0, 14):
        room.box((.16, .34, ceil(x)), (x, WALL_Y - .08, ceil(x) / 2), "wood_dark", bevel=.03)
    for a, b in ((0, .35), (1.45, 14)):
        room.box((b - a, .06, .15), ((a + b) / 2, WALL_Y - .05, .075), "cream", bevel=.015)
    # the door you came in by, shut
    for x in (.4, 1.4):
        room.box((.12, .18, 2.2), (x, WALL_Y - .06, 1.1), "cream", bevel=.02)
    room.box((1.2, .2, .13), (.9, WALL_Y - .06, 2.2), "cream", bevel=.02); room.box((.9, .08, 2.1), (.9, WALL_Y - .04, 1.06), "blue_deep", bevel=.02)
    room.ball(.045, (1.25, WALL_Y - .12, 1.05), "amber"); room.box((.05, .05, .12), (1.7, WALL_Y - .04, 1.35), "cream", bevel=.01)
    # counter
    room.box((2.1, .62, .84), (3.35, 2.05, .46), "cream", bevel=.02); room.box((2.2, .7, .06), (3.35, 2.02, .91), "wood", bevel=.015)
    for i in range(3):
        room.box((.62, .04, .62), (2.67 + i * .68, 1.73, .46), "cream", bevel=.02); room.box((.16, .04, .025), (2.67 + i * .68, 1.70, .70), "wood_dark", bevel=.008)
    room.box((.62, .44, .03), (3.75, 2.0, .935), "blue", bevel=.01); room.box((.5, .32, .032), (3.75, 2.0, .938), "wood_dark", bevel=.01)
    room.path([(3.75, 2.28, .94), (3.75, 2.28, 1.2), (3.75, 2.2, 1.27), (3.75, 2.06, 1.24)], .02, "cream", 7)
    room.box((.5, .42, .05), (2.7, 2.03, .965), "wood_dark", bevel=.01); room.lathe([(.11, 0), (.125, .02), (.115, .15), (.05, .19), (.0, .2)], (2.7, 2.0, .99), "blue", 14)
    room.path([(2.61, 2.0, 1.12), (2.6, 2.0, 1.27), (2.7, 2.0, 1.31), (2.8, 2.0, 1.27), (2.79, 2.0, 1.12)], .012, "wood_dark", 5); room.rod((2.79, 2.0, 1.07), (2.9, 2.0, 1.15), .018, "blue")
    # wall cupboard: left door open, bare inside
    room.box((1.5, .05, .8), (3.35, 2.32, 2.05), "wood", bevel=.01)
    for z in (1.66, 2.05, 2.44):
        room.box((1.5, .34, .04), (3.35, 2.18, z), "cream", bevel=.008)
    for x in (2.6, 4.1):
        room.box((.04, .34, .82), (x, 2.18, 2.05), "cream", bevel=.008)
    room.box((.72, .04, .8), (3.74, 2.0, 2.05), "cream", bevel=.015); room.box((.025, .03, .14), (3.46, 1.97, 1.95), "wood_dark", bevel=.006)
    room.box((.72, .04, .8), (2.24, 1.98, 2.05), "cream", bevel=.015)       # swung right back so its inside faces us
    for i in range(2):
        room.lathe([(.05, 0), (.06, .01), (.063, .12), (.052, .12)], (2.85 + i * .2, 2.15, 1.68), ("blue", "cream")[i], 10)
    room.lathe([(.05, 0), (.1, .05), (.105, .08), (.09, .07)], (2.95, 2.15, 2.07), "blue", 12)
    room.rod((4.2, 2.25, 1.28), (4.75, 2.25, 1.28), .017, "wood_dark", 7); room.rod((4.2, 2.25, 1.28), (4.2, 2.4, 1.28), .02, "wood_dark"); room.rod((4.75, 2.25, 1.28), (4.75, 2.4, 1.28), .02, "wood_dark")       # towel rail, empty
    # small table: one plate, two stools
    tx, ty = 5.3, 1.25
    room.lathe([(.40, .72), (.43, .73), (.43, .76), (.41, .77)], (tx, ty, 0), "wood", 24); room.lathe([(.22, 0), (.2, .04), (.035, .1), (.035, .72)], (tx, ty, 0), "wood_dark", 12)
    for sx in (-.62, .62):
        room.cyl(.17, .045, (tx + sx, ty, .44), "wood", 14)
        for a in (.6, 2.7, 4.8):
            room.rod((tx + sx + .17 * math.cos(a), ty + .15 * math.sin(a), 0), (tx + sx + .1 * math.cos(a), ty + .09 * math.sin(a), .45), .017, "wood_dark", 5)
    room.lathe([(.06, 0), (.12, .015), (.125, .025), (.06, .012)], (tx - .2, ty - .05, .77), "blue", 16)
    room.rod((4.0, 1.3, 3.75), (4.0, 1.3, 2.62), .01, "wood_dark", 5); room.cyl(.035, .1, (4.0, 1.3, 2.54), "wood_dark", 8); room.ball(.075, (4.0, 1.3, 2.47), "lamp", (1, 1, 1.2))
    # the ledge: deep enough to sit in
    for x in (6.42, 8.58):
        room.box((.13, .24, 2.15), (x, WALL_Y - .04, 1.98), "cream", bevel=.02)
    room.box((2.35, .26, .15), (7.5, WALL_Y - .04, 3.02), "cream", bevel=.02)
    room.box((2.5, .72, .09), (7.5, WALL_Y - .28, .93), "wood", bevel=.025)
    for x in (7.15, 7.85):
        room.box((.055, .06, 2.0), (x, WALL_Y + .03, 1.95), "cream", bevel=.01)
    room.box((2.1, .06, .05), (7.5, WALL_Y + .03, 2.35), "cream", bevel=.01)
    room.rod((6.05, WALL_Y - .3, 3.18), (8.95, WALL_Y - .3, 3.18), .022, "wood_dark", 7)
    for i in range(13):     # radiator
        room.box((.075, .13, .58), (6.75 + i * .125, 1.93, .42), "cream", bevel=.025)
    room.box((1.62, .06, .05), (7.5, 1.93, .2), "cream", bevel=.01); room.rod((8.35, 1.93, .2), (8.6, 1.93, .2), .02, "cream"); room.rod((8.6, 1.93, .2), (8.6, 1.93, 0), .02, "cream")
    room.lathe([(.03, 0), (.045, .02), (.03, .05)], (8.6, 1.88, .2), "wood_dark", 8, rot=(90, 0, 0))
    # shelf brackets with nothing on them
    for x in (9.15, 9.55):
        room.box((.035, .2, .03), (x, WALL_Y - .1, 1.62), "wood_dark", bevel=.005); room.box((.035, .03, .16), (x, WALL_Y - .02, 1.55), "wood_dark", bevel=.005)
    # bed: metal frame, thin mattress
    bx, by = 11.05, 1.55
    for x, h in ((bx - 1.08, .78), (bx + 1.08, 1.12)):
        for y in (by - .48, by + .48):
            room.rod((x, y, 0), (x, y, h), .028, "wood_dark", 8); room.ball(.045, (x, y, h + .02), "wood_dark", sub=1)
        room.rod((x, by - .48, h - .05), (x, by + .48, h - .05), .022, "wood_dark", 7); room.rod((x, by - .48, .36), (x, by + .48, .36), .022, "wood_dark", 7)
        for k in range(4):
            room.rod((x, by - .3 + k * .2, .36), (x, by - .3 + k * .2, h - .05), .013, "wood_dark", 5)
    room.box((2.14, .92, .06), (bx, by, .36), "wood_dark", bevel=.01); room.box((2.08, .94, .2), (bx, by, .49), "cream", bevel=.06, seg=3)
    room.box((1.55, .97, .05), (bx - .25, by, .60), "blue", bevel=.02); room.box((.44, .68, .15), (bx + .74, by, .66), "cream", rot=(0, 8, 0), bevel=.065, seg=3)
    # crate for a bedside table, lamp, hooks, suitcase
    room.box((.42, .4, .42), (12.6, 1.75, .21), "wood", bevel=.015); room.lathe([(.07, 0), (.075, .02), (.02, .05), (.018, .2)], (12.6, 1.75, .42), "wood_dark", 10)
    room.lathe([(.15, .17), (.08, .35), (.07, .35), (.14, .17)], (12.6, 1.75, .42), "lamp", 14)
    room.box((.7, .04, .08), (13.2, WALL_Y - .05, 1.6), "wood_dark", bevel=.01)
    for i in range(3):
        room.rod((12.95 + i * .25, WALL_Y - .06, 1.58), (12.95 + i * .25, WALL_Y - .16, 1.62), .012, "cream", 5)
    room.box((.62, .24, .42), (1.95, 1.75, .22), "blue_deep", rot=(0, 0, 8), bevel=.04, seg=2); room.box((.2, .03, .04), (1.95, 1.75, .46), "wood_dark", rot=(0, 0, 8), bevel=.01)
    room.done()

    # --- packed objects, in use -------------------------------------------
    k = {mid: P(f"kept_{mid}", at) for mid, at in {
        "home_bed": (bx, by, .6), "home_window": (8.2, WALL_Y - .3, 3.18), "home_toybox": (12.8, .85, 0), "home_table": (tx + .2, ty - .03, .77),
        "home_parent": (4.45, 2.2, 1.28), "home_drawings": (2.24, 1.955, 2.05), "home_garden": (7.05, 1.98, .975),
        "home_fence": (6.6, 1.72, 0), "home_treehouse": (9.35, WALL_Y - .1, 1.65)}.items()}
    q = k["home_bed"]
    cols = ("blue_deep", "cream", "blue", "rose", "blue", "sage")
    for i in range(5):
        for j in range(3):
            q.box((.325, .33, .10), (bx - .86 + i * .32, by - .32 + j * .32, .655), cols[(i * 2 + j) % 6], bevel=.042, seg=2)
        q.box((.325, .08, .32), (bx - .86 + i * .32, by - .50, .50), cols[(i * 2 + 5) % 6], rot=(-3, 0, 0), bevel=.035, seg=2)
    c = k["home_window"]
    c.drape(8.15, 8.88, .72, 3.18, WALL_Y - .3, "cream", folds=5, gather=.15, lean=.05, depth=.045)
    for i in range(6):
        c.ball(.032, (8.19 + i * .13, WALL_Y - .3, 3.18), "amber", sub=1)
    k["home_toybox"].place((12.8, .85, 0), (0, 0, 160)); props.bus(k["home_toybox"])
    k["home_table"].place((tx + .2, ty - .03, .77)); props.plate(k["home_table"], standing=False)
    t = k["home_parent"]
    t.drape(4.3, 4.62, .92, 1.29, 2.22, "cream", folds=2, depth=.02)
    for z in (1.0, 1.05):
        t.box((.33, .012, .018), (4.46, 2.185, z), "rose", bevel=0)
    t.lathe([(.05, .13), (.062, .12), (.065, 0), (.05, 0)], (4.18, 1.95, .945), "rose", 10)                 # cup, dried, upside down
    k["home_drawings"].place((2.24, 1.955, 1.90), (3, 3, 0)); props.drawing(k["home_drawings"])
    g = k["home_garden"]
    g.place((7.05, 1.98, .975)); props.jar(g)
    stem = [(0, 0, .2), (.02, 0, .32), (.06, .01, .42), (.13, .02, .50)]
    g.path(stem, .009, "sage", 5)
    for (x_, y_, z_), s in zip(stem[1:], (-1, 1, 1)):
        g.cut([(x_, z_ - .01), (x_ + .06 * s, z_ - .01), (x_ + .11 * s, z_ + .05), (x_ + .03 * s, z_ + .05)], y_ - .01, "sage", .01)
    f = k["home_fence"]
    f.rod((6.52, 1.60, 0), (6.70, 1.86, .84), .023, "wood_dark", 7, .016); f.rod((6.66, 1.79, .62), (6.80, 1.74, .74), .011, "wood_dark", 5)
    s = k["home_treehouse"]
    s.place((9.35, WALL_Y - .14, 1.635)); props.rung(s)
    s.lathe([(.05, 0), (.062, .01), (.065, .12), (.052, .12)], (.05, 0, .08), "blue", 10)
    s.place()
    for part in k.values():
        part.done()
    coat = P("left_home_bed", (bx, by, .6))
    coat.box((1.0, .86, .07), (bx - .25, by - .06, .645), "wood_dark", rot=(2, 0, 6), bevel=.03, seg=2); coat.box((.3, .62, .06), (bx + .30, by - .04, .665), "wood_dark", rot=(0, -4, 6), bevel=.028, seg=2)
    for s_ in (-1, 1):
        coat.box((.62, .19, .065), (bx - .05, by - .06 + .46 * s_ + (.05 if s_ < 0 else -.06), .66 if s_ > 0 else .60), "wood_dark", rot=(20 if s_ < 0 else 0, 0, 14 * s_), bevel=.028, seg=2)
    for i in range(3):
        coat.cyl(.022, .012, (bx - .55 + i * .24, by - .12 + i * .025, .682), "cream", 8, bevel=.003)
    coat.done()
    fg = P("set_foreground")
    fg.box((.5, .36, .03), (.1, -1.35, .015), "wood_dark", bevel=.01); fg.box((.12, .26, .09), (0, -1.35, .07), "blue_deep", rot=(0, 0, 6), bevel=.03); fg.box((.12, .26, .09), (.2, -1.35, .07), "blue_deep", rot=(0, 0, -4), bevel=.03)
    fg.done()


def dress(props_module):
    """Review render only: one possible packing."""
    import bpy
    for o in bpy.data.objects:
        if o.name.startswith("kept_"):
            o.hide_render = o.name[5:] not in KEPT_FOR_REVIEW
        if o.name == "left_home_bed":
            o.hide_render = "home_bed" in KEPT_FOR_REVIEW
