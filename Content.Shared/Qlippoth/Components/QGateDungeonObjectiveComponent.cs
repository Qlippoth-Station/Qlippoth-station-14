using Robust.Shared.GameStates;
using Content.Shared.Qlippoth;

namespace Content.Shared.Qlippoth.Components;

[RegisterComponent, NetworkedComponent, AutoGenerateComponentState]
public sealed partial class QGateDungeonObjectiveComponent : Component
{
    [DataField("objectiveType"), AutoNetworkedField]
    public QGateObjectiveType ObjectiveType { get; set; }

    [AutoNetworkedField]
    public EntityUid Gate { get; set; } = EntityUid.Invalid;

    [AutoNetworkedField]
    public bool Completed { get; set; }

    [DataField("requiredInteractions"), AutoNetworkedField]
    public int RequiredInteractions { get; set; } = 1;

    [DataField("timeLimit"), AutoNetworkedField]
    public TimeSpan TimeLimit { get; set; }

    [AutoNetworkedField]
    public TimeSpan StartedAt { get; set; }

    [AutoNetworkedField]
    public int InteractionsCompleted { get; set; }

    [DataField("actions")]
    public List<QGateObjectiveAction> Actions { get; set; } = new();
}
