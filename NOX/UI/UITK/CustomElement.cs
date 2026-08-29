using UnityEngine.UIElements;

namespace NOX.UI.UITK;

abstract class CustomElement : VisualElement
{
    protected Painter2D Ctx;
    protected bool RespectColor = false;
    protected bool RespectBackgroundColor = false;

    protected CustomElement() : base()
    {
        generateVisualContent += Draw;
    }
    virtual protected void Draw(MeshGenerationContext ctx)
    {
        Ctx = ctx.painter2D;
        if (RespectColor) Ctx.strokeColor = style.color.value;
        if (RespectBackgroundColor) Ctx.fillColor = style.backgroundColor.value;
    }
}