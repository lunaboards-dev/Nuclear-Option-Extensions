using HarmonyLib;
using NOX.RWRs.NuRWR;
using NOX.UI.ModManager;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;

namespace NOX.Hooks;

[HarmonyPatch(typeof(MainMenu), "Awake")]
class MainMenuInit
{
    public static TextMeshProUGUI label;
    public static MainMenu menu;
    static void Postfix(MainMenu __instance)
    {
        menu = __instance;
        var m_menu = __instance.gameObject;
        DisplaySystem.Init(m_menu);
        var scope = new ScopeDisplay()
        {
            ScopeSize = 300
        };
        scope.style.position = Position.Absolute;
        scope.style.top = 10;
        scope.style.right = 10;
        scope.style.backgroundColor = Color.clear;
        DisplaySystem.i.Root.Add(scope);
        /* var ct = new ContactDisplay(scope, "TST");
        scope.Add(ct); */
        scope.AddContact("B81", new Vector2(80, 0));
        scope.AddContact("R9", new Vector2(40, 120));
        scope.AddContact("I", new Vector2(0, 240));

        if (!BetaTesters.LocalIsTester) return;

        var _leftpanel = menu.GetChildByName("LeftPanel");
        var _container = _leftpanel.GetChildByName("Container");

        var panel = _container.GetChildByName("MenuButtonsPanel");

        var button = GameObject.Instantiate(panel.GetChildByName("WorkshopButton"));
        button.name = "NOXModManagerButton";
        button.transform.SetParent(panel.transform, false);

        var _label = button.GetChildByName("WorkshopButtonLabel");
        _label.name = "NOXModManagerLabel";
        label = _label.GetComponent<TextMeshProUGUI>();
        label.text = "MODS";
    }
}