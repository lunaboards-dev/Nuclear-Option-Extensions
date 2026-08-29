using System;
using NOX.UI.UITK;
using UnityEngine;
using UnityEngine.UIElements;

namespace NOX.RWRs.NuRWR;

class ContactDisplay : CustomElement
{
    ScopeDisplay Parent;
    TextElement label;
    float[] FontSizes = [26, 22, 16, 10];
    public byte LineType = 1;
    public Vector2 RWRPos = new(0, 100); // actually bearing/distance
    public float Elevation = 1;
    public ContactDisplay(ScopeDisplay scope, string disp) : base()
    {
        RespectColor = true;
        Parent = scope;
        style.width = 30;
        style.height = 30;
        style.position = Position.Absolute;
        style.color = Color.green;
        style.justifyContent = Justify.Center;
        style.alignContent = Align.Center;
        //style.translate = new Translate(-20, -20);
        label = new TextElement()
        {
            text = disp,
            style =
            {
                fontSize = FontSizes[Math.Clamp(disp.Length-1, 0, 3)],
                unityTextAlign = TextAnchor.MiddleCenter,
            }
        };
        
        label.AddToClassList("contact-text");
        Add(label);
    }

    protected override void Draw(MeshGenerationContext ctx)
    {
        Plugin.Logger.LogDebug("Drawn");
        base.Draw(ctx);
        var center = new Vector2(15, 15);
        Ctx.BeginPath();
        if (Elevation == 0)
            Ctx.Arc(center, 15, Angle.Degrees(0), Angle.Degrees(360));
        else if (Elevation > 0)
            Ctx.Arc(center, 15, Angle.Degrees(-180), Angle.Degrees(0));
        else if (Elevation < 0)
            Ctx.Arc(center, 15, Angle.Degrees(0), Angle.Degrees(180));
        Ctx.Stroke();
    }
}