using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.TextCore.Text;
using UnityEngine.UIElements;

namespace NOX.RWRs.NuRWR;

class ScopeDisplay : VisualElement
{
    float Size = 300;
    float BoxSize = 310;
    public float ScopeSize
    {
        set
        {
            Size = value;
            BoxSize = Size+10;
            style.width = BoxSize;
            style.height = BoxSize;
        }
        get => Size;
    }
    public ScopeDisplay() : base()
    {
        generateVisualContent += Draw;
    }

    List<ContactDisplay> Contacts = [];

    const float Rad = Mathf.PI/180;
    public void AddContact(string disp, Vector2 pos)
    {
        var con = new ContactDisplay(this, disp);
        Vector2 xy_base = new Vector2(Mathf.Sin(pos.y*Rad), -Mathf.Cos(pos.y*Rad));
        var OffsetPos = xy_base*(pos.x+30);
        con.RWRPos = pos;
        Add(con);
        Contacts.Add(con);
        con.style.top = (BoxSize/2)-15;
        con.style.left = (BoxSize/2)-15;
        con.style.translate = new Translate(OffsetPos.x, OffsetPos.y);
        MarkDirtyRepaint();
    }

    Painter2D? Ctx = null;

    Vector2 RadialPoint(Vector2 center, float ang, float dist)
    {
        return center+(new Vector2(Mathf.Sin(ang), -Mathf.Cos(ang))*dist);
    }

    void Draw(MeshGenerationContext _ctx)
    {
        Ctx = _ctx.painter2D;
        var center = new Vector2(BoxSize/2, BoxSize/2);
        Ctx.fillColor = new Color(0, 0, 0, .5f);
        Ctx.strokeColor = new Color(PlayerSettings.hudColorR,PlayerSettings.hudColorG,PlayerSettings.hudColorB);
        Ctx.BeginPath();
        Ctx.Arc(center, Size/2, Angle.Degrees(0), Angle.Degrees(360));
        Ctx.Fill();
        Ctx.MoveTo(center+new Vector2(0, 10));
        Ctx.LineTo(center-new Vector2(0, 10));
        Ctx.MoveTo(center+new Vector2(10, 0));
        Ctx.LineTo(center-new Vector2(10, 0));
        Ctx.Stroke();
        Ctx.BeginPath();
        Ctx.Arc(center, 15, Angle.Degrees(0), Angle.Degrees(360));
        Ctx.Stroke();
        foreach (var con in Contacts)
        {
            Ctx.strokeColor = con.style.color.value;
            var pos = con.RWRPos;
            float ang = pos.y*Rad;
            Vector2 xy_base = new Vector2(Mathf.Sin(ang), -Mathf.Cos(ang));
            var StartPos = xy_base*15;
            var OffsetPos = xy_base*(pos.x+15);
            var AbsPos = OffsetPos + center;
            //con.style.bottom = AbsPos.y;
            //con.style.left = AbsPos.x;
            Ctx.BeginPath();
            Ctx.MoveTo(center+StartPos);
            //Ctx.LineTo(AbsPos);
            float rem = pos.x;
            float offset = 15;
            bool mark = false;
            while (rem > 0)
            {
                float amt = Mathf.Min(rem, 10);
                var point = RadialPoint(center, ang, offset);
                if (mark) Ctx.LineTo(point);
                else Ctx.MoveTo(point);
                rem -= amt;
                offset += amt;
                mark = !mark;
            }
            Ctx.Stroke();
        }
    }
}