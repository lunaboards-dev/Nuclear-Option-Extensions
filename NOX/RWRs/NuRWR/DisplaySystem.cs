using System.Collections.Generic;
using Mono.Cecil.Cil;
using UnityEngine;
using UnityEngine.UIElements;

namespace NOX.RWRs.NuRWR;
class DisplaySystem : SceneSingleton<DisplaySystem>
{
    public static GameObject Holder;
    public static void Init(GameObject parent)
    {
        Holder = Instantiate(Plugin.LoadBundleAsset<GameObject>("Assets/NOX/NOXDisplaySystem.prefab"));
        Holder.AddComponent<DisplaySystem>();
    }

    public UIDocument Document;
    public VisualElement Root => Document.rootVisualElement;
    List<VisualElement> Ticked = [];

    protected override void Awake()
    {
        base.Awake();
        Document = GetComponent<UIDocument>();
        /* Document = gameObject.AddComponent<UIDocument>();
        var clear = new Color(0,0,0,0);
        var ps = Plugin.DefaultPS;
        Document.panelSettings = ps;
        Root.style.backgroundColor = clear; */
    }

    public void Clear()
    {
        Ticked.Clear();
        Root.Clear();
    }

    public void AddTicked(VisualElement elmt)
    {
        Root.Add(elmt);
        Ticked.Add(elmt);
    }

    public void Update()
    {
        foreach (var T in Ticked)
        {
            T.MarkDirtyRepaint();
        }
    }
}