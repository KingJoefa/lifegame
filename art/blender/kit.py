"""Small modelling kit for the Life Journey dioramas.

Blender axes: +X right (future), +Z up, camera at -Y. 1 unit = 1 m.
Every visible object is a Part: many primitives joined into one mesh with a
known pivot, so Unity sees few objects and can move or hide each one.
"""
import math
import random

import bmesh
import bpy
from mathutils import Euler, Matrix, Vector

TAU = math.tau


def reset(seed):
    """Empty the file and return a seeded random generator."""
    bpy.ops.wm.read_factory_settings(use_empty=True)
    return random.Random(seed)


def srgb(hex_code):
    """'#RRGGBB' to linear RGBA."""
    h = hex_code.lstrip("#")
    c = [int(h[i:i + 2], 16) / 255 for i in (0, 2, 4)]
    return [x / 12.92 if x <= 0.04045 else ((x + 0.055) / 1.055) ** 2.4 for x in c] + [1.0]


def materials(prefix, palette):
    """palette: name -> '#hex' or ('#hex', emission_strength). Returns name -> material."""
    out = {}
    for name, spec in palette.items():
        colour, glow = spec if isinstance(spec, tuple) else (spec, 0.0)
        m = bpy.data.materials.new(f"{prefix}_{name}")
        m.use_nodes = True
        b = m.node_tree.nodes["Principled BSDF"]
        b.inputs["Base Color"].default_value = srgb(colour)
        b.inputs["Roughness"].default_value = 0.85
        b.inputs["Specular IOR Level"].default_value = 0.2
        if glow:
            b.inputs["Emission Color"].default_value = srgb(colour)
            b.inputs["Emission Strength"].default_value = glow
        out[name] = m
    return out


