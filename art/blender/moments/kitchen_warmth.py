"""Kitchen Warmth: golden light, four chairs, one adult with their back to us."""
import math
import props
from kit import Part, boards, cloud, ellipse, hills, tree, TAU

LENGTH = 14.0
ANCHORS = {"anchor_player_start": 1.0, "anchor_exit": 13.0,
           "anchor_home_table": 4.0, "anchor_home_parent": 7.5, "anchor_home_drawings": 11.0}
PALETTE = {
    "wall": "#EFC878", "wall_b": "#E8BB64", "wood": "#9A623C", "wood_dark": "#5B3A2B", "cream": "#F7E9CC",
    "teal": "#5E8C8A", "teal_deep": "#39605F", "parent": "#8C7A9C", "orange": "#E08A48", "skin": "#D9A583",
    "glow": ("#FFD795", 1.1),
}
CAMERA_X, HERO_X, HERO_H = 7.75, 6.25, 1.35
SUN = {"dir": (-.55, -1.0, -.85), "energy": 6.5, "colour": (1.0, .76, .46)}
FILL = {"energy": 720, "colour": (1.0, .82, .62)}
WORLD = ("#FFD9A0", .55)
LAMPS = [((4.0, .75, 2.05), 60, (1, .72, .38), .2), ((13.0, 1.9, 1.4), 60, (1, .85, .6), .4)]
WALL_Y = 2.6


def mug(p, x, y, z, mat):
    p.lathe([(.05, 0), (.062, .01), (.065, .13), (.052, .13), (.05, .03)], (x, y, z), mat, 10)
    p.path([(x + .06, y, z + .10), (x + .105, y, z + .085), (x + .105, y, z + .045), (x + .06, y, z + .03)], .011, mat, 5)


def chair(p, x, y, mat, rot=0):
    """Sitter looks along +X before rot."""
    p.place((x, y, 0), (0, 0, rot))
    p.box((.46, .46, .06), (0, 0, .5), mat, bevel=.02)
    for dx in (-.19, .19):
        for dy in (-.19, .19):
            p.box((.055, .055, .5), (dx, dy, .25), mat, bevel=.012)
    for dy in (-.19, .19):
        p.box((.05, .055, .62), (-.23, dy, .82), mat, rot=(0, -6, 0), bevel=.012)
    for z in (.78, .95, 1.1):
        p.box((.035, .40, .09), (-.22 - (z - .75) * .11, 0, z), mat, bevel=.012)
    p.place()


