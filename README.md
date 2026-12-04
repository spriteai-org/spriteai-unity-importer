# SpriteAI Unity Importer

A lightweight, zero-dependency Unity `ScriptedImporter` (`Assets/SpriteAI/Editor/SpriteAIImporter.cs`) that imports `.spriteai` sprite sheet manifests and their paired `.png` atlases into Unity 2D in one step. Instead of manually slicing grids in the Sprite Editor, fixing blurry bilinear filtering, re-entering per-frame pivots, and wiring `AnimationClip`s by hand, dropping a `.spriteai` + `.png` pair into `Assets/` automatically generates sliced `Sprite` sub-assets, millisecond-accurate `AnimationClip`s, and a ready-to-use `AnimatorController`.

Built and maintained by **[SpriteAI.io](https://spriteai.io/sprite-sheet-generator)** (independent from `sprite-ai.art` and `spriteai.art`).

---

## What It Automates on Import

| Step Usually Done Manually in Unity | Handled Automatically by `SpriteAIImporter.cs` |
| --- | --- |
| Sprite Mode → Multiple & Grid Slicing | Reads exact frame rectangles (`x`, `y`, `w`, `h`) and creates `SpriteMeshType.FullRect` sprites |
| Blurry Pixel Art Filtering | Applies `FilterMode.Point` when `"pixel": true` (or `FilterMode.Bilinear` for illustrated sheets) + `TextureWrapMode.Clamp` |
| Pixels Per Unit (PPU) & Foot Pivots | Sets PPU from `"cell"` and converts top-left `pivotX`/`pivotY` to Unity bottom-left pivots so 4-dir / 8-dir characters stay grounded |
| Building `AnimationClip`s & Timing | Creates one `AnimationClip` per track at 1000 Hz precision using each frame's `ms` duration and `loopTime` flag |
| Wiring `AnimatorController` | Builds an `AnimatorController` (set as the main imported asset) with an `AnimatorState` for every track |

---

## Compatibility

- **Unity versions:** Unity 2021.3 LTS, Unity 2022.3 LTS, and Unity 6 (6000.x)
- **Render pipelines:** Built-in 2D, URP 2D, and HDRP
- **Dependencies:** None (standard `UnityEditor`, `UnityEditor.Animations`, `UnityEditor.AssetImporters`, and `UnityEngine` only)

---

## Installation

### Option A — Import `.unitypackage` (Fastest)
1. Download `SpriteAI-Unity-Importer.unitypackage` from the [latest GitHub Release](https://github.com/spriteai-org/spriteai-unity-importer/releases/latest).
2. In Unity, open **Assets → Import Package → Custom Package...** and select the downloaded file.
3. Confirm `Assets/SpriteAI/Editor/SpriteAIImporter.cs` is checked and click **Import**.

### Option B — Copy the C# File Directly
Copy [`Assets/SpriteAI/Editor/SpriteAIImporter.cs`](Assets/SpriteAI/Editor/SpriteAIImporter.cs) into any `Editor/` folder inside your Unity project's `Assets/` directory.

---

## Usage

1. Export a Unity sprite sheet bundle (4-direction, 8-direction, or side-scroller) from **[SpriteAI.io](https://spriteai.io/sprite-sheet-generator)**—or emit a `.spriteai` manifest from your own pipeline using the schema below.
2. Place both `character.png` and `character.spriteai` in the **same folder** under `Assets/`.
3. Unity runs `SpriteAIImporter` automatically:
   - The `.spriteai` asset imports as an `AnimatorController` containing all animations (`idle`, `walk`, `run`, `jump`, `attack`, etc.).
   - Expand the `.spriteai` asset in the Project window to access every individual `Sprite` frame and `AnimationClip`.
4. Assign the imported `AnimatorController` to a GameObject with a `SpriteRenderer` + `Animator` component and press **Play**.

---

## `.spriteai` Manifest Schema

```json
{
  "image": "pixel-wren-walk.png",
  "cell": 48,
  "pixel": true,
  "frames": [
    { "name": "walk_0", "x": 0, "y": 0, "w": 48, "h": 48, "ms": 100, "pivotX": 0.5, "pivotY": 0.92 },
    { "name": "walk_1", "x": 48, "y": 0, "w": 48, "h": 48, "ms": 100, "pivotX": 0.5, "pivotY": 0.92 }
  ],
  "tracks": [
    { "name": "walk", "frames": ["walk_0", "walk_1"], "loop": true }
  ]
}
```

- `image`: Filename only (must be a `.png` in the same directory as the `.spriteai` file).
- `cell`: Pixels Per Unit (PPU) applied to every generated `Sprite`.
- `pixel`: `true` enforces `FilterMode.Point`; `false` uses `FilterMode.Bilinear`.
- `pivotX`, `pivotY`: Normalized top-left coordinates (`0..1`); converted automatically to Unity bottom-left coordinates (`1 - pivotY`).

---

## Unity 2D URP Pixel-Crispness Checklist

- Keep `"pixel": true` so `FilterMode.Point` and `Clamp` wrapping are set automatically on import.
- Attach a **Pixel Perfect Camera** (URP 2D) and match **Assets Pixels Per Unit** to your sheet's `cell` value (`16`, `32`, or `48`).
- `SpriteMeshType.FullRect` (set by this importer) avoids sub-pixel UV bleeding along sprite edges.

---

## FAQ

**Does this importer require a SpriteAI.io subscription or internet access?**  
No. `SpriteAIImporter.cs` is MIT-licensed, runs 100% locally inside the Unity Editor, and works with any `.spriteai` + `.png` pair—including free CC BY 4.0 sheets from [spriteai.io/free-sprite-sheets](https://spriteai.io/free-sprite-sheets).

**Why don't my 8-direction walk and attack animations jump vertically at the feet?**  
Each frame carries explicit `pivotX`/`pivotY` coordinates (such as `0.5, 0.92`) rather than defaulting to bounding-box center, keeping character feet locked to the ground across clips.

**Can I use this importer in commercial Unity games?**  
Yes. `SpriteAIImporter.cs` is released under the MIT License and can be used freely in commercial or non-commercial Unity projects on Steam, consoles, desktop, or mobile. For SpriteAI.io web-generated asset licensing details, see [spriteai.io/terms](https://spriteai.io/terms).

---

## Related Links

- [SpriteAI.io Sprite Sheet Generator](https://spriteai.io/sprite-sheet-generator)
- [Free CC BY 4.0 Sample Sprite Packs](https://spriteai.io/free-sprite-sheets)
- [Offline Chrome Sprite Sheet Inspector](https://github.com/spriteai-org/sprite-sheet-inspector)
- License: [MIT](LICENSE)