class Part:
    """One exported mesh object, built from primitives given in world space."""

    def __init__(self, name, mats, pivot=(0, 0, 0), rng=None, parent=None):
        self.name, self.mats, self.pivot = name, mats, Vector(pivot)
        self.keys = list(mats)
        self.used = []
        self.bm = bmesh.new()
        self.rng = rng or random.Random(name)
        self.parent = parent
        self.xf = Matrix.Identity(4)   # extra transform applied to following primitives

    # -- plumbing ---------------------------------------------------------
    def place(self, loc=(0, 0, 0), rot=(0, 0, 0), scale=1.0):
        """Following primitives are built in a local frame. place() resets it."""
        self.xf = (Matrix.Translation(loc) @ Euler([math.radians(a) for a in rot]).to_matrix().to_4x4()
                   @ Matrix.Scale(scale, 4))
        return self

    def _add(self, bm, mat, smooth=True):
        if mat not in self.used:
            self.used.append(mat)
        idx = self.used.index(mat)
        bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
        for f in bm.faces:
            f.material_index, f.smooth = idx, smooth
        bm.transform(self.xf)
        tmp = bpy.data.meshes.new("tmp")
        bm.to_mesh(tmp)
        bm.free()
        self.bm.from_mesh(tmp)
        bpy.data.meshes.remove(tmp)

    # -- primitives -------------------------------------------------------
    def box(self, size, loc, mat, rot=(0, 0, 0), bevel=0.02, seg=1, wonk=0.0, taper=1.0):
        """Bevelled box centred at loc. wonk = random degrees of handmade misalignment."""
        bm = bmesh.new()
        bmesh.ops.create_cube(bm, size=1)
        for v in bm.verts:
            k = taper if v.co.z > 0 else 1.0
            v.co = Vector((v.co.x * size[0] * k, v.co.y * size[1] * k, v.co.z * size[2]))
        if bevel:
            b = min(bevel, min(size) * 0.45)
            bmesh.ops.bevel(bm, geom=bm.edges[:], offset=b, segments=seg, profile=0.5, affect="EDGES")
        r = [math.radians(a + (self.rng.uniform(-wonk, wonk) if wonk else 0)) for a in rot]
        bm.transform(Matrix.Translation(loc) @ Euler(r).to_matrix().to_4x4())
        self._add(bm, mat)

    def lathe(self, profile, loc, mat, seg=14, rot=(0, 0, 0), scale=(1, 1, 1)):
        """Revolve [(radius, z), ...] around Z. Open ends are capped; repeat the first point for a hoop."""
        bm = bmesh.new()
        rings = []
        for r, z in profile:
            if r < 1e-5:
                rings.append([bm.verts.new((0, 0, z))])
            else:
                rings.append([bm.verts.new((r * math.cos(TAU * i / seg), r * math.sin(TAU * i / seg), z))
                              for i in range(seg)])
        for a, b in zip(rings, rings[1:]):
            for i in range(seg):
                j = (i + 1) % seg
                quad = [a[i % len(a)], a[j % len(a)], b[j % len(b)], b[i % len(b)]]
                quad = list(dict.fromkeys(quad))
                if len(quad) > 2:
                    bm.faces.new(quad)
        closed = profile[0] == profile[-1]          # a hoop: no end caps
        for ring in () if closed else (rings[0], rings[-1]):
            if len(ring) > 2:
                bm.faces.new(ring)
        bm.transform(Matrix.Translation(loc) @ Euler([math.radians(a) for a in rot]).to_matrix().to_4x4()
                     @ Matrix.Diagonal((*scale, 1)))
        self._add(bm, mat)

    def cyl(self, r, h, loc, mat, seg=12, rot=(0, 0, 0), r2=None, bevel=0.01):
        """Cylinder standing on loc."""
        r2 = r if r2 is None else r2
        b = min(bevel, r * 0.4, h * 0.4)
        self.lathe([(r - b, 0), (r, b), (r2, h - b), (max(r2 - b, 0.001), h)], loc, mat, seg, rot)

    def rod(self, a, b, r, mat, seg=6, r2=None):
        """Straight rod between two points."""
        a, b = Vector(a), Vector(b)
        d = b - a
        r2 = r if r2 is None else r2
        bm = bmesh.new()
        bmesh.ops.create_cone(bm, cap_ends=True, segments=seg, radius1=r, radius2=r2, depth=d.length)
        bm.transform(Matrix.Translation((a + b) / 2) @ d.to_track_quat("Z", "Y").to_matrix().to_4x4())
        self._add(bm, mat)

    def path(self, pts, r, mat, seg=6):
        for a, b in zip(pts, pts[1:]):
            self.rod(a, b, r, mat, seg)

    def ball(self, r, loc, mat, scale=(1, 1, 1), sub=2, rot=(0, 0, 0)):
        bm = bmesh.new()
        bmesh.ops.create_icosphere(bm, subdivisions=sub, radius=r)
        bm.transform(Matrix.Translation(loc) @ Euler([math.radians(a) for a in rot]).to_matrix().to_4x4()
                     @ Matrix.Diagonal((*scale, 1)))
        self._add(bm, mat)

    def blob(self, r, loc, mat, scale=(1, 1, 1), rough=0.13, sub=2):
        """Faceted foliage lump, like carved balsa or folded paper."""
        bm = bmesh.new()
        bmesh.ops.create_icosphere(bm, subdivisions=sub, radius=r)
        for v in bm.verts:
            v.co *= 1 + self.rng.uniform(-rough, rough)
        bm.transform(Matrix.Translation(loc) @ Matrix.Rotation(self.rng.uniform(0, TAU), 4, "Z")
                     @ Matrix.Diagonal((*scale, 1)))
        self._add(bm, mat, smooth=False)

    def cut(self, pts, y, mat, thick=0.05, bevel=0.0, rot=(0, 0, 0), loc=(0, 0, 0)):
        """Card cut-out: an XZ outline (facing the camera) extruded along +Y from y."""
        bm = bmesh.new()
        f = bm.faces.new([bm.verts.new((x, 0, z)) for x, z in pts])
        ret = bmesh.ops.extrude_face_region(bm, geom=[f])
        for v in ret["geom"]:
            if isinstance(v, bmesh.types.BMVert):
                v.co.y += thick
        if bevel:
            front = [e for e in bm.edges if all(abs(v.co.y) < 1e-6 for v in e.verts)]
            bmesh.ops.bevel(bm, geom=front, offset=bevel, segments=1, affect="EDGES")
        bm.transform(Matrix.Translation((loc[0], loc[1] + y, loc[2]))
                     @ Euler([math.radians(a) for a in rot]).to_matrix().to_4x4())
        self._add(bm, mat)

    def drape(self, x0, x1, z0, z1, y, mat, folds=5, depth=0.06, gather=0.0, steps=6, lean=0.0):
        """Hanging cloth in soft vertical folds. gather pinches the bottom, lean shifts it in X."""
        bm = bmesh.new()
        nx = folds * 4
        thick = 0.02
        grid = []
        for k in range(steps + 1):
            t = k / steps                      # 0 top, 1 bottom
            w = 1 - gather * math.sin(t * math.pi * 0.5)
            row = []
            for i in range(nx + 1):
                u = i / nx
                x = x0 + (x1 - x0) * (0.5 + (u - 0.5) * w) + lean * t * t
                yy = y + depth * (0.5 + 0.5 * t) * math.sin(u * folds * TAU)
                row.append(bm.verts.new((x, yy, z1 + (z0 - z1) * t)))
            grid.append(row)
        for a, b in zip(grid, grid[1:]):
            for i in range(nx):
                bm.faces.new((a[i], a[i + 1], b[i + 1], b[i]))
        bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
        bmesh.ops.solidify(bm, geom=bm.faces[:], thickness=thick)
        self._add(bm, mat)

    # -- finish -----------------------------------------------------------
    def done(self):
        bm = self.bm
        bmesh.ops.triangulate(bm, faces=[f for f in bm.faces if len(f.verts) > 3])
        bmesh.ops.translate(bm, vec=-self.pivot, verts=bm.verts)
        me = bpy.data.meshes.new(self.name)
        bm.to_mesh(me)
        bm.free()
        for key in self.used:
            me.materials.append(self.mats[key])
        me.set_sharp_from_angle(angle=math.radians(38))
        ob = bpy.data.objects.new(self.name, me)
        bpy.context.scene.collection.objects.link(ob)
        ob.location = self.pivot
        if self.parent:
            ob.parent = self.parent
            ob.location = self.pivot - self.parent.location
        return ob