def build(m, rng):
    P = lambda n, piv=(0, 0, 0), parent=None: Part(n, m, piv, rng, parent)

    sky = P("set_sky")
    sky.cut([(-12, -14), (26, -14), (26, 10), (-12, 10)], 11, "glow", .05)
    cloud(sky, 1.6, 9.5, 5.2, 1.3, "cream"); cloud(sky, 11.2, 9.7, 5.0, 1.6, "cream")
    hills(sky, -12, 26, 8.6, 1.35, .4, "orange", 5)
    hills(sky, -12, 26, 7.4, .85, .4, "teal", 11)
    for x, s in ((-1.6, 1.1), (6.7, .62), (8.5, .8), (15.4, 1.2)):
        sky.place((x, 5.6, -.1), scale=s)
        tree(sky, 0, 0, 2.6, "wood_dark", ("teal_deep", "teal"), 1.1)
    sky.place()
    sky.done()

    room = P("set_room")
    s = .665
    for i in range(22):
        for j in range(7):
            x, y = -.32 + s * (i + .5), -1.8 + s * (j + .5)
            room.box((s - .012, s - .012, .08), (x, y, -.04 - rng.uniform(0, .004)),
                     "cream" if (i + j) % 2 else "teal", bevel=0)
    room.box((14.7, 4.7, .16), (7, .50, -.17), "wood_dark", bevel=.02)
    room.box((14.9, 4.9, 1.2), (7, .50, -.87), "wall_b", bevel=.04)
    boards(room, 0, 14, .7, lambda x: 3.95, WALL_Y, ("wall", "wall_b"),
           holes=[(6.75, 8.35, 1.45, 2.75), (12.5, 13.5, 0, 2.15)])
    # wainscot, rails, cornice
    for a, b in ((0, 5.1), (9.9, 12.4), (13.6, 14)):
        n = max(1, round((b - a) / .35))
        for i in range(n):
            w = (b - a) / n
            room.box((w - .012, .05, .95), (a + w * (i + .5), WALL_Y - .05, .55), "cream", bevel=.012)
        room.box((b - a, .1, .07), ((a + b) / 2, WALL_Y - .07, 1.05), "wood", bevel=.015)
        room.box((b - a, .09, .14), ((a + b) / 2, WALL_Y - .07, .07), "wood", bevel=.015)
    room.box((14.6, .7, .16), (7, WALL_Y - .12, 4.03), "wood_dark", bevel=.03)
    for x in (0, 14):
        room.box((.16, .34, 3.95), (x, WALL_Y - .08, 1.975), "wood_dark", bevel=.03)
    for x in (1.7, 5.5, 9.6, 12.05):   # exposed joists come towards the viewer
        room.box((.15, 1.5, .17), (x, 1.75, 3.84), "wood_dark", bevel=.025)
    # window over the sink
    for x in (6.72, 8.38):
        room.box((.12, .2, 1.45), (x, WALL_Y - .05, 2.1), "cream", bevel=.02)
    room.box((1.85, .22, .13), (7.55, WALL_Y - .05, 2.80), "cream", bevel=.02)
    room.box((1.95, .34, .09), (7.55, WALL_Y - .09, 1.42), "cream", bevel=.02)
    room.box((.06, .06, 1.3), (7.55, WALL_Y + .03, 2.1), "cream", bevel=.01)
    room.box((1.6, .06, .05), (7.55, WALL_Y + .03, 2.2), "cream", bevel=.01)
    room.drape(6.62, 8.48, 2.42, 2.86, WALL_Y - .2, "teal", folds=11, depth=.035)
    # counter run
    a, b = 5.3, 9.75
    room.box((b - a, .72, .82), ((a + b) / 2, 2.2, .47), "teal", bevel=.02)
    room.box((b - a - .1, .6, .1), ((a + b) / 2, 2.2, .05), "wood_dark", bevel=.01)
    room.box((b - a + .1, .82, .08), ((a + b) / 2, 2.17, .92), "wood", bevel=.02)
    n = 7
    for i in range(n):
        w = (b - a) / n
        x = a + w * (i + .5)
        room.box((w - .07, .05, .46), (x, 1.83, .37), "teal", bevel=.02)
        room.box((w - .07, .05, .19), (x, 1.83, .74), "teal", bevel=.02)
        room.cyl(.022, .04, (x, 1.81, .74), "cream", 7, rot=(90, 0, 0), bevel=.005)
        room.cyl(.022, .04, (x + w * .3 * (-1) ** i, 1.81, .5), "cream", 7, rot=(90, 0, 0), bevel=.005)
    # sink and tap, stove with pot, jars, drying rack with cups
    room.box((.9, .1, .24), (7.6, 1.80, .82), "cream", bevel=.03, seg=2)
    room.path([(7.6, 2.45, .95), (7.6, 2.45, 1.25), (7.6, 2.38, 1.32), (7.6, 2.25, 1.30), (7.6, 2.22, 1.22)], .022, "cream", 7)
    room.box((.8, .74, .03), (5.8, 2.17, .975), "wood_dark", bevel=.01)
    room.lathe([(.17, 0), (.2, .02), (.2, .22), (.21, .23), (0, .27)], (5.7, 2.1, .99), "orange", 16)
    room.ball(.03, (5.7, 2.1, 1.29), "cream")
    room.rod((5.88, 2.1, 1.17), (6.16, 2.02, 1.2), .02, "wood_dark")
    room.box((.62, .4, .03), (8.45, 2.12, .975), "wood_dark", bevel=.008)
    for i in range(3):
        mug(room, 8.28 + i * .17, 2.05, .99, ("cream", "orange", "teal_deep")[i])
    for x, r_, h, mat in ((8.98, .09, .27, "cream"), (9.2, .075, .2, "orange")):
        room.cyl(r_, h, (x, 2.3, .96), mat, 12); room.cyl(r_ * .8, .05, (x, 2.3, .96 + h), "wood_dark", 12)
    room.box((.34, .22, .22), (9.52, 2.15, 1.07), "teal_deep", bevel=.05, seg=2)      # toaster
    for dx in (-.04, .06):
        room.box((.2, .03, .14), (9.5, 2.15 + dx, 1.21), "wood", bevel=.02)
    # hanging pans and open shelves each side of the window
    room.rod((5.2, 2.4, 2.55), (6.5, 2.4, 2.55), .02, "wood_dark")
    for x, r_, mat in ((5.4, .15, "orange"), (5.8, .19, "wood_dark"), (6.22, .13, "teal_deep")):
        room.rod((x, 2.4, 2.55), (x, 2.4, 2.28), .014, mat, 5)
        room.cyl(r_, .06, (x, 2.43, 2.28 - r_), mat, 16, rot=(90, 0, 0))
    for z in (1.75, 2.3):
        room.box((1.15, .3, .055), (9.2, 2.42, z), "wood_dark", bevel=.012)
    for i in range(4):
        room.lathe([(.06, 0), (.11, .05), (.115, .09), (.1, .08)], (8.83 + i * .245, 2.4, 1.78), ("cream", "teal", "orange", "cream")[i], 12)
    for i in range(6):
        room.cyl(.15, .02, (8.95, 2.4, 2.33 + i * .024), "cream" if i % 2 else "teal", 14, bevel=.004)
    room.lathe([(.07, 0), (.11, .06), (.1, .2), (.05, .26), (.06, .3)], (9.5, 2.4, 2.33), "orange", 12)
    # dresser and wall clock on the left
    room.box((1.35, .5, .95), (1.35, 2.25, .5), "wood", bevel=.03)
    for dx in (-.33, .33):
        room.box((.58, .05, .7), (1.35 + dx, 1.98, .5), "wood_dark", bevel=.03)
        room.ball(.03, (1.35 + dx * .3, 1.94, .55), "cream", sub=1)
    room.box((1.45, .58, .06), (1.35, 2.23, 1.0), "wood_dark", bevel=.015)
    room.lathe([(.08, 0), (.15, .1), (.13, .25), (.06, .33), (.08, .38)], (1.15, 2.2, 1.03), "teal", 14)
    for k in range(6):
        a_ = TAU * k / 6
        tip = (1.15 + .22 * math.cos(a_), 2.2 + .1 * math.sin(a_), 1.72 + .1 * math.sin(a_ * 2 + 1))
        room.rod((1.15, 2.2, 1.38), tip, .012, "teal_deep", 5)
        room.ball(.075, tip, "cream" if k % 2 else "orange", (1, .7, 1), sub=1)
    room.box((.34, .05, .28), (1.72, 2.2, 1.18), "wood_dark", rot=(-8, 0, -8), bevel=.015)
    room.box((.24, .04, .18), (1.72, 2.175, 1.18), "cream", rot=(-8, 0, -8), bevel=.005)
    room.cyl(.27, .07, (2.6, WALL_Y - .02, 2.45), "wood_dark", 20, rot=(90, 0, 0))
    room.cyl(.22, .03, (2.6, WALL_Y - .08, 2.45), "cream", 20, rot=(90, 0, 0))
    room.rod((2.6, WALL_Y - .12, 2.45), (2.6, WALL_Y - .12, 2.62), .012, "wood_dark", 5)
    room.rod((2.6, WALL_Y - .12, 2.45), (2.49, WALL_Y - .12, 2.39), .014, "wood_dark", 5)
    for i, x in enumerate((.95, 1.6)):
        room.box((.44, .05, .56), (x, WALL_Y - .03, 2.38 - .05 * i), "wood_dark", rot=(0, 2 - 4 * i, 0), bevel=.015)
        room.box((.33, .04, .45), (x, WALL_Y - .06, 2.38 - .05 * i), "teal" if i else "cream", rot=(0, 2 - 4 * i, 0), bevel=.005)
    # screen door out, late sun behind it
    for x in (12.45, 13.55):
        room.box((.13, .2, 2.25), (x, WALL_Y - .06, 1.125), "cream", bevel=.02)
    room.box((1.36, .22, .15), (13, WALL_Y - .06, 2.25), "cream", bevel=.02)
    room.place((13.5, WALL_Y - .1, 0), (0, 0, 60))
    for x in (-.06, -.9):
        room.box((.12, .05, 2.1), (x, 0, 1.08), "teal_deep", bevel=.012)
    for z in (.12, .95, 2.07):
        room.box((.95, .05, .14), (-.48, 0, z), "teal_deep", bevel=.012)
    for i in range(6):
        room.rod((-.18 - i * .12, 0, .15), (-.18 - i * .12, 0, 2.05), .006, "cream", 4)
    room.place()
    room.box((1.7, .05, 2.6), (13.0, WALL_Y + .9, 1.25), "glow", bevel=0)      # late sun beyond
    # high shelf of things nobody reaches for, and a string of paper flags
    room.box((3.6, .32, .06), (2.35, 2.4, 3.05), "wood_dark", bevel=.012)
    for x in (.75, 2.35, 3.95):
        room.box((.05, .24, .2), (x, 2.44, 2.93), "wood_dark", bevel=.01)
    for i in range(9):
        x, h = .8 + i * .38, rng.uniform(.18, .36)
        r_ = rng.uniform(.08, .13)
        room.lathe([(r_ * .8, 0), (r_, .03), (r_ * .95, h * .7), (r_ * .5, h)], (x, 2.38, 3.08), ("teal", "cream", "orange", "wood", "teal_deep")[i % 5], 12)
    sag = lambda x: 3.62 - .30 * math.sin(math.pi * (x - 5.5) / 6.4)
    room.path([(5.5 + i * .4, 2.2, sag(5.5 + i * .4)) for i in range(17)], .008, "cream", 4)
    for i in range(15):
        x = 5.75 + i * .42
        room.cut([(x - .13, sag(x)), (x + .13, sag(x)), (x, sag(x) - .27)], 2.19, ("orange", "cream", "teal")[i % 3], .012, )
    # coats by the door
    room.box((.55, .05, .1), (12.05, WALL_Y - .1, 1.85), "wood_dark", bevel=.015)
    room.drape(11.85, 12.05, 1.0, 1.82, WALL_Y - .2, "teal_deep", folds=2, depth=.05, gather=-.25)
    room.drape(12.1, 12.28, 1.25, 1.82, WALL_Y - .2, "orange", folds=2, depth=.04, gather=-.25)
    room.done()

    # --- memories ---------------------------------------------------------
    t = P("mem_home_table", (4.0, 1.05, 0))
    tx, ty = 3.95, 1.0
    t.lathe([(.95, .74), (.99, .755), (.99, .79), (.95, .81)], (tx, ty, 0), "wood", 32, scale=(1.05, .72, 1))
    t.lathe([(.4, 0), (.38, .06), (.12, .14), (.09, .4), (.14, .66), (.3, .75)], (tx, ty, 0), "wood_dark", 14)
    t.lathe([(.62, .812), (.62, .822)], (tx, ty, 0), "cream", 28, scale=(1.05, .72, 1))
    chair(t, tx - 1.18, ty + .02, "wood_dark", 6)
    chair(t, tx - .42, ty + .92, "wood_dark", -84); chair(t, tx + .46, ty + .92, "wood_dark", -96)
    chair(t, tx + 1.42, ty - .02, "teal", 156)          # the fourth: a different chair, turned away from the table
    for px, py in ((-.70, -.08), (-.36, .40), (.38, .40)):   # three places laid
        t.lathe([(.09, 0), (.15, .015), (.16, .03), (.09, .02)], (tx + px, ty + py, .815), "teal", 16)
        t.box((.13, .12, .035), (tx + px, ty + py, .855), "wood", rot=(0, 0, rng.uniform(-30, 30)), bevel=.012)
    mug(t, tx - .42, ty - .30, .815, "orange"); mug(t, tx - .62, ty + .2, .815, "cream"); mug(t, tx + .62, ty + .28, .815, "orange")
    t.lathe([(.1, 0), (.14, .08), (.13, .2), (.08, .28), (.1, .33)], (tx - .02, ty - .02, .815), "cream", 14)   # jug of flowers
    for k in range(7):
        a_ = TAU * k / 7
        tip = (tx - .02 + .17 * math.cos(a_), ty - .02 + .1 * math.sin(a_), 1.36 + .07 * math.sin(a_ * 3))
        t.rod((tx - .02, ty - .02, 1.12), tip, .01, "teal_deep", 5)
        t.ball(.06, tip, "orange" if k % 2 else "cream", (1, .8, .9), sub=1)
    # lamp low over the table: the pool of warmth
    t.rod((tx, ty, 2.35), (tx, ty, 4.0), .012, "wood_dark", 5)
    t.lathe([(.06, .32), (.1, .30), (.38, .03), (.40, 0), (.37, .02), (.08, .27)], (tx, ty, 2.1), "teal_deep", 20)
    t.ball(.09, (tx, ty, 2.16), "glow")
    t_ob = t.done()
    f4 = P("part_fourth_plate", (tx + .66, ty - .14, .815), t_ob)
    f4.lathe([(.09, 0), (.15, .015), (.16, .03), (.09, .02)], (tx + .66, ty - .14, .815), "cream", 16)
    f4.done()

    # at the sink, back to us, head bowed, towel over the shoulder
    p = P("mem_home_parent", (7.5, 1.42, 0))
    p.place((7.5, 1.42, 0), (0, 0, 12))
    for dx in (-.1, .1):
        p.rod((dx, 0, .05), (dx, 0, .5), .06, "wood_dark", 9)
        p.box((.13, .27, .09), (dx, .03, .045), "wood_dark", bevel=.03, seg=2)
    p.lathe([(.12, .38), (.30, .38), (.305, .42), (.26, .7), (.195, .98), (.20, 1.05), (.24, 1.28), (.23, 1.38), (.16, 1.46), (.07, 1.49)],
            (0, 0, 0), "parent", 18, scale=(1, .78, 1))
    p.lathe([(.202, .98), (.218, 1.0), (.218, 1.05), (.204, 1.07)], (0, 0, 0), "cream", 18, scale=(1.02, .82, 1))   # apron tie
    for s_ in (-1, 1):
        p.ball(.075, (.075 * s_, -.18, 1.03), "cream", (1.1, .4, .6), rot=(0, 25 * s_, 0))
        p.box((.05, .02, .3), (.05 * s_, -.195, .86), "cream", rot=(-8, 7 * s_, 0), bevel=.008)
    p.rod((0, 0, 1.42), (0, .06, 1.55), .06, "skin", 9)
    p.ball(.15, (.0, .10, 1.645), "skin", (.95, 1, 1.1), sub=3)
    p.ball(.168, (0, .055, 1.675), "wood_dark", (1, .98, 1.05), sub=3)
    p.ball(.09, (0, -.12, 1.74), "wood_dark", sub=2)
    for s_ in (-1, 1):            # elbows out, hands down in the sink
        p.path([(.225 * s_, 0, 1.34), (.36 * s_, .10, 1.10), (.14 * s_, .40, 1.03)], .056, "parent", 9)
        p.ball(.06, (.36 * s_, .10, 1.10), "parent"); p.ball(.05, (.13 * s_, .43, 1.02), "skin")
    p.box((.16, .035, .40), (.17, -.165, 1.24), "cream", rot=(6, 4, 0), bevel=.012)
    p.box((.165, .03, .03), (.182, -.178, 1.10), "orange", rot=(6, 4, 0), bevel=.005); p.box((.165, .03, .03), (.185, -.172, 1.15), "orange", rot=(6, 4, 0), bevel=.005)
    p.box((.17, .22, .05), (.155, -.06, 1.44), "cream", rot=(0, 18, 0), bevel=.02)
    p.done()

    f = P("mem_home_drawings", (11.0, 1.9, 0))
    fx, fy = 11.0, 2.05
    f.box((1.05, .8, 1.98), (fx, fy, 1.05), "cream", bevel=.12, seg=3)
    f.box((.98, .07, .56), (fx, fy - .42, 1.70), "cream", bevel=.05, seg=2)
    f.box((.98, .07, 1.22), (fx, fy - .42, .75), "cream", bevel=.05, seg=2)
    for z, h in ((1.62, .22), (1.05, .34)):
        f.box((.045, .06, h), (fx - .40, fy - .49, z), "wood_dark", bevel=.015)
    f.box((.9, .6, .08), (fx, fy, .04), "wood_dark", bevel=.01)
    yy = fy - .475

    def sheet(cx, cz, w, h, mat, r_):
        f.place((cx, yy, cz), (0, r_, 0))
        f.box((w, .012, h), (0, 0, 0), mat, bevel=0)
        f.cyl(.022, .02, (0, -.005, h / 2 - .03), "orange", 8, rot=(90, 0, 0), bevel=.004)
    sheet(fx + .13, 1.70, .46, .38, "glow", -14)            # house under a sun
    f.cut([(-.15, -.13), (.04, -.13), (.04, .0), (-.15, .0)], -.018, "orange", .008)
    f.cut([(-.18, 0), (.07, 0), (-.055, .1)], -.018, "wood_dark", .008)
    f.cut(ellipse(.14, .08, .045, .045, 10), -.018, "orange", .008)
    f.cut([(-.2, -.16), (.2, -.16), (.2, -.13), (-.2, -.13)], -.018, "teal", .008)
    sheet(fx - .08, 1.10, .42, .48, "wall", 5)             # two people, one much bigger
    for x, h, mat in ((-.08, .26, "parent"), (.09, .15, "teal_deep")):
        f.cut([(x - h * .25, -.17), (x + h * .25, -.17), (x, -.17 + h)], -.018, mat, .008)
        f.cut(ellipse(x, -.17 + h * 1.12, h * .22, h * .22, 10), -.018, "wood_dark", .008)
    sheet(fx + .29, .98, .30, .38, "teal", -7)             # a boat
    f.cut([(-.1, -.05), (.1, -.05), (.06, -.12), (-.06, -.12)], -.018, "wood_dark", .008)
    f.cut([(-.01, -.03), (.09, -.03), (-.01, .12)], -.018, "cream", .008)
    sheet(fx + .10, .56, .44, .30, "orange", 3)            # a cat
    f.cut(ellipse(0, -.03, .12, .07, 12), -.018, "wood_dark", .008)
    f.cut([(.07, .0), (.17, .0), (.17, .13), (.14, .09), (.10, .09), (.07, .13)], -.018, "wood_dark", .008)
    f.place()
    f.lathe([(.12, 0), (.2, .07), (.21, .12), (.18, .1)], (fx - .15, fy, 2.04), "teal", 14)
    for dx, dy in ((-.24, 0), (-.08, -.05), (-.13, .08)):
        f.ball(.075, (fx + dx, fy + dy, 2.19), "orange")
    f.box((.3, .3, .34), (fx + .28, fy + .05, 2.21), "wood", bevel=.02)
    f.done()

    fg = P("set_foreground")
    for z in (.07, .2):   # apple crate at the left edge, cat bowls far right
        for y in (-1.62, -1.22):
            fg.box((.75, .03, .1), (.15, y, z), "wood_dark", bevel=.01)
    for x in (-.2, .5):
        fg.box((.04, .42, .28), (x, -1.42, .14), "wood_dark", bevel=.01)
    for i in range(7):
        fg.ball(.085, (-.08 + .11 * (i % 5), -1.5 + .14 * (i % 2), .25 + .04 * (i % 3)), "orange", sub=2)
    fg.lathe([(.12, 0), (.16, .02), (.14, .08), (.11, .03)], (13.75, -1.4, 0), "teal_deep", 14)
    fg.lathe([(.13, 0), (.17, .02), (.15, .08), (.12, .03)], (13.3, -1.5, 0), "cream", 14)
    fg.done()
