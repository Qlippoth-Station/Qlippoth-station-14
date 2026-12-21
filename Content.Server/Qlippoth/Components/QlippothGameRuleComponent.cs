namespace Content.Server.Qlippoth.Components;

[RegisterComponent, Access(typeof(Systems.QlippothGameRuleSystem), typeof(Systems.ContainmentDimensionSystem))]
public sealed partial class QlippothGameRuleComponent : Component
{
    [DataField("preparationTime")]
    public TimeSpan PreparationTime = TimeSpan.FromMinutes(10);

    [DataField("waveIntervalMin")]
    public TimeSpan WaveIntervalMin = TimeSpan.FromMinutes(10);

    [DataField("waveIntervalMax")]
    public TimeSpan WaveIntervalMax = TimeSpan.FromMinutes(15);

    [DataField("wavesPerPhase")]
    public int WavesPerPhase = 2;

    public TimeSpan NextWaveAt;
    public int WavesSpawned;
    public int TotalContainmentBreaches;
    public int TotalSecuredQlippoths;
    public int TotalResearchNodesUnlocked;
    public TimeSpan LockdownStartedAt;
    public TimeSpan TotalLockdownDuration;
}