def anchor(name, x, y=0.0, z=0.0):
    ob = bpy.data.objects.new(name, None)
    ob.location = (x, y, z)
    ob.empty_display_size = 0.2
    bpy.context.scene.collection.objects.link(ob)
    return ob


# -- shared set pieces ------------------------------------------------------
def ellipse(cx, cz, rx, rz, n=16, a0=0.0, a1=TAU):
    full = abs(a1 - a0 - TAU) < 1e-6
    return [(cx + rx * math.cos(a0 + (a1 - a0) * i / (n if full else n - 1)),
             cz + rz * math.sin(a0 + (a1 - a0) * i / (n if full else n - 1))) for i in range(n)]


def cloud(part, x, y, z, s, mat, thick=0.12):
    """Card cloud: flat bottom, three bumps."""
    pts = ([(x - 1.0 * s, z)] + ellipse(x - 0.55 * s, z + 0.12 * s, 0.42 * s, 0.32 * s, 7, math.pi, math.pi * .35)
           + ellipse(x + 0.05 * s, z + 0.32 * s, 0.48 * s, 0.42 * s, 8, math.pi * .85, math.pi * .12)
           + ellipse(x + 0.65 * s, z + 0.12 * s, 0.4 * s, 0.28 * s, 7, math.pi * .7, 0) + [(x + 1.05 * s, z)])
    part.cut(pts, y, mat, thick, bevel=0.02)


