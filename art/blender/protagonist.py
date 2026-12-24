"""Faceless child, about 1.2 m, built like a jointed wooden puppet.

Faces +X. Limbs are separate child objects pivoted at the joint, so code can
swing them without a skeleton. The red coat is reserved for this character.
"""
from kit import Part, materials

PALETTE = {"coat": "#C5432F", "scarf": "#F3E3C2", "skin": "#E2B08E", "hair": "#4A3029", "trousers": "#3B4A5C"}


def build():
    m = materials("hero", PALETTE)
    body = Part("protagonist", m)
    # A-line coat, wooden toggles, scarf with a tail blowing to the past
    body.lathe([(.05, .36), (.215, .36), (.225, .40), (.19, .58), (.145, .76), (.10, .82), (.05, .83)],
               (0, 0, 0), "coat", 16, scale=(.92, 1, 1))
    for z in (.5, .6, .7):
        body.cyl(.017, .03, (.205 - (z - .4) * .2, -.0, z), "scarf", 7, rot=(0, 90, 0))
    body.lathe([(.07, .775), (.128, .79), (.145, .82), (.128, .855), (.07, .865)], (0, 0, 0), "scarf", 14)
    body.box((.07, .035, .3), (-.165, -.07, .70), "scarf", rot=(0, 24, 0), bevel=.012)
    body.box((.10, .20, .20), (-.215, .02, .60), "trousers", rot=(0, 6, 0), bevel=.035, seg=2)  # satchel
    root = body.done()

    head = Part("head", m, (0, 0, .84), parent=root)
    head.ball(.178, (.012, 0, 1.005), "skin", (1, .96, 1.02), sub=3)
    # hair: a cap set back from the face, plus fringe and a tuft
    head.ball(.192, (-.028, 0, 1.032), "hair", (.99, 1.0, .93), sub=3)
    head.ball(.075, (.085, -.075, 1.145), "hair", (1.3, 1.1, .6), rot=(0, 28, 0))
    head.ball(.075, (.09, .06, 1.14), "hair", (1.3, 1.1, .6), rot=(0, 28, 0))
    head.ball(.045, (-.08, 0, 1.215), "hair", (.8, .8, 1.1), rot=(0, -35, 0))
    head.ball(.035, (0, -.18, 1.0), "skin", (1, .6, 1.2))
    head.ball(.035, (0, .18, 1.0), "skin", (1, .6, 1.2))
    head.done()

    for side, s in (("L", 1), ("R", -1)):
        arm = Part(f"arm_{side}", m, (0, .155 * s, .75), parent=root)
        arm.rod((0, .155 * s, .75), (.025, .215 * s, .49), .052, "coat", 9, .06)
        arm.ball(.055, (0, .155 * s, .75), "coat", sub=2)
        arm.ball(.045, (.03, .222 * s, .455), "skin", sub=2)
        arm.done()
        leg = Part(f"leg_{side}", m, (0, .08 * s, .40), parent=root)
        leg.rod((0, .08 * s, .42), (0, .08 * s, .1), .062, "trousers", 9, .052)
        leg.lathe([(.045, .07), (.062, .08), (.066, .13), (.05, .15)], (0, .08 * s, 0), "hair", 10)
        leg.box((.19, .1, .085), (.03, .08 * s, .0435), "hair", bevel=.03, seg=2)
        leg.done()
    return root
