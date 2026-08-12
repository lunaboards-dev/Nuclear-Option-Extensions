using System;
using HarmonyLib;
using NOX.RWRs;

namespace NOX.Hooks;

[HarmonyPatch(typeof(FlightHud), "ResetAircraft")]
public class ResetAircraft
{
    static void Postfix() {
        
    }
}
