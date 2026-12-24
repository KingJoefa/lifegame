"""Backyard Discovery: late golden light. House on the left, gate and road on the right."""
import math
import random
import props
from kit import Part, cloud, ellipse, flower, hills, tree, tuft, TAU

LENGTH = 16.0
ANCHORS = {"anchor_player_start": 1.0, "anchor_exit": 15.0,
           "anchor_home_garden": 4.0, "anchor_home_fence": 9.0, "anchor_home_treehouse": 13.0}
PALETTE = {
    "grass": "#7FA05F", "leaf": "#5B8157", "leaf_light": "#A9B965", "earth": "#6B4935", "wood": "#B08254",
    "wood_dark": "#5F4433", "cream": "#F5EAD2", "blue": "#87ABCC", "rose": "#CF8E86", "amber": "#EFB94E",
    "glow": ("#FBD3A4", 1.0),
}
CAMERA_X, HERO_X, HERO_H = 11.5, 9.9, 1.7
SUN = {"dir": (.75, .62, -.66), "energy": 4.6, "colour": (1.0, .80, .55)}
FILL = {"energy": 160, "colour": (.85, .88, 1.0)}
WORLD = ("#DDE3F0", .50)
LAMPS = [((13.4, 1.0, 2.6), 14, (1, .75, .4), .15)]
FENCE_Y = 2.3


def picket(p, x, h, mat, w=.17):
    p.cut([(x - w / 2, .06), (x + w / 2, .06), (x + w / 2, h - .1), (x, h), (x - w / 2, h - .1)],
          FENCE_Y + p.rng.uniform(-.01, .01), mat, .04, bevel=.01)


def fence(p, a, b, colours=("cream",)):
    for z in (.38, .88):
        p.box((b - a, .05, .09), ((a + b) / 2, FENCE_Y + .07, z), "cream", bevel=.012)
    n = max(1, round((b - a) / .235))
    for i in range(n):
        picket(p, a + (b - a) * (i + .5) / n, 1.18 + p.rng.uniform(-.03, .03), colours[i % len(colours)])


