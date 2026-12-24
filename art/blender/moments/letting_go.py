"""Letting Go: the emptied front room on moving day. Nine places on one long shelf, then the front door."""
import math
import props
from kit import Part, boards, cloud, hills, tree

LENGTH = 16.0
SHELF_Y, SHELF_Z = 1.75, .95
PACK = {mid: 2.5 + 1.3 * n for n, mid in enumerate(props.PROPS)}
ANCHORS = {"anchor_player_start": 1.0, "anchor_door": 15.0,
           **{f"anchor_pack_{mid}": (x, SHELF_Y, SHELF_Z) for mid, x in PACK.items()}}      # on the shelf: parent props here
PALETTE = {
    "wall": "#DBC8A6", "wall_b": "#D3BE99", "pale": "#EADCC2", "wood": "#A8784F", "wood_dark": "#5F4636", "cream": "#F6EEDC",
    "card": "#C69C6B", "sage": "#8FA583", "blue": "#9DB8CC", "rose": "#C98676", "glow": ("#FDF0D8", 1.0),
}
CAMERA_X, HERO_X, HERO_H = 9.6, 7.05, 1.7
SUN = {"dir": (-.62, -1.0, -.95), "energy": 5.5, "colour": (1.0, .92, .78)}
FILL = {"energy": 700, "colour": (1.0, .95, .88)}
WORLD = ("#F1ECE4", .55)
LAMPS = [((15.0, 1.8, 1.4), 60, (1, .93, .8), .4)]
WALL_Y = 2.4


def carton(p, x, y, z, w, d, h, rot=0):
    p.place((x, y, z), (0, 0, rot))
    p.box((w, d, h), (0, 0, h / 2), "card", bevel=.012)
    p.box((w + .004, .07, h * .3), (0, 0, h - h * .15 + .003), "cream", bevel=0)
    p.box((.07, d + .006, h * .3), (0, 0, h - h * .15 + .002), "cream", bevel=0) if w < .4 else None
    p.place()


