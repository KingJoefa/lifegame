"""Check exported FBX files against docs/contracts/CONTENT.md. Exit code 1 on any failure.

Two independent reads: Blender's importer (names, triangles, materials, extents)
and the raw FBX numbers mapped the way Unity maps them (-x, y, z), so an axis
mistake that Blender would silently undo still fails here.
"""
import pathlib
import re
import sys

HERE = pathlib.Path(__file__).resolve().parent
sys.path.insert(0, str(HERE))
import bpy                                    # noqa: E402
from io_scene_fbx import parse_fbx            # noqa: E402

REPO = HERE.parents[1]
ART = REPO / "UnityProject/Assets/LifeGame/Art"
CONTRACT = REPO / "docs/contracts/CONTENT.md"
MAX_TRIS, MAX_MATS, TOL = 50_000, 11, 0.05
MOVING_PARTS = {"morning_light": ("part_blanket", "part_curtain", "part_toybox_lid", "part_bus"),
                "kitchen_warmth": ("part_fourth_plate",),
                "backyard_discovery": ("part_beans", "part_stick")}


def contract():
    """Read sizes, IDs and X positions from the contract so it stays the single source."""
    text, out = CONTRACT.read_text(), {}
    ids = []
    row = r"^\| `(\w+)` \| ([\d.]+) \| ([\d.]+) / ([\d.]+) \| (.+) \|$"
    for name, length, start, end, mems in re.findall(row, text, re.M):
        found = {i: float(x) for i, x in re.findall(r"`(\w+)` ([\d.]+)", mems)}
        ids += found
        out[name] = {"length": float(length), "mems": found, "anchors": {
            "anchor_player_start": float(start), "anchor_exit": float(end), **{f"anchor_{k}": v for k, v in found.items()}},
            "meshes": [f"mem_{k}" for k in found] + list(MOVING_PARTS[name])}
    length, start, door, x0, dx = map(float, re.search(
        r"`letting_go`: ([\d.]+) m, start ([\d.]+), door ([\d.]+)\..*?= ([\d.]+) \+ ([\d.]+)n", text).groups())
    out["letting_go"] = {"length": length, "mems": {}, "meshes": [], "anchors": {
        "anchor_player_start": start, "anchor_door": door, **{f"anchor_pack_{k}": x0 + dx * n for n, k in enumerate(ids)}}}
    length, start, stations = re.search(r"`new_room`: ([\d.]+) m, start ([\d.]+)\..*?Stations: (.+?)\.\n", text).groups()
    out["new_room"] = {"length": float(length), "mems": {}, "meshes": [f"kept_{k}" for k in ids], "anchors": {
        "anchor_player_start": float(start), **{f"anchor_station_{i}": float(x) for i, x in re.findall(r"`(\w+)` ([\d.]+)", stations)}}}
    return out, ids


def unity_nodes(path):
    """Node name -> (local position, rotation, scale) as Unity should read them, plus the axis header."""
    root, _ = parse_fbx.parse(str(path))
    settings = next(e for e in root.elems if e.id == b"GlobalSettings")
    glob = {p.props[0]: p.props[4:] for e in settings.elems if e.id == b"Properties70" for p in e.elems}
    unit = glob[b"UnitScaleFactor"][0] / 100
    header = tuple(glob[k][0] for k in (b"UpAxis", b"UpAxisSign", b"FrontAxis", b"FrontAxisSign", b"CoordAxis", b"CoordAxisSign"))
    out = {}
    for m in next(e for e in root.elems if e.id == b"Objects").elems:
        if m.id != b"Model":
            continue
        p = {q.props[0]: q.props[4:] for e in m.elems if e.id == b"Properties70" for q in e.elems}
        t = p.get(b"Lcl Translation", (0, 0, 0))
        out[m.props[1].split(b"\x00")[0].decode()] = (
            (-t[0] * unit, t[1] * unit, t[2] * unit),
            tuple(p.get(b"Lcl Rotation", (0, 0, 0))), tuple(s * unit for s in p.get(b"Lcl Scaling", (1, 1, 1))))
    return out, header


def load(path):
    bpy.ops.wm.read_factory_settings(use_empty=True)
    bpy.ops.import_scene.fbx(filepath=str(path))
    bpy.context.view_layer.update()
    meshes = {o.name: o for o in bpy.data.objects if o.type == "MESH"}
    tris = sum(len(p.vertices) - 2 for o in meshes.values() for p in o.data.polygons)
    return meshes, tris, {m.name for o in meshes.values() for m in o.data.materials}


def world(objs):
    """Vertices in contract space. Blender's importer returns our data still turned 180 degrees about Z."""
    vs = [o.matrix_world @ v.co for o in objs for v in o.data.vertices]
    return [-v.x for v in vs], [-v.y for v in vs], [v.z for v in vs]


