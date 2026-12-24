"""Rebuild the Home sets: meshes, FBX files, review renders, then run check.py.

    python art/blender/build.py                              # everything
    python art/blender/build.py morning_light --no-render    # one set, FBX only
    python art/blender/build.py --quick                      # small test renders in the temp folder
"""
import argparse
import importlib
import math
import os
import pathlib
import subprocess
import sys
import tempfile
import time
import types

HERE = pathlib.Path(__file__).resolve().parent
sys.path.insert(0, str(HERE))
import bpy                                    # noqa: E402
from mathutils import Matrix, Vector          # noqa: E402
import kit                                    # noqa: E402
import props                                  # noqa: E402
import protagonist                            # noqa: E402

REPO = HERE.parents[1]
ART = REPO / "UnityProject/Assets/LifeGame/Art"
REVIEW = REPO / "docs/review/art"
MOMENTS = [m for m in ("morning_light", "kitchen_warmth", "backyard_discovery", "letting_go", "new_room")
           if (HERE / "moments" / f"{m}.py").exists()]
SEED = 1846
# Game camera (Blender metres). Unity: position (x, HEIGHT, -DISTANCE), rotation (PITCH, 0, 0), vertical FOV.
CAM_DISTANCE, CAM_HEIGHT, CAM_PITCH, CAM_VFOV = 17.0, 4.15, 8.0, 16.5
HERO_HEIGHT = 1.2


def export_fbx(path):
    """Write FBX so that Unity reads Blender (x, y, z) as (x, z, y).

    Unity negates FBX X on import (right- to left-handed). Exporting with the
    standard header (Y up, -Z forward) would therefore arrive turned 180 degrees
    about up. We turn the data 180 degrees about Z first and keep the header standard.
    """
    turn = Matrix.Rotation(math.pi, 4, "Z")

    def flip():
        for ob in bpy.context.scene.objects:   # baked: every node keeps zero rotation and unit scale
            if ob.type == "MESH":
                ob.data.transform(turn)
            ob.location = turn @ ob.location
        bpy.context.view_layer.update()

    flip()
    path.parent.mkdir(parents=True, exist_ok=True)
    bpy.ops.export_scene.fbx(
        filepath=str(path), object_types={"MESH", "EMPTY"}, axis_forward="-Z", axis_up="Y",
        global_scale=1.0, apply_unit_scale=True, apply_scale_options="FBX_SCALE_ALL",
        bake_space_transform=True, mesh_smooth_type="OFF", use_mesh_modifiers=False,
        bake_anim=False, add_leaf_bones=False, path_mode="STRIP", embed_textures=False)
    flip()


def light(kind, name, energy, colour, **kw):
    d = bpy.data.lights.new(name, kind)
    d.energy, d.color = energy, colour
    for k, v in kw.items():
        setattr(d, k, v)
    ob = bpy.data.objects.new(name, d)
    bpy.context.scene.collection.objects.link(ob)
    return ob


def stage(mod, quick):
    """Lights, world and render settings. None of this is exported."""
    sc = bpy.context.scene
    sun = light("SUN", "sun", mod.SUN["energy"], mod.SUN["colour"], angle=math.radians(1.6))
    sun.rotation_euler = Vector(mod.SUN["dir"]).to_track_quat("-Z", "Y").to_euler()
    fill = light("AREA", "fill", mod.FILL["energy"], mod.FILL["colour"], shape="RECTANGLE", size=9, size_y=4)
    fill.location = (mod.LENGTH / 2 - 3.5, -8, 6.5)
    fill.rotation_euler = (Vector((mod.LENGTH / 2, 1, 1)) - fill.location).to_track_quat("-Z", "Y").to_euler()
    for i, (loc, e, col, rad) in enumerate(mod.LAMPS):
        light("POINT", f"lamp{i}", e, col, shadow_soft_size=rad).location = loc
    w = bpy.data.worlds.new("w")
    sc.world = w
    w.use_nodes = True
    bg = w.node_tree.nodes["Background"]
    bg.inputs[0].default_value, bg.inputs[1].default_value = kit.srgb(mod.WORLD[0]), mod.WORLD[1]
    bpy.data.objects["set_sky"].visible_shadow = False       # Unity: turn off Cast Shadows on set_sky
    sc.render.engine = "CYCLES"
    c = sc.cycles
    c.samples, c.use_denoising, c.max_bounces = (12 if quick else 40), True, 5
    c.sample_clamp_indirect = 4
    sc.render.threads_mode, sc.render.threads = "FIXED", os.cpu_count() or 4
    sc.render.resolution_x, sc.render.resolution_y = 1280, 720
    sc.render.resolution_percentage = 60 if quick else 100
    sc.view_settings.view_transform = "Khronos PBR Neutral"
    sc.render.image_settings.file_format = "PNG"
    sc.render.image_settings.compression = 90


