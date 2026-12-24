"""The nine packable objects. Each function draws around the current Part frame,
standing on z = 0, using material names shared by every palette that shows them.
"""
import math
from kit import Part, ellipse, materials, TAU

PALETTE = {"wood": "#A8724A", "wood_dark": "#5F4030", "cream": "#F6E8CE", "blue": "#87ABCC", "blue_deep": "#46698A",
           "rose": "#C98676", "amber": "#EDB84E", "sage": "#7F9C72"}


def star(cx, cz, r, n=5):
    return [(cx + (r if k % 2 == 0 else r * .45) * math.cos(TAU * k / (2 * n) + TAU / 4),
             cz + (r if k % 2 == 0 else r * .45) * math.sin(TAU * k / (2 * n) + TAU / 4)) for k in range(2 * n)]


def blanket(p):
    cols = ("blue", "cream", "blue_deep", "rose")
    for k in range(3):          # folded in three, patchwork showing on the folds
        for i in range(4):
            p.box((.17, .44, .095), (-.255 + i * .17, .01 * k, .05 + k * .088), cols[(i + k) % 4], bevel=.035, seg=2)


def curtain(p):
    p.box((.5, .3, .10), (0, 0, .05), "cream", bevel=.045, seg=2)
    p.box((.46, .27, .09), (.01, 0, .14), "cream", rot=(0, 2, 0), bevel=.04, seg=2)
    p.rod((-.36, -.02, .215), (.36, -.02, .215), .018, "wood_dark", 7)
    for i in range(6):          # rings still on the rod
        p.lathe([(.034, -.006), (.045, 0), (.034, .006), (.027, 0), (.034, -.006)], (-.26 + i * .1, -.02, .215), "amber", 10, rot=(0, 90, 0))


def bus(p):
    """Three wheels: the front near one is missing, so it leans and always curves left."""
    x = p.xf.copy()
    from mathutils import Matrix
    p.xf = x @ Matrix.Rotation(math.radians(3), 4, "Y")
    p.box((.46, .2, .14), (0, 0, .125), "amber", bevel=.03, seg=2)
    p.box((.40, .185, .12), (-.02, 0, .245), "cream", bevel=.03, seg=2)
    p.box((.43, .2, .04), (-.02, 0, .315), "amber", bevel=.018, seg=2)
    for i in range(4):
        p.box((.075, .2, .07), (-.155 + i * .09, 0, .25), "blue_deep", bevel=.008)
    p.box((.47, .206, .02), (0, 0, .15), "rose", bevel=.005)
    p.cyl(.02, .02, (.225, -.06, .12), "cream", 8, rot=(0, 90, 0)); p.cyl(.02, .02, (.225, .06, .12), "cream", 8, rot=(0, 90, 0))
    p.xf = x
    for wx, wy in ((-.14, -.1), (-.14, .1), (.14, .1)):
        p.cyl(.052, .03, (wx, wy + .015, .052), "wood_dark", 12, rot=(90, 0, 0), bevel=.006)
        p.cyl(.022, .036, (wx, wy + .018, .052), "cream", 8, rot=(90, 0, 0), bevel=.004)


def plate(p, standing=True):
    prof = [(.0, 0), (.09, 0), (.17, .022), (.175, .03), (.10, .014), (0, .012)]
    if standing:                # on its edge in a little wire rest, so it reads as a plate from the side
        p.lathe(prof, (0, .02, .18), "cream", 24, rot=(78, 0, 0))
        p.lathe([(.128, .012), (.146, .017), (.146, .032), (.128, .027), (.128, .012)], (0, .015, .18), "blue_deep", 24, rot=(78, 0, 0))
        for s in (-1, 1):
            p.rod((.08 * s, -.09, .012), (.08 * s, .10, .012), .010, "wood_dark"); p.rod((.08 * s, .08, .012), (.08 * s, .09, .15), .010, "wood_dark")
            p.rod((.08 * s, -.085, .012), (.08 * s, -.095, .05), .010, "wood_dark")
    else:
        p.lathe(prof, (0, 0, 0), "cream", 24); p.lathe([(.128, .012), (.146, .017), (.146, .032), (.128, .027), (.128, .012)], (0, 0, 0), "blue_deep", 24)


def towel(p):
    for k in range(3):
        p.box((.36, .24, .045), (0, 0, .024 + k * .042), "cream", rot=(0, 0, 2 * k - 2), bevel=.018, seg=2)
    for x, w in ((-.115, .05), (-.05, .02), (.115, .05)):
        p.box((w, .247, .048), (x, 0, .108), "rose", rot=(0, 0, 2), bevel=.016)
    p.box((.2, .03, .10), (.02, -.115, .07), "cream", rot=(4, 0, 0), bevel=.01)     # a corner hanging loose
    p.box((.2, .032, .02), (.02, -.117, .045), "rose", rot=(4, 0, 0), bevel=.005)


def drawing(p, h=.34):
    """House under a sun, propped up by its own curl. Front is -Y."""
    from mathutils import Matrix
    x = p.xf.copy()
    p.xf = x @ Matrix.Rotation(math.radians(-8), 4, "X")
    p.box((.44, .012, h), (0, 0, h / 2 + .002), "cream", bevel=0)
    p.cut([(-.14, .07), (.05, .07), (.05, .19), (-.14, .19)], -.016, "rose", .01)
    p.cut([(-.17, .19), (.08, .19), (-.045, .28)], -.016, "wood_dark", .01)
    p.cut([(-.07, .07), (-.02, .07), (-.02, .14), (-.07, .14)], -.022, "amber", .008)
    p.cut(ellipse(.14, .26, .04, .04, 12), -.016, "amber", .01)
    p.cut([(-.21, .035), (.21, .035), (.21, .07), (-.21, .07)], -.016, "sage", .01)
    p.cut(ellipse(.13, .13, .035, .05, 10), -.016, "sage", .01); p.cut([(.12, .06), (.14, .06), (.14, .1), (.12, .1)], -.016, "wood_dark", .01)
    p.xf = x