def main():
    fails = []

    def ok(cond, msg):
        if not cond:
            fails.append(msg)
        return cond

    def nodes(name, path):
        pos, header = unity_nodes(path)
        ok(header == (1, 1, 2, 1, 0, 1), f"{name}: non-standard FBX axis header {header}")
        for n, (_, r, s) in pos.items():
            ok(all(abs(a) < .01 for a in r) and all(abs(a - 1) < 1e-3 for a in s), f"{name}: {n} rot {r} scale {s}")
        return pos

    table, ids = contract()
    ok(len(table) == 5 and len(ids) == 9, f"contract not understood: {list(table)}, {len(ids)} memory IDs")
    for name, spec in table.items():
        path = ART / "Dioramas" / f"{name}.fbx"
        if not ok(path.exists(), f"{name}: missing {path.name}"):
            continue
        pos = nodes(name, path)
        worst = 0.0
        for a, x in spec["anchors"].items():
            if not ok(a in pos, f"{name}: missing {a}"):
                continue
            ux, uy, uz = pos[a][0]
            worst = max(worst, abs(ux - x))
            ok(abs(ux - x) <= TOL, f"{name}: {a} x={ux:.3f}, contract {x}")
            if not a.startswith("anchor_pack_"):          # pack anchors sit on the shelf
                ok(abs(uy) < TOL and abs(uz) < TOL, f"{name}: {a} is off the walk line ({uy:.2f}, {uz:.2f})")
        meshes, tris, mats = load(path)
        for want in ["set_sky", "set_foreground", *spec["meshes"]]:
            ok(want in meshes and len(meshes[want].data.polygons) >= 12, f"{name}: missing or empty {want}")
        for k, x in spec["mems"].items():
            if f"mem_{k}" in meshes:
                xs, ys, zs = world([meshes[f"mem_{k}"]])
                ok(min(xs) <= x <= max(xs), f"{name}: mem_{k} spans {min(xs):.2f}..{max(xs):.2f}, not over x={x}")
        xs, _, _ = world([o for n, o in meshes.items() if n in ("set_room", "set_yard")])
        ok(bool(xs) and min(xs) <= 0 and max(xs) >= spec["length"], f"{name}: floor does not cover 0..{spec['length']}")
        # Nothing at hip height or above may stand between the camera and the walk line
        for n, o in meshes.items():
            xs, ys, zs = world([o])
            block = sum(1 for x, y, z in zip(xs, ys, zs) if y < -.25 and .6 < z < 2 and 1 <= x <= spec["length"] - 1)
            ok(block == 0, f"{name}: {n} hides the walk line ({block} vertices)")
        ok(tris <= MAX_TRIS, f"{name}: {tris} triangles > {MAX_TRIS}")
        ok(len(mats) <= MAX_MATS, f"{name}: {len(mats)} materials > {MAX_MATS}")
        print(f"{name:19} tris {tris:6}  materials {len(mats):2}  meshes {len(meshes):2}  submeshes "
              f"{sum(len(o.data.materials) for o in meshes.values()):3}  worst anchor error {worst:.4f} m  {path.stat().st_size // 1024} KB")

    path = ART / "Characters" / "protagonist.fbx"
    if ok(path.exists(), "protagonist.fbx missing"):
        nodes("protagonist", path)
        meshes, tris, mats = load(path)
        _, _, zs = world(meshes.values())
        ok(1.1 <= max(zs) <= 1.3 and abs(min(zs)) < .02, f"protagonist: z {min(zs):.2f}..{max(zs):.2f}")
        ok({"protagonist", "head", "arm_L", "arm_R", "leg_L", "leg_R"} <= set(meshes), "protagonist: missing parts")
        print(f"{'protagonist':19} tris {tris:6}  materials {len(mats):2}  height {max(zs):.2f} m")
    path = ART / "Props" / "props.fbx"
    if ok(path.exists(), "props.fbx missing"):
        nodes("props", path)
        meshes, tris, mats = load(path)
        for want in [f"prop_{k}" for k in ids] + ["box_open", "dust_sheet"]:
            if ok(want in meshes, f"props: missing {want}"):
                zs = [v.co.z for v in meshes[want].data.vertices]
                ys = [v.co.y for v in meshes[want].data.vertices]
                # local axes depend on the importer, so accept whichever local axis is up
                ok(min(abs(min(zs)), abs(min(ys))) < .02, f"props: {want} origin is not at its base")
        print(f"{'props':19} tris {tris:6}  materials {len(mats):2}  objects {len(meshes)}")
    for f in fails:
        print("FAIL", f)
    print("CHECK", "FAILED" if fails else "PASSED")
    return bool(fails)


if __name__ == "__main__":
    sys.exit(main())
