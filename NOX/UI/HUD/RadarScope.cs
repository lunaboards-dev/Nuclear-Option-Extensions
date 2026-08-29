using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace NOX.UI.HUD;

class RadarScope : MonoBehaviour
{
    class RadarContact
    {
        public GameObject UIObject;
        RectTransform Transform;
        Image img = null;
        public Aircraft Tracked;
        public Vector2 ScopePos;

        bool TryUpdateIcon()
        {
            if (img != null) return true;
            if (SceneSingleton<DynamicMap>.i.TryGetIcon(Tracked, out UnitMapIcon icon))
            {
                img = UIObject.AddComponent<Image>();
                Transform = UIObject.GetComponent<RectTransform>();
                img.sprite = icon.iconImage.sprite;
            }
            return false;
        }

        public RadarContact(Aircraft u, Transform parent)
        {
            UIObject = new("NOXRadarContact");
            Tracked = u;
            TryUpdateIcon();
        }

        public void UpdatePos()
        {
            
        }

        public void Update()
        {
            UpdatePos();
            TryUpdateIcon();
        }

        public void Lock()
        {
            SceneSingleton<DynamicMap>.i.SelectIcon(Tracked);
        }
    }

    class RadarCursor : MonoBehaviour
    {
        Vector2 CurPos;
        public RadarScope Parent;
        public Image curIcon;

        void Update()
        {
            
        }

        (RadarContact, double) FindNearest()
        {
            RadarContact c = null;
            double distance = double.PositiveInfinity;
            foreach (var conpair in Parent.Contacts)
            {
                var con = conpair.Value;
                double sdist = Vector2.SqrMagnitude(con.ScopePos-CurPos);
                if (sdist < distance)
                {
                    c = con;
                    distance = sdist;
                }
            }
            return (c, Math.Sqrt(distance));
        }
    }

    Dictionary<Unit, RadarContact> Contacts;
    Image Background;
}