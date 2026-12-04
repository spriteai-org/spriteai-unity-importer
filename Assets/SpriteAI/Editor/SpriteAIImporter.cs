using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.AssetImporters;
using UnityEngine;

namespace SpriteAI.Editor {
    [ScriptedImporter(1, "spriteai")]
    public sealed class SpriteAIImporter : ScriptedImporter {
        [Serializable] sealed class Cell { public string name; public int x, y, w, h, ms; public float pivotX, pivotY; }
        [Serializable] sealed class Track { public string name; public string[] frames; public bool loop; }
        [Serializable] sealed class Sheet { public string image; public int cell; public bool pixel; public Cell[] frames; public Track[] tracks; }

        public override void OnImportAsset(AssetImportContext ctx) {
            var sheet = JsonUtility.FromJson<Sheet>(File.ReadAllText(ctx.assetPath));
            if (sheet == null || string.IsNullOrEmpty(sheet.image) || sheet.image != Path.GetFileName(sheet.image)
                || !sheet.image.EndsWith(".png", StringComparison.OrdinalIgnoreCase) || sheet.frames == null || sheet.tracks == null)
                throw new InvalidDataException("Invalid Sprite AI sheet.");
            string imagePath = Path.Combine(Path.GetDirectoryName(ctx.assetPath), sheet.image).Replace('\\', '/');
            ctx.DependsOnSourceAsset(imagePath);
            var texture = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            if (!ImageConversion.LoadImage(texture, File.ReadAllBytes(imagePath))) throw new InvalidDataException("Invalid sheet PNG.");
            texture.name = Path.GetFileNameWithoutExtension(sheet.image);
            texture.filterMode = sheet.pixel ? FilterMode.Point : FilterMode.Bilinear;
            texture.wrapMode = TextureWrapMode.Clamp;
            ctx.AddObjectToAsset("texture", texture);

            var frames = new Dictionary<string, Sprite>();
            var durations = new Dictionary<string, int>();
            foreach (var cell in sheet.frames) {
                var rect = new Rect(cell.x, texture.height - cell.y - cell.h, cell.w, cell.h);
                var pivot = new Vector2(cell.pivotX, 1f - cell.pivotY);
                var sprite = Sprite.Create(texture, rect, pivot, sheet.cell, 0, SpriteMeshType.FullRect);
                sprite.name = cell.name;
                ctx.AddObjectToAsset("sprite-" + cell.name, sprite);
                frames.Add(cell.name, sprite); durations.Add(cell.name, cell.ms);
            }
            var controller = new AnimatorController { name = texture.name };
            var machine = new AnimatorStateMachine { name = "Sprite animations" };
            ctx.AddObjectToAsset("machine", machine);
            controller.AddLayer(new AnimatorControllerLayer { name = "Base Layer", stateMachine = machine, defaultWeight = 1 });
            foreach (var track in sheet.tracks) {
                if (track.frames.Length == 0) continue;
                var clip = new AnimationClip { name = track.name, frameRate = 1000 };
                var keyframes = new List<ObjectReferenceKeyframe>();
                int time = 0;
                foreach (string frame in track.frames) {
                    keyframes.Add(new ObjectReferenceKeyframe { time = time / 1000f, value = frames[frame] });
                    time += Math.Max(durations[frame], 1);
                }
                keyframes.Add(new ObjectReferenceKeyframe { time = time / 1000f, value = frames[track.frames[track.frames.Length - 1]] });
                AnimationUtility.SetObjectReferenceCurve(clip, EditorCurveBinding.PPtrCurve("", typeof(SpriteRenderer), "m_Sprite"), keyframes.ToArray());
                var settings = AnimationUtility.GetAnimationClipSettings(clip);
                settings.loopTime = track.loop; AnimationUtility.SetAnimationClipSettings(clip, settings);
                ctx.AddObjectToAsset("clip-" + track.name, clip);
                var state = new AnimatorState { name = track.name, motion = clip };
                ctx.AddObjectToAsset("state-" + track.name, state);
                var states = new List<ChildAnimatorState>(machine.states);
                states.Add(new ChildAnimatorState { state = state, position = new Vector3(230, 55 * states.Count, 0) });
                machine.states = states.ToArray();
                if (!machine.defaultState) machine.defaultState = state;
            }
            ctx.AddObjectToAsset("controller", controller); ctx.SetMainObject(controller);
        }
    }
}
