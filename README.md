# Brush Highlight

Hand-painted marks that paint themselves in behind buttons and text.

![Brush Highlight](docs/BrushHighlight-2-order.jpg)

The demo is a ramen shop order sheet.

**[See it moving and read the guide](https://claude.ai/artifact/SzBFzU7QzjyhRjT73rabr7#brush-highlight)**

## Looks

Marks: **Stroke, Underline, Circle, Scribble, Marker, Splat**. Demo looks: Paint, Highlighter, Chalk, Ink splat, Neon.

## Use it

1. Add **UI > Effects > Brush Mark** to an empty UI object behind your label. Its colour is the normal `Color` field.
2. Put **Brush Button** on your Button and assign `Mark` and `Label`.
3. Or call `mark.Show(true)` from your own code.

**Try changing:** `Reveal`, `Roughness`, `Dryness` and `Boil` on the Brush Mark.

## Which part does what

| File | Job |
|---|---|
| `Assets/BrushHighlight/Runtime/BrushHighlight.shader` | Shader: every mark is drawn with maths, no textures |
| `Assets/BrushHighlight/Runtime/BrushMark.cs` | Motion: painting in and out |
| `Assets/BrushHighlight/Runtime/BrushButton.cs` | UI wiring: hover, selection, press |

## Get it

- **In another project:** import `Export/BrushHighlight.unitypackage`
- **Here:** open this folder in Unity and play `Assets/BrushHighlight/Demo/Demo.unity`
- **Rebuild the demo or the package:** use the **Brush Highlight** menu in Unity

## Needs

- Unity 6 with TextMesh Pro's standard files (**Window > TextMeshPro > Import TMP Essential Resources**)
- The demo also needs the Input System package
- Tested only in Unity 6000.7.1f1 with URP, on Windows

## Credits

Demo font: Bangers, SIL Open Font License (`Assets/BrushHighlight/Demo/Font`). You can delete the `Demo` and `Editor` folders; the effect doesn't need them.
