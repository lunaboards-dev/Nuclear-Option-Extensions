using System;
using System.Collections;
using System.Collections.Generic;
using System.Numerics;
using System.Reflection;
using System.Runtime.CompilerServices;
using BepInEx;
using BepInEx.Bootstrap;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using NOX.Hooks;
using NOX.Manager;
using NOX.RWRs;
using NOX.Scripting;
using NuclearOption.Networking;
using Steamworks;
using UnityEngine;
using UnityEngine.UI;

namespace NOX;

[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
public class Plugin : BaseUnityPlugin
{
    internal static new ManualLogSource Logger;
    internal static new ManualLogSource LuaLogger;
    internal static List<ulong> Friends = [];
    internal static Dictionary<ulong, PersistentID> FriendsAircraft = [];
    private Harmony _harmony;
    public static bool PlayerJammed;
    public static Font font;
    public static Unit LocalUnit;
    public static NOM manager;

    #region Config keys

    internal static bool Squads => EnableSquadMarker.Value;
    internal static bool RWR => EnableRWRHud.Value;
    internal static bool FriendsMenu => EnableFriendsMenu.Value;

    internal static ConfigEntry<bool> EnableSquadMarker;
    internal static ConfigEntry<bool> EnableRWRHud;
    internal static ConfigEntry<bool> EnableFriendsMenu;
    internal static ConfigEntry<bool> EnableExperimentalFeatures;
    //internal static ConfigEntry<bool> LoadExternal;
    internal static ConfigEntry<string> LoadExternalChallenge;
    internal static bool LoadExternalVerify => LoadExternalChallenge.Value.Trim().ToLower() == "richard nixon";
    
    internal static ConfigEntry<Color> SquadColor;
    internal static ConfigEntry<int> FontSize;
    internal static ConfigEntry<float> NameOffset;
    internal static ConfigEntry<Color> RWRColor;
    internal static ConfigEntry<float> RWROffsetX;
    internal static ConfigEntry<float> RWROffsetY;
    internal static ConfigEntry<float> RWRScaling;
    internal static ConfigEntry<int> HTTPPort;

    #endregion Config keys


    internal static Plugin Instance;

    private void Awake()
    {
        Instance = this;
        // Plugin startup logic
        Logger = base.Logger;
        LuaLogger = BepInEx.Logging.Logger.CreateLogSource("NOX.Scripting");

        EnableSquadMarker = Config.Bind("Features", "Enable squad marker", true);
        EnableRWRHud = Config.Bind("Features", "Enable RWR HUD element", true);
        EnableFriendsMenu = Config.Bind("Features", "Enable join friends menu", true);
        //LoadExternal = Config.Bind("Features", "Load external assets", false, "WARNING: This may break if installed from a mod manager");
        LoadExternalChallenge = Config.Bind("Features", "Load external assets (Challenge)", "FIGURE OUT THE VALUE FROM THE README", "WARNING: This may break if installed from a mod manager");
        EnableExperimentalFeatures = Config.Bind("Features", "Enable experimental features", true, "NOTE: This won't do anything if you're not a beta tester.");

        SquadColor = Config.Bind("Colors", "Squad Color", Color.green);
        RWRColor = Config.Bind("Colors", "RWR Color", Color.green);
        FontSize = Config.Bind("Labels", "Player Name Font Size", 14);
        NameOffset = Config.Bind("Labels", "Player Name Offset", 5f);
        RWROffsetX = Config.Bind("Position", "RWR Offset X", 5f);
        RWROffsetY = Config.Bind("Position", "RWR Offset Y", 0f);
        RWRScaling = Config.Bind("Position", "RWR Distance Scale (km)", 50f);
        LoadColorConfig();
        _harmony = new Harmony(MyPluginInfo.PLUGIN_GUID);
        _harmony.PatchAll();

        WineDetect.detect();

        Logger.LogInfo($"Plugin {MyPluginInfo.PLUGIN_GUID} is loaded!");
        if (WineDetect.is_wine())
        {
            Logger.LogWarning($"Running on WINE version {WineDetect.wine_get_version()}");
            Logger.LogInfo($"Plugin REAL path: {WineDetect.wine_get_unix_file_name(Paths.PluginPath)}");
        }
        if (!SevenZip.CheckFor7z())
            Logger.LogWarning("7zip is NOT detected, Mod Manager functionality won't be available.");
        else
            Logger.LogInfo("7zip found.");
        try
        {
            // idk sometime i had this works
            SteamInit.DoSteamInit();
        } catch (Exception)
        {
            Logger.LogWarning("Steam API not initalized yet, retrying on hook...");
        }
        Resources.Init();
        AudioManager.Build();
        ScriptEnv.Setup();
        RWRs.Loader.LoadNOXConfigs();

        // FUN FACT: WE CAN JUST TELL COMBATHUD TO RUN THIS
        CombatHUD.onSetAircraft += CombatHudSetAircraft;
    }

    static void CombatHudSetAircraft(CombatHUD hud)
    {
        Plugin.LocalUnit = hud.aircraft;
        Plugin.Logger.LogInfo($"Aircraft set to: {Plugin.LocalUnit}");
        if (Plugin.RWR) {
            RWRHud.Instance?.Reset();
            RWRHelper.RegisterRWREvents();
        }
        UI.HUDMarker.ClearLabels();
    }

    internal static List<ConfigEntry<Color>> PlayerColors = [];
    static readonly Color[] DefaultColors = [
        Color.green,
        Color.cyan,
        Color.magenta,
        Color.yellow,
        new Color(1, .3f, 0),
        new Color(.2f, 0, 1)
    ];

    void LoadColorConfig()
    {
        for (int i = 0; i < 6; ++i)
        {
            PlayerColors.Add(Config.Bind("Squad", $"Squad Color {i+1}", DefaultColors[i]));
        }
    }

    // quick and dirty hooks
    void Start()
    {
        manager = new NOM();
    }
    
}
