"""Offline asset briefs for Neral. Never load the separately billed API add-on."""
from pathlib import Path
import sys

import bpy

PROFILE = Path(__file__).resolve().parents[2] / "BuildArtifacts/Tripo/profile"
PRESETS = {
    "lion": (
        "Wind lion / 风狮", "3.30 m wide, centre back", 18000,
        "Single monumental weathered sandstone lion head in high relief. Flat vertical back. "
        "Acanthus curls form a windswept mane, deeply undercut. Open roaring mouth with a "
        "dark hollow wind channel and a narrow verdigris bronze rim. Chisel marks, worn brow, "
        "symmetrical architectural sculpture for a mountain gate.",
        "full body, paws, pedestal, background wall, letters, second lion",
    ),
    "chandelier": (
        "Imperial chandelier / 宫廷吊灯", "2.16 m drop, ceiling pivot", 20000,
        "One suspended French Empire chandelier, circular bronze crown, twelve curved arms "
        "each holding a straight ivory candle. Slender gilded stays converge at a ceiling boss. "
        "Alternating long and short faceted crystal drops. Aged gilt bronze, chased laurel "
        "ornament, open spaces between arms, equal width and height.",
        "ceiling, room, walls, fire, chains cut off, modern electric bulbs",
    ),
    "yoru": (
        "Yoru / 夜罗", "0.43 m to ears, feet on ground", 24000,
        "An adult red tabby domestic shorthair with green eyes, cream muzzle and bib, "
        "white socks on all four paws, slim natural anatomy, elegant anime-inspired fur "
        "tufts, warm ginger stripes. Neutral standing quadruped pose, straight spine, "
        "four separated legs, head level, long ringed tail stretched behind, ready for rigging.",
        "base, collar, clothing, multiple tails, extra legs, fused paws, sitting, scenery",
    ),
}


def brief(name):
    _, _, _, prompt, exclude = PRESETS[name]
    return f"{prompt} Avoid {exclude}."


class NERAL_OT_copy_brief(bpy.types.Operator):
    bl_idname = "neral.copy_brief"
    bl_label = "Copy prompt"
    bl_description = "Copy this prompt locally. No upload or generation"

    def execute(self, context):
        context.window_manager.clipboard = brief(context.window_manager.neral_trial)
        self.report({'INFO'}, "Prompt copied / 已复制提示词")
        return {'FINISHED'}


class NERAL_PT_trials(bpy.types.Panel):
    bl_label = "Neral · Asset trials"
    bl_space_type = 'VIEW_3D'
    bl_region_type = 'UI'
    bl_category = "Tool"
    bl_order = -1

    def draw(self, context):
        wm = context.window_manager
        layout = self.layout
        layout.label(text="Offline / 本地模式", icon='LOCKED')
        layout.prop(wm, "neral_trial", text="")
        _, target, limit, *_ = PRESETS[wm.neral_trial]
        layout.label(text=target)
        layout.label(text=f"Target / 目标   {limit:,} faces")
        layout.operator("neral.copy_brief", text="Copy prompt / 复制提示词", icon='COPYDOWN')
        layout.operator("import_scene.gltf", text="Import GLB / 导入模型", icon='IMPORT')


def start():
    if bpy.app.online_access:
        raise RuntimeError("Use Tools/Art/Tripo.command to run this workspace offline.")
    bpy.types.WindowManager.neral_trial = bpy.props.EnumProperty(
        name="Asset", items=[(k, v[0], v[1]) for k, v in PRESETS.items()])
    for cls in (NERAL_OT_copy_brief, NERAL_PT_trials):
        bpy.utils.register_class(cls)
    if bpy.app.background:
        wm = bpy.context.window_manager
        for name, (_, _, _, prompt, exclude) in PRESETS.items():
            wm.neral_trial = name
            text = brief(wm.neral_trial)
            assert prompt in text and exclude in text
        assert bpy.ops.import_scene.gltf.poll()
        assert not hasattr(bpy.types.Scene, "api_key")
        assert "generate_text_model" not in dir(bpy.ops.tripo3d)
        print("Local prompts and GLB import ready", bpy.app.version_string, list(PRESETS))
    else:
        bpy.context.preferences.view.show_splash = False
        bpy.context.preferences.filepaths.temporary_directory = str(PROFILE)
        if "--factory-startup" in sys.argv and not bpy.data.filepath and not bpy.data.is_dirty:
            for obj in list(bpy.context.scene.objects):
                bpy.data.objects.remove(obj, do_unlink=True)
        for area in bpy.context.screen.areas:
            if area.type == 'VIEW_3D':
                area.spaces.active.show_region_ui = True


if __name__ == "__main__":
    start()