def jar(p, sprout=False):
    p.lathe([(.075, 0), (.092, .012), (.095, .10)], (0, 0, 0), "sage", 14)      # the beans fill the lower half
    r = p.rng
    for i in range(26):
        a = TAU * i / 13
        p.ball(.019, (.088 * math.cos(a), .088 * math.sin(a), .03 + .045 * (i // 13) + r.uniform(-.006, .006)),
               ("sage", "cream", "rose")[i % 3], (1, 1, .7), sub=1)
    p.lathe([(.097, .105), (.097, .165), (.075, .19), (.075, .2)], (0, 0, 0), "blue", 14)
    p.cyl(.083, .035, (0, 0, .198), "amber", 14)
    p.box((.09, .012, .06), (0, -.098, .135), "cream", bevel=.004)


def stick(p):
    pts = [(-.44, 0, .028), (-.16, .012, .05), (.14, -.008, .034), (.44, .006, .06)]
    for (a, b), r in zip(zip(pts, pts[1:]), (.034, .031, .027)):
        p.rod(a, b, r, "wood_dark", 7, r - .003); p.ball(r, b, "wood_dark", sub=1)
    p.rod(pts[2], (.24, -.05, .12), .012, "wood_dark", 5, .008)
    p.cut([(.24, .115), (.29, .13), (.31, .175), (.26, .16)], -.052, "sage", .01)
    p.rod((-.445, 0, .028), (-.40, .002, .031), .036, "cream", 7)           # whittled end
    p.rod((-.30, .006, .038), (-.24, .009, .043), .036, "rose", 7); p.rod((-.20, .010, .046), (-.17, .011, .049), .036, "blue", 7)     # paint from the fence


def rung(p):
    p.box((.66, .11, .08), (0, 0, .04), "wood", bevel=.018)
    p.box((.16, .112, .014), (0, 0, .076), "cream", bevel=.004)              # worn pale where feet went
    for s in (-1, 1):
        for k in range(3):
            p.lathe([(.05, -.016), (.064, -.016), (.074, 0), (.064, .016), (.05, .016), (.05, -.016)], ((.20 + k * .03) * s, 0, .04), "cream", 10, rot=(0, 90, 0), scale=(.72, 1, 1))
        p.path([(.234 * s, -.06, .03), (.27 * s, -.12, .014), (.38 * s, -.135, .014)], .014, "cream", 5)


def open_box(p):
    """The box the player carries. Three spaces, never bigger."""
    w, d, h = .50, .32, .26
    p.box((w, d, .02), (0, 0, .01), "wood", bevel=0)
    for s in (-1, 1):
        p.box((w, .018, h), (0, d / 2 * s, h / 2), "wood", bevel=.004); p.box((.018, d, h), (w / 2 * s, 0, h / 2), "wood", bevel=.004)
        p.box((w * .96, .012, .15), (0, (d / 2 + .055) * s, h + .035), "wood", rot=(-55 * s, 0, 0), bevel=.003)
        p.box((.012, d * .9, .15), ((w / 2 + .055) * s, 0, h + .035), "wood", rot=(0, 55 * s, 0), bevel=.003)
        p.box((.012, d - .03, .2), (w / 6 * s, 0, .11), "wood_dark", bevel=.003)          # dividers make three spaces
    p.box((.09, .004, h), (0, -d / 2 - .010, h / 2), "cream", bevel=0)


def dust_sheet(p):
    """A memory that was never found: a shape under cloth."""
    p.lathe([(.27, 0), (.24, .03), (.20, .16), (.15, .30), (.08, .37), (0, .385)], (0, 0, 0), "cream", 9, scale=(1.15, .75, 1))
    p.lathe([(.12, 0), (.11, .12), (.06, .2), (0, .215)], (.17, -.04, 0), "cream", 8)


EXTRAS = {"box_open": open_box, "dust_sheet": dust_sheet}
PROPS = {"home_bed": blanket, "home_window": curtain, "home_toybox": bus, "home_table": plate, "home_parent": towel,
         "home_drawings": drawing, "home_garden": jar, "home_fence": stick, "home_treehouse": rung}


# Slightly larger than life, so each reads at a glance from the game camera
SHELF_SCALE = {"home_garden": 1.45, "home_parent": 1.3, "home_toybox": 1.2, "home_drawings": 1.2}


def build(spots=None):
    """One object per prop, origin at its base. spots: id -> (x, y, z)."""
    mats = materials("prop", PALETTE)
    out = {}
    if spots is None:           # exported file also carries the player's box and the unfound shape
        for i, (name, fn) in enumerate(EXTRAS.items()):
            p = Part(name, mats)
            fn(p)
            p.done().location = (9.0 + i, 0, 0)
    for i, (mid, fn) in enumerate(PROPS.items()):
        loc = (spots or {}).get(mid, (i * 1.0, 0, 0) if spots is None else None)
        if loc is None:
            continue
        p = Part(f"prop_{mid}", mats)
        p.place(scale=SHELF_SCALE.get(mid, 1.1))
        fn(p)
        ob = p.done()
        ob.location = loc
        out[mid] = ob
    return out
