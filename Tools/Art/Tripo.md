# Neral · Free asset trials

Open [Tripo.command](Tripo.command) on the development Mac. The **Tool** sidebar includes **Neral · Asset trials** in an isolated offline Blender session. Press **N** in the viewport if hidden. Select a brief and choose **Copy prompt**. **Import GLB** opens a local file. No prompts or assets are sent anywhere. The launcher leaves the separately downloaded API add-on inactive.

Use local Blender modeling by default. For optional external tests, use only a confirmed free allowance with no paid fallback. Keep private work out of public generators. Check usage rights before adding anything to a release. If cost or rights are unclear, continue modeling locally.

双击 [Tripo.command](Tripo.command)，在 Blender 的 **Tool → Neral · Asset trials** 侧栏选择预设，即可复制提示词或导入本地 GLB 模型。侧栏隐藏时，在视图中按 **N**。启动器离线运行，无需密钥，不会上传文件或扣费。仅供试用的素材不得用于发行版。

| Preset | Fit in Unity | Review before use |
| --- | --- | --- |
| Wind lion · 风狮 | 3.3 m across, centre back pivot, facing −Z | Use two instances at the gate. Check the open throat from below and preserve the existing mount tilt. |
| Imperial chandelier · 宫廷吊灯 | 2.16 m diameter and drop, top pivot | Count twelve arms. Leave the ceiling painting separate and preserve walking clearance. |
| Yoru · 夜罗 | 0.43 m at ears, ground pivot, facing +Z | Check the four paws, independent tail and neutral stance before rigging. Keep the existing cat and herb route during the trial. |

Export test meshes to a new folder under `BuildArtifacts/Tripo/`. Review topology, scale and materials in Blender, then test in Unity before replacing anything. Keep a record of model IDs and usage rights. No Tripo assets ship with this setup.

Run `Tools/Art/Tripo.command --check` from the project root for the offline check. The default executable is `/Applications/Blender.app/Contents/MacOS/Blender`. Set `BLENDER_EXE` to override it.
