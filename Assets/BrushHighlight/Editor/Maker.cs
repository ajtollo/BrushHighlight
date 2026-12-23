using BrushHighlight.Demo;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static BrushHighlight.EditorTools.Kit;

namespace BrushHighlight.EditorTools
{
    static class Maker
    {
        public static void Make()
        {
            Cam.backgroundColor = Hex("1F5C57"); Color ink = Hex("2A1D1A"), paper = Hex("F7ECD2"), red = Hex("D8402F");
            var demo = new GameObject("Demo").AddComponent<RamenMenu>(); var c = UI;
            Box(c, "shadow", 14, -14, 1180, 960, new Color(0, 0, 0, 0.25f), Round, true); var sheet = Box(c, "order sheet", 0, 0, 1180, 960, paper, Round, true).transform; var dark = new System.Collections.Generic.List<Graphic>(); var accent = new System.Collections.Generic.List<Graphic>(); demo.Cam = Cam; demo.Sheet = sheet.GetComponent<Image>();
            dark.Add(Label(sheet, "Night Owl Ramen", 0, 385, 1000, 130, 104, ink)); accent.Add(Mark(sheet, BrushStyle.Underline, 0, 372, 700, 110, red, 3));
            string[] names = { "Smoky miso", "Black garlic", "Spicy sesame", "Yuzu salt", "Mushroom" }; int[] price = { 12, 13, 14, 12, 11 }; string[] cols = { "D8402F", "2A1D1A", "E07B1F", "2F8F83", "7A4E9E" };
            demo.Dishes = new Button[5]; demo.Rings = new BrushMark[5]; demo.Prices = price;
            for (int i = 0; i < 5; i++)
            {
                float y = 225 - i * 112; var hit = Box(sheet, names[i], -110, y, 640, 96, Color.clear); hit.raycastTarget = true; var b = hit.gameObject.AddComponent<Button>(); b.transition = Selectable.Transition.None;
                var m = Mark(hit.transform, BrushStyle.Stroke, 0, 0, 640, 92, Hex(cols[i]), i * 2.3f + 1); m.Reveal = 0;
                var t = Label(hit.transform, names[i], 0, 0, 560, 92, 62, ink); var bb = hit.gameObject.AddComponent<BrushButton>(); bb.Mark = m; bb.Label = t; bb.Normal = ink; bb.Chosen = paper;
                dark.Add(Label(sheet, price[i].ToString(), 380, y, 120, 92, 62, ink)); demo.Rings[i] = Mark(sheet, BrushStyle.Circle, 380, y, 130, 92, red, i + 1); demo.Rings[i].Reveal = 0; accent.Add(demo.Rings[i]); demo.Dishes[i] = b;
            }
            demo.Cross = Mark(sheet, BrushStyle.Scribble, -110, -223, 360, 62, new Color(ink.r, ink.g, ink.b, 0.85f), 4); demo.Dishes[4].interactable = false;
            Label(sheet, "sold out", 200, -223, 220, 60, 38, red).transform.localEulerAngles = new Vector3(0, 0, 8);
            demo.Total = Label(sheet, "Pick a bowl", -180, -390, 520, 100, 70, ink); demo.TotalLine = Mark(sheet, BrushStyle.Underline, -180, -400, 420, 100, red, 6); demo.TotalLine.Reveal = 0; dark.Add(demo.Total); accent.Add(demo.TotalLine); dark.Add(demo.Cross);
            var o = Box(sheet, "order", 300, -390, 340, 110, Color.clear); o.raycastTarget = true; demo.Order = o.gameObject.AddComponent<Button>(); demo.Order.transition = Selectable.Transition.None;
            var om = Mark(o.transform, BrushStyle.Stroke, 0, 0, 340, 108, red, 8); om.Reveal = 0; var ol = Label(o.transform, "Order", 0, 0, 300, 100, 70, red); var ob = o.gameObject.AddComponent<BrushButton>(); ob.Mark = om; ob.Label = ol; ob.Normal = red; ob.Chosen = paper; accent.Add(om);
            demo.Look = Btn(c, "Look: Paint", 775, -470, 330, 90, Hex("FFFFFF"), Hex("1B1F3B"), 40); demo.LookName = demo.Look.GetComponentInChildren<TMP_Text>(); demo.Dark = dark.ToArray(); demo.Accent = accent.ToArray();
        }
        static BrushMark Mark(Transform p, BrushStyle s, float x, float y, float w, float h, Color c, float seed) { var m = Add<BrushMark>(p, s + " mark", x, y, w, h); m.Style = s; m.color = c; m.Seed = seed; m.raycastTarget = false; return m; }
    }
}
