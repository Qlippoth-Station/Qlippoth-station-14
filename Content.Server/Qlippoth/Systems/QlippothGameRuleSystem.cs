using Content.Server.Chat.Systems;
using Content.Server.GameTicking.Rules;
using Content.Server.Qlippoth.Components;
using Content.Server.GameTicking;
using Content.Shared.GameTicking.Components;
using Content.Shared.Qlippoth;
using Robust.Shared.Random;

namespace Content.Server.Qlippoth.Systems;

public sealed partial class QlippothGameRuleSystem : GameRuleSystem<QlippothGameRuleComponent>
{
    [Dependency] private ChatSystem _chat = default!;
    [Dependency] private QGateSystem _gates = default!;
    [Dependency] private IRobustRandom _random = default!;

    protected override void Started(EntityUid uid, QlippothGameRuleComponent component, GameRuleComponent gameRule, GameRuleStartedEvent args)
    {
        component.WavesSpawned = 0;
        component.TotalContainmentBreaches = 0;
        component.TotalSecuredQlippoths = 0;
        component.TotalResearchNodesUnlocked = 0;
        component.LockdownStartedAt = TimeSpan.Zero;
        component.TotalLockdownDuration = TimeSpan.Zero;
        component.NextWaveAt = Timing.CurTime + component.PreparationTime;
        _chat.DispatchGlobalAnnouncement(
            Loc.GetString("qlippoth-round-preparation-announcement", ("minutes", (int) component.PreparationTime.TotalMinutes)),
            "CentCom Dimensional Monitoring",
            playSound: true);
    }

    protected override void ActiveTick(EntityUid uid, QlippothGameRuleComponent component, GameRuleComponent gameRule, float frameTime)
    {
        if (Timing.CurTime < component.NextWaveAt)
            return;

        var phase = (QGatePhase) Math.Min(5, 1 + component.WavesSpawned / Math.Max(1, component.WavesPerPhase));
        if (_gates.TrySpawnGate(phase))
        {
            component.WavesSpawned++;
            _chat.DispatchGlobalAnnouncement(
                Loc.GetString("qlippoth-wave-announcement", ("wave", component.WavesSpawned), ("phase", _gates.GetPhaseName(phase))),
                "CentCom Dimensional Monitoring",
                playSound: true);
        }

        var min = component.WaveIntervalMin <= component.WaveIntervalMax
            ? component.WaveIntervalMin
            : component.WaveIntervalMax;
        var max = component.WaveIntervalMin >= component.WaveIntervalMax
            ? component.WaveIntervalMin
            : component.WaveIntervalMax;
        component.NextWaveAt = Timing.CurTime + (min == max
            ? min
            : min + TimeSpan.FromSeconds(_random.NextDouble() * (max - min).TotalSeconds));
    }

    protected override void AppendRoundEndText(EntityUid uid,
        QlippothGameRuleComponent component,
        GameRuleComponent gameRule,
        ref RoundEndTextAppendEvent args)
    {
        args.AddLine(Loc.GetString("qlippoth-round-end-title"));
        args.AddLine(Loc.GetString("qlippoth-round-end-waves", ("count", component.WavesSpawned)));
        args.AddLine(Loc.GetString("qlippoth-round-end-breaches", ("count", component.TotalContainmentBreaches)));
        args.AddLine(Loc.GetString("qlippoth-round-end-secured", ("count", component.TotalSecuredQlippoths)));
        args.AddLine(Loc.GetString("qlippoth-round-end-research", ("count", component.TotalResearchNodesUnlocked)));
        var lockdownDuration = component.TotalLockdownDuration;
        if (component.LockdownStartedAt > TimeSpan.Zero)
            lockdownDuration += Timing.CurTime - component.LockdownStartedAt;
        args.AddLine(Loc.GetString("qlippoth-round-end-lockdown",
            ("minutes", (int) lockdownDuration.TotalMinutes),
            ("seconds", lockdownDuration.Seconds)));
    }
}
