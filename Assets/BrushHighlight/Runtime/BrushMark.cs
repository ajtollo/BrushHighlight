using UnityEngine;
using UnityEngine.UI;

namespace BrushHighlight
{
    public enum BrushStyle { Stroke, Underline, Circle, Scribble, Marker, Splat }

    /// A hand-painted mark that paints itself in and out. Put it behind or in front of any UI; the colour is the normal Graphic colour.
    [AddComponentMenu("UI/Effects/Brush Mark")]
    public class BrushMark : FxGraphic
    {
        public BrushStyle Style;
        [Tooltip("How much is painted. Animated by Show().")] [Range(0, 1)] public float Reveal = 1;
        [Tooltip("Seconds to paint in / out")] public float In = 0.24f, Out = 0.14f;
        [Range(0, 2)] public float Roughness = 1;
        [Tooltip("Bristle gaps at the end of the stroke")] [Range(0, 1)] public float Dryness = 0.8f;
        [Tooltip("Redraws per second, like hand-drawn animation. 0 = still.")] [Range(0, 12)] public float Boil = 6;
        [Tooltip("Paint outside the rect, in pixels")] public float Overflow = 14;
        [Tooltip("Changes the shape, so no two marks match")] public float Seed = 1;
        float goal = -1;

        public void Show(bool on, bool instantly = false) { goal = on ? 1 : 0; if (instantly) { Reveal = goal; SetVerticesDirty(); } }
        protected override void Tick(float dt)
        {
            if (goal < 0 || Mathf.Approximately(Reveal, goal)) return;
            Reveal = Mathf.MoveTowards(Reveal, goal, dt / Mathf.Max(0.01f, goal > Reveal ? In : Out)); SetVerticesDirty();
        }
        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear(); if (Reveal <= 0.001f) return;
            var r = Grow(GetPixelAdjustedRect(), Overflow); float eased = goal == 1 ? 1 - (1 - Reveal) * (1 - Reveal) : Reveal;
            Quad(vh, r, color, new Vector4(eased, Seed, r.width / Mathf.Max(1, r.height), (int)Style), new Vector4(Roughness, Dryness, Boil, 0));
        }
    }
}