def hills(part, x0, x1, y, base, amp, mat, seed, bottom=-3.0, thick=0.15, step=0.5):
    """Rolling card hills."""
    r = random.Random(seed)
    ph = [r.uniform(0, TAU) for _ in range(3)]
    n = int((x1 - x0) / step)
    top = []
    for i in range(n + 1):
        x = x0 + (x1 - x0) * i / n
        top.append((x, base + amp * (0.6 * math.sin(x * .45 + ph[0]) + 0.3 * math.sin(x * .9 + ph[1])
                                     + 0.1 * math.sin(x * 2 + ph[2]))))
    part.cut(top + [(x1, bottom), (x0, bottom)], y, mat, thick)


def boards(part, x0, x1, width, topfn, y, mats, holes=(), thick=0.1, jitter=0.02, z0=0.0):
    """Wall of vertical boards whose tops follow topfn(x). holes: (xa, xb, za, zb)."""
    xs = {x0, x1}
    n = max(1, round((x1 - x0) / width))
    grid = [x0 + (x1 - x0) * i / n for i in range(n + 1)]
    for h in holes:
        xs.update(h[:2])
    xs.update(g for g in grid if all(abs(g - h) > width * 0.35 for h in xs))
    xs = sorted(xs)
    for i, (a, b) in enumerate(zip(xs, xs[1:])):
        mid, m = (a + b) / 2, mats[i % len(mats)]
        spans = [(z0, None)]
        for ha, hb, za, zb in holes:
            if ha - 1e-6 <= a and b <= hb + 1e-6:
                spans = ([(z0, za)] if za > z0 + 0.01 else []) + [(zb, None)]
        yy = y + part.rng.uniform(-jitter, jitter)
        for lo, hi in spans:
            ta, tb = (topfn(a), topfn(b)) if hi is None else (hi, hi)
            part.cut([(a - .004, lo), (b + .004, lo), (b + .004, tb), (a - .004, ta)], yy, m, thick, bevel=0.012)


def tree(part, x, y, h, trunk, leaves, spread=1.0, blobs=5):
    """Background tree: tapered trunk and a few faceted lumps."""
    r = part.rng
    part.rod((x, y, 0), (x + r.uniform(-.1, .1), y, h * .6), 0.09 * spread, trunk, 7, 0.05 * spread)
    for i in range(blobs):
        a = TAU * i / blobs
        part.blob(r.uniform(.42, .6) * spread, (x + math.cos(a) * .42 * spread, y + math.sin(a) * .25,
                  h * .72 + r.uniform(-.2, .35) * spread), leaves[i % len(leaves)], (1, .8, .9))


def tuft(part, x, y, mat, s=1.0):
    """Paper grass: three leaning blades."""
    for k in (-1, 0, 1):
        dx = k * .05 * s
        lean = k * .07 * s + part.rng.uniform(-.02, .02)
        h = part.rng.uniform(.14, .24) * s
        part.cut([(x + dx - .025 * s, -.01), (x + dx + .025 * s, -.01), (x + dx + lean, h)], y + k * .02, mat, .015)


def flower(part, x, y, h, stem, petal, heart, r=0.09, petals=7):
    """Card flower facing the camera."""
    lean = part.rng.uniform(-.06, .06)
    part.rod((x, y, 0), (x + lean, y, h), .012, stem, 5)
    part.cut([(x, h * .35), (x + .12, h * .5), (x + .02, h * .5)], y, stem, .012)
    pts = []
    for i in range(petals * 2):
        rr, a = (r if i % 2 == 0 else r * .55), TAU * i / (petals * 2)
        pts.append((x + lean + rr * math.cos(a), h + rr * math.sin(a)))
    part.cut(pts, y - .03, petal, .02)
    part.cyl(r * .38, .03, (x + lean, y - .03, h), heart, 8, rot=(90, 0, 0), bevel=.005)
