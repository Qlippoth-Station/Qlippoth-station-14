using Content.Server.Administration;
using Content.Server.Qlippoth.Systems;
using Content.Shared.Administration;
using Content.Shared.Qlippoth.Components;
using Robust.Shared.Console;
using Robust.Shared.Map;

namespace Content.Server.Qlippoth.Commands;

[AdminCommand(AdminFlags.Debug)]
public sealed partial class QGateBreachCommand : IConsoleCommand
{
    [Dependency] private IEntityManager _entities = default!;
    [Dependency] private IEntitySystemManager _systems = default!;

    public string Command => "qgate_breach";
    public string Description => "Instantly breaches the nearest active Q-Gate.";
    public string Help => "qgate_breach [all]";

    public void Execute(IConsoleShell shell, string argStr, string[] args)
    {
        if (args.Length > 1 || (args.Length == 1 && args[0] != "all"))
        {
            shell.WriteError($"Usage: {Help}");
            return;
        }

        var gateSystem = _systems.GetEntitySystem<QGateSystem>();
        if (args.Length == 1)
        {
            var breached = 0;
            var gates = _entities.EntityQueryEnumerator<QGateComponent>();
            while (gates.MoveNext(out var gateUid, out var gate))
            {
                if (gate.IsBreached || gate.IsCleared)
                    continue;

                gateSystem.TriggerBreach(gateUid, gate);
                breached++;
            }

            shell.WriteLine($"Breached {breached} active Q-Gate(s).");
            return;
        }

        if (shell.Player?.AttachedEntity is not { Valid: true } player)
        {
            shell.WriteError("Run this command as a player or use 'qgate_breach all'.");
            return;
        }

        var playerTransform = _entities.GetComponent<TransformComponent>(player);
        EntityUid? nearestGate = null;
        var nearestDistance = float.MaxValue;
        var gatesOnMap = _entities.EntityQueryEnumerator<QGateComponent, TransformComponent>();
        while (gatesOnMap.MoveNext(out var gateUid, out var gate, out var gateTransform))
        {
            if (gate.IsBreached || gate.IsCleared || gateTransform.MapID != playerTransform.MapID)
                continue;

            var distance = (gateTransform.WorldPosition - playerTransform.WorldPosition).LengthSquared();
            if (distance >= nearestDistance)
                continue;

            nearestDistance = distance;
            nearestGate = gateUid;
        }

        if (nearestGate is not { } target || !_entities.TryGetComponent<QGateComponent>(target, out var targetGate))
        {
            shell.WriteError("No active Q-Gate found on your map.");
            return;
        }

        gateSystem.TriggerBreach(target, targetGate);
        shell.WriteLine("Breached the nearest active Q-Gate.");
    }

    public CompletionResult GetCompletion(IConsoleShell shell, string[] args)
    {
        return args.Length == 1
            ? CompletionResult.FromHintOptions(new[] { "all" }, "target")
            : CompletionResult.Empty;
    }
}