def build(m, rng):
    P = lambda n, piv=(0, 0, 0): Part(n, m, piv, rng)
    sky = P("set_sky")
    sky.cut([(-12, -14), (28, -14), (28, 10), (-12, 10)], 11, "glow", .05)
    hills(sky, -12, 28, 8.6, 1.2, .4, "blue", 9); hills(sky, -12, 28, 7.2, .7, .35, "sage", 2)
    for x, s in ((4.6, .8), (9.3, .7), (17.4, 1.1)):
        sky.place((x, 5.6, -.1), scale=s); tree(sky, 0, 0, 2.7, "wood_dark", ("sage",), 1.1)
    sky.place()
    sky.done()

    room = P("set_room")
    for i in range(9):
        y = -1.55 + i * .5
        cuts = sorted([-.3 + rng.uniform(-.03, .03), 16.3 + rng.uniform(-.03, .03), rng.uniform(2, 5), rng.uniform(6, 10), rng.uniform(11, 14.5)])
        for a, b in zip(cuts, cuts[1:]):
            room.box((b - a - .012, .488, .10), ((a + b) / 2, y, -.05 - rng.uniform(0, .004)), "wood", bevel=.012)
    room.box((16.7, 4.6, .16), (8, .45, -.20), "wood_dark", bevel=.02); room.box((16.9, 4.8, 1.2), (8, .45, -.90), "wall_b", bevel=.04)
    wins = ((4.55, 5.95), (9.75, 11.15))
    boards(room, 0, 16, .62, lambda x: 3.75, WALL_Y, ("wall", "wall_b"),
           holes=[(a, b, 1.55, 3.0) for a, b in wins] + [(14.45, 15.55, 0, 2.3)], jitter=0)
    for a, b in ((0, 14.3), (15.7, 16)):
        room.box((b - a, .07, .2), ((a + b) / 2, WALL_Y - .05, .1), "cream", bevel=.02)
    room.box((16.6, .6, .15), (8, WALL_Y - .1, 3.82), "wood_dark", bevel=.03)
    for x in (0, 16):
        room.box((.16, .34, 3.75), (x, WALL_Y - .08, 1.875), "wood_dark", bevel=.03)
    for a, b in wins:     # bare windows: the rails are still there
        c = (a + b) / 2
        for x in (a, b):
            room.box((.12, .2, 1.6), (x, WALL_Y - .05, 2.28), "cream", bevel=.02)
        room.box((b - a + .2, .22, .13), (c, WALL_Y - .05, 3.05), "cream", bevel=.02); room.box((b - a + .3, .32, .09), (c, WALL_Y - .08, 1.52), "cream", bevel=.02)
        room.box((.06, .06, 1.45), (c, WALL_Y + .03, 2.28), "cream", bevel=.01); room.box((b - a, .06, .05), (c, WALL_Y + .03, 2.4), "cream", bevel=.01)
        room.rod((a - .35, WALL_Y - .22, 3.3), (b + .35, WALL_Y - .22, 3.3), .022, "wood_dark", 7)
    # unfaded patches where pictures hung, each with its nail
    for x, z, w, h in ((1.0, 2.25, .55, .75), (2.45, 2.35, .8, .6), (3.55, 2.05, .42, .52), (7.0, 2.4, .62, .82), (8.0, 2.15, .8, .55), (8.75, 2.75, .36, .36), (12.1, 2.3, .55, .7), (13.1, 2.4, .7, .55)):
        room.box((w, .02, h), (x, WALL_Y + .006, z), "pale", bevel=0); room.cyl(.014, .05, (x, WALL_Y - .04, z + h / 2 - .06), "wood_dark", 6, rot=(90, 0, 0), bevel=.003)
    # the long shelf: one place each, with a pale footprint that stays when the thing is packed
    room.box((11.75, .52, .07), (7.7, SHELF_Y, SHELF_Z - .035), "wood_dark", bevel=.015)
    room.box((11.6, .05, .14), (7.7, SHELF_Y - .18, SHELF_Z - .13), "wood_dark", bevel=.01)
    for i in range(10):
        x = 2.0 + i * 11.4 / 9
        room.box((.07, .42, .07), (x, SHELF_Y + .05, SHELF_Z - .22), "wood_dark", bevel=.01); room.box((.07, .07, SHELF_Z - .07), (x, SHELF_Y - .16, (SHELF_Z - .07) / 2), "wood_dark", bevel=.01)
        room.box((.07, .07, SHELF_Z - .07), (x, SHELF_Y + .2, (SHELF_Z - .07) / 2), "wood_dark", bevel=.01)
    for x in PACK.values():
        room.box((.70, .36, .006), (x, SHELF_Y - .02, SHELF_Z + .002), "pale", bevel=0)
    # packed life under the shelf
    for a in ((2.75, .62, .4, .42, 3), (3.9, .5, .4, .34, -6), (6.35, .7, .42, .44, 2), (9.1, .55, .4, .5, -3), (10.3, .62, .4, .36, 5), (12.75, .6, .42, .4, -4)):
        carton(room, a[0], SHELF_Y + .02, 0, a[1], a[2], a[3], a[4])
    carton(room, 3.88, SHELF_Y + .02, .345, .4, .34, .24, 9)
    room.cyl(.14, 1.5, (7.15, SHELF_Y + .02, .14), "rose", 14, rot=(0, 90, 0)); room.cyl(.1, 1.52, (7.14, SHELF_Y + .02, .14), "cream", 14, rot=(0, 90, 0))   # rolled carpet
    room.rod((8.0, WALL_Y - .5, 3.75), (8.0, WALL_Y - .5, 3.2), .01, "wood_dark", 5); room.ball(.07, (8.0, WALL_Y - .5, 3.13), "glow", (1, 1, 1.2))
    # front door, wide open
    for x in (14.4, 15.6):
        room.box((.14, .2, 2.4), (x, WALL_Y - .06, 1.2), "cream", bevel=.02)
    room.box((1.5, .22, .16), (15, WALL_Y - .06, 2.4), "cream", bevel=.02); room.box((1.3, .5, .05), (15, WALL_Y - .15, .02), "card", bevel=.01)
    room.box((1.8, .05, 2.7), (15.0, WALL_Y + .9, 1.3), "glow", bevel=0)
    room.place((15.55, WALL_Y - .1, 0), (0, 0, 62))
    room.box((1.04, .06, 2.25), (-.52, 0, 1.15), "blue", bevel=.015)
    for z, h in ((.6, .8), (1.65, .9)):
        room.box((.68, .09, h), (-.52, 0, z), "blue", bevel=.03)
    room.ball(.045, (-.94, -.08, 1.1), "card")
    room.place()
    room.done()
    fg = P("set_foreground")
    carton(fg, .1, -1.3, 0, .55, .4, .32, 7); carton(fg, 16.0, -1.35, 0, .5, .4, .26, -9)
    fg.done()


def dress(props_module):
    """Review render only: seven things still on the shelf, two in the box."""
    spots = {mid: (x, SHELF_Y - .02, SHELF_Z + .005) for mid, x in PACK.items()}
    del spots["home_table"], spots["home_garden"]
    props_module.build(spots)
    from kit import materials
    mats = materials("carried", props_module.PALETTE)
    b = Part("box", mats)
    at = (HERO_X + .33, -.20, .82)
    b.place(at, (0, 0, -28)); props_module.open_box(b)
    b.place((at[0] - .13, at[1] + .07, at[2] + .12), (0, 0, -28)); props_module.plate(b)
    b.place((at[0] + .15, at[1] - .08, at[2] + .12), (0, 0, -28)); props_module.jar(b)
    b.done()