def build(m, rng):
    P = lambda n, piv=(0, 0, 0), parent=None: Part(n, m, piv, rng, parent)

    sky = P("set_sky")
    sky.cut([(-12, -14), (28, -14), (28, 10), (-12, 10)], 13, "glow", .05)
    sky.cut(ellipse(7.4, 2.75, .8, .8, 36), 12.7, "amber", .05)
    cloud(sky, 1.0, 12, 3.2, 1.0, "cream"); cloud(sky, 7.0, 12.2, 3.45, .8, "cream"); cloud(sky, 17.0, 12, 3.35, .8, "cream")
    hills(sky, -12, 28, 11, 1.75, .45, "blue", 21)
    hills(sky, -12, 28, 9.4, 1.25, .4, "leaf_light", 4)
    hills(sky, -12, 28, 7.2, .75, .22, "leaf", 17)
    # the road out: a card ribbon from the gate, narrowing to a small town on the right
    near, far = [], []
    for i in range(17):
        t_ = i / 16
        x, z, w = 15.0 + 2.1 * t_ + .55 * math.sin(t_ * 5.2), -.1 + 1.02 * t_ ** .8, .62 * (1 - t_) ** 1.5 + .035
        near.append((x - w, z)); far.append((x + w, z))
    sky.cut(near + far[::-1], 6.9, "cream", .03)
    for i, (x, h, w) in enumerate(((16.75, .4, .3), (17.05, .62, .24), (17.32, .36, .34), (17.68, .5, .26), (11.6, .3, .3))):
        sky.box((w, .2, h), (x, 9.2, 1.45 + h / 2), "cream" if i % 2 else "rose", bevel=.01)
        sky.cut([(x - w * .62, 1.45 + h), (x + w * .62, 1.45 + h), (x, 1.45 + h + w * .6)], 9.05, "wood_dark", .25)
        sky.box((.06, .02, .08), (x, 9.08, 1.5 + h * .6), "amber", bevel=0)
    for x, s in ((-1.8, 1.2), (3.6, .8), (6.6, .95), (18.4, 1.0)):
        sky.place((x, 5.4, -.1), scale=s)
        tree(sky, 0, 0, 3.0, "wood_dark", ("leaf", "leaf", "leaf_light"), 1.35, 6)
    sky.place()
    sky.done()

    yard = P("set_yard")

    def slab(z0, z1, mat, seed, inset):
        """Ground as stacked card strata, visible at the front edge."""
        r = random.Random(seed)
        n = 34
        front = [(-.35 + 16.7 * i / n, -1.75 + inset + r.uniform(-.05, .05)) for i in range(n + 1)]
        yard.place((0, 0, z0), (90, 0, 0))          # local XZ outline lies down: z -> -y, thickness -> +z
        yard.cut([(x, -y) for x, y in front + [(16.35, 5.2), (-.35, 5.2)]], 0, mat, z1 - z0)
        yard.place()
    slab(-.10, 0, "grass", 1, 0); slab(-.24, -.10, "earth", 2, .07); slab(-.34, -.24, "wood", 3, 0); slab(-1.5, -.34, "wood_dark", 4, .06)
    for i in range(14):   # stepping stones along the walk
        yard.lathe([(.2, 0), (.24, .008), (.22, .028)], (1.3 + i * 1.0 + rng.uniform(-.1, .1), .02 + rng.uniform(-.07, .07), 0),
                   "cream", 9, rot=(0, 0, rng.uniform(0, 90)), scale=(1.15, .75, 1))
    for i in range(4):     # and out through the gate
        yard.lathe([(.2, 0), (.25, .008), (.22, .03)], (15.0 + .05 * (-1) ** i, .6 + i * .52, 0), "cream", 9, scale=(1.3, .8, 1))
    for _ in range(46):
        x, y = rng.uniform(-.1, 16.1), rng.choice((rng.uniform(.6, 2.1), rng.uniform(-1.3, -.5)))
        tuft(yard, x, y, rng.choice(("leaf", "leaf_light")), rng.uniform(.6, 1.0))
    for _ in range(16):
        yard.ball(.03, (rng.uniform(5.5, 15.8), rng.uniform(.5, 2.0), .05), rng.choice(("cream", "amber")), (1, 1, .7), sub=1)
    fence(yard, .95, 7.9); fence(yard, 11.62, 14.36); fence(yard, 15.62, 16.32)
    # the gate: arch with climbing roses, standing open on the road
    for x in (14.42, 15.58):
        yard.box((.17, .17, 2.05), (x, FENCE_Y, 1.02), "cream", bevel=.025); yard.box((.25, .25, .07), (x, FENCE_Y, 2.05), "cream", bevel=.02)
    yard.cut(ellipse(15, 2.05, .76, .50, 14, 0, math.pi) + ellipse(15, 2.05, .58, .34, 14, math.pi, 0), FENCE_Y - .06, "cream", .12, bevel=.015)
    for i in range(15):
        a_ = math.pi * (i / 14)
        px, pz = 15 + .70 * math.cos(a_), 2.05 + .46 * math.sin(a_)
        yard.blob(rng.uniform(.10, .15), (px, FENCE_Y - .06 + rng.uniform(-.05, .05), pz), "leaf" if i % 3 else "leaf_light", sub=1)
        if i % 2 == 0:
            yard.ball(.062, (px + rng.uniform(-.06, .06), FENCE_Y - .2, pz + rng.uniform(-.03, .07)), "rose", sub=1)
    yard.place((15.5, FENCE_Y - .02, 0), (0, 0, 60))
    for i in range(5):
        x = -.12 - i * .2
        yard.cut([(x - .075, .1), (x + .075, .1), (x + .075, 1.0 + .03 * i), (x, 1.1 + .03 * i), (x - .075, 1.0 + .03 * i)], 0, "cream", .04, bevel=.01)
    for z in (.35, .85):
        yard.box((.98, .05, .08), (-.52, .06, z), "cream", bevel=.012)
    yard.place()
    # house corner on the left: where you came from
    for i in range(16):
        yard.box((1.3, 2.6, .235), (-.10, 1.7, .12 + i * .225), "blue", rot=(5, 0, 0), bevel=.012)
    yard.box((.14, .14, 3.65), (.56, .42, 1.82), "cream", bevel=.02)
    yard.cut([(-1.2, 3.55), (1.05, 3.55), (.72, 3.95), (-1.2, 4.75)], .1, "rose", 3.0, bevel=.03)
    yard.box((.5, .07, .95), (.02, .37, 1.95), "cream", bevel=.02); yard.box((.36, .06, .8), (.02, .34, 1.95), "glow", bevel=.01)
    yard.box((.04, .06, .8), (.02, .31, 1.95), "cream", bevel=0); yard.box((.36, .06, .04), (.02, .31, 1.95), "cream", bevel=0)
    yard.box((.62, .22, .16), (.02, .26, 1.4), "wood_dark", bevel=.02)
    for i in range(4):
        yard.ball(.085, (-.2 + .15 * i, .22, 1.53), "rose" if i % 2 else "leaf_light", sub=1)
    yard.box((.55, .9, .13), (.92, 1.7, .065), "wood", bevel=.02)
    # washing line from the house to a post
    yard.box((.11, .11, 2.35), (7.0, 1.75, 1.17), "wood_dark", bevel=.02); yard.box((.09, .7, .09), (7.0, 1.75, 2.25), "wood_dark", bevel=.02)
    zl = lambda x: 2.42 - .22 * math.sin(math.pi * (x - .6) / 6.4) - .1 * (x - .6) / 6.4
    yard.path([(.6 + .8 * i, 1.75, zl(.6 + .8 * i)) for i in range(9)], .009, "cream", 4)
    yard.drape(1.75, 2.75, 1.42, zl(2.2), 1.75, "cream", folds=4, depth=.05, lean=.12)
    yard.drape(5.35, 6.2, 1.35, zl(5.7), 1.75, "rose", folds=4, depth=.05, lean=.14)
    x, z = 6.55, zl(6.55)
    yard.cut([(x - .2, z), (x + .2, z), (x + .27, z - .3), (x + .17, z - .33), (x + .15, z - .56), (x - .15, z - .56), (x - .17, z - .33), (x - .27, z - .3)],
             1.74, "amber", .025)
    # play left behind: ball and wagon
    yard.ball(.17, (6.35, .85, .17), "rose"); yard.lathe([(.172, -.03), (.176, 0), (.172, .03)], (6.35, .85, .17), "cream", 16, rot=(50, 20, 0))
    yard.done()

    # --- memories ---------------------------------------------------------
    g = P("mem_home_garden", (4.0, 1.1, 0))
    gx, gy = 4.0, 1.12
    for y in (gy - .5, gy + .5):
        g.box((2.5, .08, .3), (gx, y, .15), "wood", wonk=.5, bevel=.02)
    for x in (gx - 1.22, gx + 1.22):
        g.box((.08, 1.06, .3), (x, gy, .15), "wood", bevel=.02); g.box((.12, .12, .42), (x, gy - .5, .2), "wood_dark", bevel=.02)
    g.box((2.4, .96, .22), (gx, gy, .15), "earth", bevel=.05)
    for i in range(3):    # sunflowers taller than a child
        flower(g, gx - .95 + i * .34, gy + .3, 1.62 - abs(i - 1) * .2 + .1 * i, "leaf", "amber", "wood_dark", .20, 10)
    for i in range(4):
        flower(g, gx + .86 + (i % 2) * .2, gy + .25 - .3 * (i // 2), .62 - .16 * (i // 2), "leaf", ("rose", "cream")[i % 2], "amber", .105, 6)
    for i in range(6):
        g.blob(.1, (gx - .95 + i * .22, gy - .25, .32), "leaf_light" if i % 2 else "leaf", (1, 1, .8), sub=1)
    for s in (-1, 1):     # bean poles; the plant itself is a separate part so it can grow
        g.rod((gx + .42 + .30 * s, gy + .02, .2), (gx + .42 + .03 * s, gy + .05, 1.65), .016, "wood_dark", 5)
    g.rod((gx + 1.0, gy - .36, .2), (gx + 1.0, gy - .36, .62), .018, "wood_dark")     # marker with a star
    g.box((.34, .03, .22), (gx + 1.0, gy - .39, .60), "cream", rot=(0, 5, 0), bevel=.012)
    g.cut(props.star(gx + 1.0, .60, .075), gy - .425, "rose", .02)
    g.place((gx + 1.62, gy - .30, 0), (0, 0, 180))     # watering can
    g.lathe([(.15, 0), (.16, .02), (.14, .26), (.12, .27)], (0, 0, 0), "blue", 14)
    g.rod((.12, 0, .08), (.36, 0, .30), .025, "blue", 7); g.cyl(.055, .03, (.35, 0, .28), "blue", 10, rot=(0, 50, 0), r2=.07)
    g.path([(-.13, 0, .06), (-.25, 0, .14), (-.25, 0, .27), (-.12, 0, .33), (.06, 0, .28)], .015, "blue", 6)
    g.place()
    g_ob = g.done()
    be = P("part_beans", (gx + .42, gy, .25), g_ob)      # scale up from the soil while watering
    for s in (-1, 1):
        pts = []
        for i in range(9):
            t_ = i / 8
            pts.append((gx + .42 + s * (.30 - .27 * t_) + .035 * math.cos(i * 1.7), gy + .02 + .03 * math.sin(i * 1.7) - .02, .25 + 1.3 * t_))
        be.path(pts, .012, "leaf", 5)
        for i, (x, y, z) in enumerate(pts[1:]):
            d = .11 * (-1) ** i
            be.cut([(x, z - .02), (x + d * .7, z - .05), (x + d * 1.25, z + .02), (x + d * .6, z + .07)], y - .03, "leaf_light" if i % 2 else "leaf", .012)
            if i % 3 == 1:
                be.rod((x, y - .04, z), (x - d * .4, y - .05, z - .14), .014, "leaf_light", 5)
    be.done()

    f = P("mem_home_fence", (9.0, FENCE_Y, 0))
    # nine to eleven and a half metres: the run you rattle with a stick, painted by a child
    cols = ("rose", "cream", "blue", "cream", "amber", "cream", "leaf_light", "cream")
    fence(f, 7.95, 11.57, cols)
    for x in (7.92, 11.6):
        f.box((.13, .13, 1.32), (x, FENCE_Y, .66), "cream", bevel=.02); f.ball(.085, (x, FENCE_Y, 1.38), "cream")
    f.cut(props.star(8.29, .72, .055), FENCE_Y - .03, "amber", .02); f.cut(ellipse(9.22, .76, .05, .05, 12), FENCE_Y - .03, "amber", .02)
    f.lathe([(.12, 0), (.15, .02), (.16, .2), (.15, .21), (.13, .18)], (8.35, FENCE_Y - .4, 0), "blue", 14)      # paint pot, brush
    f.lathe([(.0, .19), (.13, .185)], (8.35, FENCE_Y - .4, 0), "amber", 14); f.rod((8.4, FENCE_Y - .42, .15), (8.62, FENCE_Y - .45, .42), .014, "wood", 5)
    f_ob = f.done()
    s_ = P("part_stick", (9.05, 1.95, 0), f_ob)
    s_.rod((8.92, 1.9, 0), (9.12, 2.2, .98), .024, "wood_dark", 7, .016); s_.rod((9.07, 2.1, .7), (9.22, 2.08, .84), .012, "wood_dark", 5)
    s_.done()

    t = P("mem_home_treehouse", (13.0, 1.4, 0))
    tx, ty = 13.0, 1.75
    t.lathe([(.62, 0), (.42, .12), (.33, .5), (.29, 1.2), (.30, 1.9), (.24, 2.8), (.14, 3.9)], (tx, ty, 0), "wood_dark", 11)
    for a_ in (.3, 1.7, 2.9, 4.0, 5.3):
        t.rod((tx + .3 * math.cos(a_), ty + .25 * math.sin(a_), .16), (tx + .85 * math.cos(a_), ty + .6 * math.sin(a_), -.02), .12, "wood_dark", 6, .04)
    t.rod((tx, ty, 1.75), (tx + 1.5, ty - .05, 2.75), .15, "wood_dark", 8, .08); t.rod((tx, ty, 1.5), (tx - 1.75, ty - .1, 2.75), .14, "wood_dark", 8, .07)
    # deck: wider than the cabin on both sides, so there is somewhere to stand and look
    dk = 1.86
    for i in range(12):
        t.box((.255, 1.45, .07), (tx - 1.45 + i * .265, ty - .6, dk + rng.uniform(-.008, .008)), "wood", bevel=.015)
    for s in (-1, 1):
        t.rod((tx + .95 * s, ty - 1.1, dk - .04), (tx + .2 * s, ty - .2, 1.05), .045, "wood_dark", 6)
    top = dk + .035
    cx, cy = tx + .52, ty - .62
    fr = cy - .40
    w0 = 1.3
    for i in range(6):   # front boards: doorway on the left, window on the right
        x = cx - w0 / 2 + w0 * (i + .5) / 6
        spans = [(top, 2.95)]
        if i in (0, 1):
            spans = [(2.74, 2.95)]
        elif i in (3, 4):
            spans = [(top, 2.27), (2.64, 2.95)]
        for lo, hi in spans:
            t.box((w0 / 6 - .007, .05, hi - lo), (x, fr, (lo + hi) / 2), "wood", wonk=.8, bevel=.012)
    t.box((w0, .05, 1.05), (cx, cy + .38, 2.42), "wood", bevel=.01)
    for s in (-1, 1):
        t.box((.05, .8, 1.05), (cx + (w0 / 2 - .01) * s, cy, 2.42), "wood", bevel=.01)
    t.box((w0 - .12, .05, .95), (cx, cy + .30, 2.42), "glow", bevel=0)       # lit inside
    t.cut([(cx - w0 / 2, 2.95), (cx + w0 / 2, 2.95), (cx, 3.32)], fr - .02, "wood", .05, bevel=.01)
    ang = math.degrees(math.atan2(.37, w0 / 2))
    for s in (-1, 1):
        for k in range(3):
            t.box((.33, 1.12, .05), (cx + s * (.14 + k * .25), cy - .02, 3.34 - k * .143 + .02), "rose", rot=(0, ang * s, 0), bevel=.012)
    t.box((.54, .04, .05), (cx + .22, fr - .03, 2.65), "cream", bevel=.01); t.box((.54, .08, .05), (cx + .22, fr - .04, 2.26), "cream", bevel=.01)
    t.box((.035, .03, .36), (cx + .22, fr - .02, 2.45), "cream", bevel=0)
    # rope rail round the lookout end, facing the house
    for x, y in ((tx - 1.5, ty - 1.26), (tx - 1.5, ty - .1), (tx - .62, ty - 1.26)):
        t.box((.06, .06, .62), (x, y, top + .31), "wood_dark", bevel=.012)
    for z in (.3, .56):
        t.rod((tx - 1.5, ty - 1.26, top + z), (tx - 1.5, ty - .1, top + z), .014, "cream", 5)
        t.rod((tx - 1.5, ty - 1.26, top + z), (tx - 1.18, ty - 1.26, top + z - .03), .014, "cream", 5)
    # ladder: eight fat rungs from the grass at the anchor to the deck
    lx, y0, y1 = 13.0 - .62 + .35, ty - 2.02, ty - 1.34
    lx = 12.72
    for s in (-1, 1):
        t.rod((lx + .23 * s, y0, 0), (lx + .21 * s, y1 + .06, top + .55), .038, "wood_dark", 7)
    for i in range(8):
        k = (i + .7) / 8
        t.box((.54, .09, .06), (lx, y0 + (y1 - y0) * k * .8, top * k), "cream" if i == 5 else "wood", wonk=2, bevel=.014)
    # flag and swing
    t.rod((cx + .62, cy, 2.95), (cx + .62, cy, 3.95), .018, "cream", 6)
    t.cut([(cx + .63, 3.9), (cx + 1.1, 3.78), (cx + .63, 3.62)], cy, "amber", .02)
    for dx in (-.17, .17):
        t.rod((tx - 1.62 + dx, ty - .15, 2.62), (tx - 1.62 + dx, ty - .15, .52), .013, "cream", 5)
    t.box((.5, .2, .045), (tx - 1.62, ty - .15, .5), "amber", rot=(0, 3, 0), bevel=.012)
    # canopy: big soft masses behind and above, open around the cabin front
    for dx, dy, z, r_, mat in ((-1.45, .45, 3.35, .78, "leaf"), (-.75, .5, 3.95, .85, "leaf_light"), (.25, .6, 4.3, .95, "leaf"),
                               (1.25, .45, 3.95, .85, "leaf_light"), (1.75, .35, 3.3, .62, "leaf"), (-.15, .85, 3.35, .9, "leaf"),
                               (-2.0, .1, 2.95, .45, "leaf_light"), (2.1, .2, 3.0, .38, "leaf_light"), (1.1, .9, 3.1, .7, "leaf")):
        t.blob(r_, (tx + dx, ty + dy, z), mat, (1.1, .75, .85), rough=.09, sub=3 if r_ > .6 else 2)
    t.done()

    fg = P("set_foreground")
    for i in range(16):
        x = rng.choice((rng.uniform(-.2, .7), rng.uniform(15.6, 16.2), rng.uniform(5.2, 7.6), rng.uniform(10.3, 11.8)))
        tuft(fg, x, -1.5 + rng.uniform(-.1, .1), "leaf", rng.uniform(1.0, 1.5) if x < 1 or x > 15 else .9)
    for i, x in enumerate((-.1, .22, 15.85, 16.12)):
        flower(fg, x, -1.45, .42 + .1 * (i % 2), "leaf", ("rose", "cream")[i % 2], "amber", .10, 7)
    fg.lathe([(.1, 0), (.14, .05), (.11, .12), (0, .15)], (6.0, -1.4, 0), "cream", 8, scale=(1.5, 1, 1))
    fg.lathe([(.1, 0), (.12, .05), (.08, .1), (0, .12)], (11.2, -1.45, 0), "cream", 8, scale=(1.4, 1, 1))
    fg.done()
