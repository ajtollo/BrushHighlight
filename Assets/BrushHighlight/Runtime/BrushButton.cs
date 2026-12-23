using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BrushHighlight
{
    /// Put this on any Button, Toggle or other Selectable. It paints the mark on hover or selection, and squashes on press.
    [AddComponentMenu("UI/Effects/Brush Button")]
    public class BrushButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler, ISelectHandler, IDeselectHandler, ISubmitHandler
    {
        public BrushMark Mark; [Tooltip("Optional: text or icon that changes colour")] public Graphic Label;
        public Color Normal = Color.black, Chosen = Color.white; public float Grow = 1.06f;
        [Tooltip("Hovering also selects, so mouse and gamepad never highlight two at once")] public bool HoverSelects = true;
        bool on; Spring size = new Spring(1); bool held;

        void OnEnable() { on = EventSystem.current && EventSystem.current.currentSelectedGameObject == gameObject; if (Mark) Mark.Show(on, true); if (Label) Label.color = on ? Chosen : Normal; }
        void Set(bool v) { if (on == v) return; on = v; if (Mark) Mark.Show(v); if (v) size.Speed += 1.6f; }
        public void OnPointerEnter(PointerEventData e) { var s = GetComponent<Selectable>(); if (s && !s.IsInteractable()) return; if (HoverSelects && EventSystem.current) EventSystem.current.SetSelectedGameObject(gameObject); Set(true); }
        public void OnPointerExit(PointerEventData e) { if (!HoverSelects) Set(false); }
        public void OnSelect(BaseEventData e) => Set(true);
        public void OnDeselect(BaseEventData e) => Set(false);
        public void OnPointerDown(PointerEventData e) => held = true;
        public void OnPointerUp(PointerEventData e) { held = false; size.Speed += 2.5f; }
        public void OnSubmit(BaseEventData e) => size.Speed -= 4;
        void Update()
        {
            size.Goal = held ? 0.94f : on ? Grow : 1; transform.localScale = Vector3.one * size.Step(Time.unscaledDeltaTime, 420, 22);
            if (Label) Label.color = Color.Lerp(Label.color, on ? Chosen : Normal, 1 - Mathf.Exp(-Time.unscaledDeltaTime * 18));
        }
    }
}
