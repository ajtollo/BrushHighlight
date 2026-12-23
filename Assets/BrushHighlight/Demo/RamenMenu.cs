using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BrushHighlight.Demo
{
    /// A ramen shop order sheet. Each kind of mark has its own job.
    public class RamenMenu : MonoBehaviour, ITour
    {
        public Button[] Dishes; public BrushMark[] Rings; public int[] Prices; public TMP_Text Total; public BrushMark TotalLine; public Button Order; public BrushMark Cross; public Button Look; public TMP_Text LookName; public Camera Cam; public Image Sheet; public Graphic[] Dark, Accent;
        bool[] picked; int look; BrushMark[] rows; Color[] first;
        static Color Hex(string s) { ColorUtility.TryParseHtmlString("#" + s, out var c); return c; }
        // name, wall, paper, ink, accent, mark, one colour for every row ("" keeps each dish's own), redraws a second
        static readonly (string, string, string, string, string, BrushStyle, string, float)[] looks =
        {
            ("Paint", "1F5C57", "F7ECD2", "2A1D1A", "D8402F", BrushStyle.Stroke, "", 6), ("Highlighter", "4C6FFF", "FFFFFF", "1B1F3B", "FF4F9A", BrushStyle.Marker, "FFE94A", 0),
            ("Chalk", "3A2B22", "24352E", "F2EFE4", "FFB84C", BrushStyle.Underline, "F2EFE4", 5), ("Ink splat", "E9E4D8", "FFFFFF", "16121C", "6A2BD9", BrushStyle.Splat, "", 3), ("Neon", "05030F", "140B2E", "E9E2FF", "FF2E88", BrushStyle.Circle, "25F4EE", 9),
        };
        public void SetLook(int k)
        {
            look = k; var (n, wall, paper, ink, accent, style, mark, boil) = looks[k]; LookName.text = "Look: " + n; Cam.backgroundColor = Hex(wall); Sheet.color = Hex(paper); foreach (var g in Dark) g.color = Hex(ink); foreach (var g in Accent) g.color = Hex(accent);
            Cross.Boil = boil; for (int i = 0; i < rows.Length; i++)
            {
                rows[i].Style = style; rows[i].Boil = boil; rows[i].color = mark == "" ? first[i] : Hex(mark); rows[i].SetVerticesDirty(); var b = rows[i].GetComponentInParent<BrushButton>();
                b.Normal = Hex(ink); b.Chosen = style == BrushStyle.Marker ? Hex(ink) : style == BrushStyle.Underline ? Hex(accent) : style == BrushStyle.Circle ? Hex(mark) : Hex(paper);
            }
            var o = Order.GetComponent<BrushButton>(); o.Normal = Hex(accent); o.Chosen = Hex(paper);
        }
        void Start()
        {
            rows = new BrushMark[Dishes.Length]; first = new Color[rows.Length]; for (int i = 0; i < rows.Length; i++) { rows[i] = Dishes[i].GetComponent<BrushButton>().Mark; first[i] = rows[i].color; }
            Look.onClick.AddListener(() => SetLook((look + 1) % looks.Length)); SetLook(0);
            picked = new bool[Dishes.Length]; foreach (var r in Rings) r.Show(false, true); TotalLine.Show(false, true); Cross.Show(true, true);
            for (int i = 0; i < Dishes.Length; i++) { int k = i; Dishes[i].onClick.AddListener(() => { picked[k] = !picked[k]; Rings[k].Seed = UnityEngine.Random.value * 9; Rings[k].Show(picked[k]); Count(); }); }
            Order.onClick.AddListener(() => { for (int i = 0; i < picked.Length; i++) { picked[i] = false; Rings[i].Show(false); } Count(); Total.text = "Thank you!"; });
            Count();
        }
        void Count() { int sum = 0; for (int i = 0; i < picked.Length; i++) if (picked[i]) sum += Prices[i]; Total.text = sum == 0 ? "Pick a bowl" : "Total  " + sum; TotalLine.Show(false, true); if (sum > 0) { TotalLine.Seed++; TotalLine.Show(true); } }
        public IEnumerator Tour(Func<string, IEnumerator> shot)
        {
            void Hover(Button b) => ExecuteEvents.Execute(b.gameObject, new PointerEventData(EventSystem.current), ExecuteEvents.pointerEnterHandler);
            Hover(Dishes[0]); yield return new WaitForSecondsRealtime(0.09f); yield return shot("BrushHighlight-1-painting"); yield return new WaitForSecondsRealtime(0.5f);
            Dishes[0].onClick.Invoke(); yield return new WaitForSecondsRealtime(0.3f); Hover(Dishes[2]); Dishes[2].onClick.Invoke(); yield return new WaitForSecondsRealtime(0.6f); yield return shot("BrushHighlight-2-order");
            Hover(Order); yield return new WaitForSecondsRealtime(0.5f); Order.onClick.Invoke(); yield return new WaitForSecondsRealtime(0.5f); yield return shot("BrushHighlight-3-sent");
            for (int i = 1; i < looks.Length; i++) { SetLook(i); Dishes[1].onClick.Invoke(); Hover(Dishes[i % 4]); yield return new WaitForSecondsRealtime(0.7f); yield return shot("BrushHighlight-look-" + looks[i].Item1.Replace(" ", "-")); }
        }
    }
}