def shoot(x, path, dist=CAM_DISTANCE, height=CAM_HEIGHT):
    sc = bpy.context.scene
    d = bpy.data.cameras.new("cam")
    d.sensor_fit, d.angle_y, d.clip_end = "VERTICAL", math.radians(CAM_VFOV), 200
    cam = bpy.data.objects.new("cam", d)
    sc.collection.objects.link(cam)
    cam.location, cam.rotation_euler = (x, -dist, height), (math.radians(90 - CAM_PITCH), 0, 0)
    sc.camera = cam
    sc.render.filepath = str(path)
    t = time.time()
    bpy.ops.render.render(write_still=True)
    print(f"render {path} {time.time() - t:.0f}s", flush=True)


def age_hero(hero, height):
    """Older = taller with a relatively smaller head. Same numbers belong in Unity (see ART_BIBLE)."""
    head = {1.1: 1.0, 1.35: .92, 1.7: .76}[height]
    hero.scale = [height / (.84 + (HERO_HEIGHT + .04 - .84) * head)] * 3
    bpy.data.objects["head"].scale = [head] * 3


def moment(name, render, quick):
    mod = importlib.import_module(f"moments.{name}")
    rng = kit.reset(SEED)
    mod.build(kit.materials(name, mod.PALETTE), rng)
    for a, at in mod.ANCHORS.items():
        kit.anchor(a, *(at if isinstance(at, tuple) else (at,)))
    export_fbx(ART / "Dioramas" / f"{name}.fbx")
    if not render:
        return
    if hasattr(mod, "dress"):                 # review-only state, for example props on the shelf
        mod.dress(props)
    stage(mod, quick)
    hero = protagonist.build()
    hero.location.x = mod.HERO_X
    age_hero(hero, mod.HERO_H)
    hero.rotation_euler.z = math.radians(-28)     # show a little of the front to the camera
    for limb, a in {"arm_L": 24, "arm_R": -24, "leg_L": -20, "leg_R": 20}.items():
        bpy.data.objects[limb].rotation_euler.y = math.radians(a)
    out = pathlib.Path(tempfile.gettempdir()) if quick else REVIEW
    out.mkdir(parents=True, exist_ok=True)
    shoot(mod.CAMERA_X, out / f"{name}.png")
    k = (mod.LENGTH + .5) / 8.75                  # full-length overview: same lens, further back
    shoot(mod.LENGTH / 2, out / f"{name}_full.png", CAM_DISTANCE * k, 2.2 + (CAM_HEIGHT - 1.75) * k)


def prop_sheet(quick):
    """Close-up of every prop, for review."""
    kit.reset(SEED)
    objs = [o for o in (*props.build().values(), *(bpy.data.objects[n] for n in props.EXTRAS))]
    p = kit.Part("set_sky", kit.materials("sheet", {"wall": "#DBC8A6", "wood": "#8A6246"}))
    p.box((12, .1, 8), (0, 3, 0), "wall", bevel=0)
    for row in range(2):
        p.box((4.9, .7, .08), (0, .8 * (1 - row), .72 * (1 - row) - .04), "wood")
    p.done()
    for i, o in enumerate(objs):
        row = i // 6
        o.location = (-1.95 + (i % 6) * .78 + (.39 if row else 0), .8 * (1 - row), .72 * (1 - row))
    look = types.SimpleNamespace(LENGTH=0, SUN={"dir": (-.6, .7, -.8), "energy": 3.5, "colour": (1, .93, .82)},
                                 FILL={"energy": 150, "colour": (1, .95, .9)}, WORLD=("#F1ECE4", .55), LAMPS=[])
    stage(look, quick)
    shoot(0, (pathlib.Path(tempfile.gettempdir()) if quick else REVIEW) / "props.png", 9.2, .55 + 1.29)


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("moments", nargs="*", default=[])
    ap.add_argument("--no-render", action="store_true")
    ap.add_argument("--quick", action="store_true")
    a = ap.parse_args()
    kit.reset(SEED)
    protagonist.build()
    export_fbx(ART / "Characters" / "protagonist.fbx")
    kit.reset(SEED)
    props.build()
    export_fbx(ART / "Props" / "props.fbx")
    if not a.no_render:
        prop_sheet(a.quick)
    for name in a.moments or MOMENTS:
        moment(name, not a.no_render, a.quick)
    sys.stdout.flush()
    sys.exit(subprocess.call([sys.executable, str(HERE / "check.py")]))


if __name__ == "__main__":
    main()
