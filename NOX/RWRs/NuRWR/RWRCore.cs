using System;
using System.Collections.Generic;
using UnityEngine;

namespace NOX.RWRs.NuRWR;

class RWRCore
{
    public struct EmissionSource
    {
        public RWRCore Parent;
        public Unit Source;
        public RWRThreatID ID;
        public Vector3 LastPosition;
        public bool HardLock;
        public bool Detected;
    }
    Aircraft Parent;
    MissileWarning RWRSys;
    Dictionary<Unit, EmissionSource> Sources = [];
    public Dictionary<RWRThreatType, bool> ThreatFilter = [];
    public bool ShouldFilter = true;
    public HashSet<Missile> Missiles = [];
    public event Action<EmissionSource> onSourceNew;
    public event Action<EmissionSource> onSourceUpdate;
    public event Action<EmissionSource> onSourceRemove;
    public Vector2 StabLimits = Vector2.zero;

    public event Action<MissileWarning.OnMissileWarning> onMissileWarning
    {
        add => RWRSys.onMissileWarning += value;
        remove => RWRSys.onMissileWarning -= value;
    }
    public event Action<MissileWarning.OffMissileWarning> offMissileWarning
    {
        add => RWRSys.offMissileWarning += value;
        remove => RWRSys.offMissileWarning -= value;
    }
    
    public RWRCore(Aircraft ac)
    {
        Parent = ac;
        ac.onDisableUnit += Destroy;
        ac.onRadarWarning += PingHandler;
        RWRSys = ac.GetMissileWarningSystem();
        RWRSys.onMissileWarning += MissileWarning_On;
        RWRSys.offMissileWarning += MissileWarning_Off;
    }

    void DestroySource(Unit u)
    {
        Sources.Remove(u);
    }

    void AddOrUpdate(Unit unit, bool hard=false, bool detected=false)
    {
        var threat = Threats.IdentifyThreat(unit);
        if (ShouldFilter && ThreatFilter.TryGetValue(threat.Class, out bool should) && should) return;
        if (Sources.TryGetValue(unit, out EmissionSource src))
        {
            src.LastPosition = unit.GlobalPosition().AsVector3();
            src.HardLock = src.HardLock || hard;
            src.Detected = src.HardLock || detected;
            onSourceUpdate?.Invoke(src);
        } else
        {
            src = new()
            {
                Parent = this,
                Source = unit,
                LastPosition = unit.GlobalPosition().AsVector3(),
                HardLock = hard,
                ID = Threats.IdentifyThreat(unit),
                Detected = detected
            };
            Sources[unit] = src;
            unit.onDisableUnit += DestroySource;
            onSourceNew?.Invoke(src);
        }
    }

    void MissileWarning_On(MissileWarning.OnMissileWarning warn)
    {
        string seeker = warn.missile.GetSeekerType();
        if (seeker.StartsWith("SARH"))
        {
            AddOrUpdate(warn.missile.owner, true, true);
        } else if (seeker.StartsWith("ARH"))
        {
            AddOrUpdate(warn.missile, true, true);
        }
        Missiles.Add(warn.missile);
    }

    void MissileWarning_Off(MissileWarning.OffMissileWarning warn)
    {
        string seeker = warn.missile.GetSeekerType();
        EmissionSource src;
        if (Sources.TryGetValue(warn.missile, out src) || (seeker.StartsWith("SARH") && Sources.TryGetValue(warn.missile.owner, out src)))
        {
            src.HardLock = false;
            onSourceUpdate?.Invoke(src);
        }
        Missiles.Remove(warn.missile);
    }

    void PingHandler(Aircraft.OnRadarWarning warn)
    {
        AddOrUpdate(warn.emitter, false, warn.detected); // lol
    }

    void Destroy(Unit u)
    {
        Parent.onDisableUnit -= Destroy;
        Parent.onRadarWarning -= PingHandler;
        RWRSys.onMissileWarning -= MissileWarning_On;
        RWRSys.offMissileWarning -= MissileWarning_Off;
    }
}