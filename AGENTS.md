# Neral development budget

Keep development at zero additional cost. Use local tools and free resources with licenses that cover their intended use. Do not buy assets, subscribe, start auto-renewing trials, enable billing, spend paid credits or run metered services that can incur a charge. Use free quotas only when the operation is confirmed free and cannot roll into paid usage. If credits run out or cost is unclear, continue locally. Keep evaluation-only assets out of release builds.

# Neral art and rendering

Use this workflow for new visual work and revisions.

- Use Blender EEVEE for fast modeling, posing and animation previews.
- Use Blender Cycles for offline cinematic shots, final asset references, material and lighting checks, and texture baking where it benefits in-game detail. Test a representative frame before rendering a sequence. Prefer Metal on supported Macs.
- Keep Unity URP for gameplay, interactive cinematics and camera handoffs. Review changes in the player at gameplay distance and in close-up, including motion and contact with the environment. Label offline renders separately from gameplay captures.

Aim for cinematic environments, expressive anime-inspired characters and physically believable vehicles. When comparing Cycles with Unity, match the framing and lighting as closely as possible.

For the explorer, use a scratch directory for previews. A normal export writes the Unity model and palette. These two commands leave them untouched.

```sh
out=$(mktemp -d)
blender --background --factory-startup --python-exit-code 1 --python Tools/Art/explorer.py -- --preview "$out/fast" --quick
blender --background --factory-startup --python-exit-code 1 --python Tools/Art/explorer.py -- --preview "$out/reference" --no-export --cycles-device METAL
```

On macOS, use `/Applications/Blender.app/Contents/MacOS/Blender` if `blender` is unavailable on the command line. Omit `--cycles-device METAL` on other platforms.
