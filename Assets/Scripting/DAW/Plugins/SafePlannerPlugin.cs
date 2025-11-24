using UnityEngine;

/// <summary>
/// Safe Planner:
/// - Даёт больше сейвов в раунде;
/// - Но снижает количество очков за каждое действие.
/// Mixed-плагин.
/// </summary>
[CreateAssetMenu(
    menuName = "DAW/Plugins/Safe Planner",
    fileName = "SafePlannerPlugin")]
public class SafePlannerPlugin : RunPluginDefinition
{
    [Header("Effect Settings")]
    [Tooltip("How many extra saves per round you gain.")]
    public int extraSavesPerRound = 3;

    [Tooltip("Multiplier applied to all action point values (0.0-1.0).")]
    [Range(0.3f, 1f)]
    public float actionPointsMultiplier = 0.75f;

    private void OnEnable()
    {
        pluginName = "Safe Planner";
        description =
            "More saves, weaker actions.";
        isPositive = true;
        isNegative = true;
    }

    public override void Apply(
        GrooveScoreManager groove,
        SequencerPlayer sequencer,
        PatternController pattern)
    {
        if (groove == null) return;

        groove.savesPerRound = Mathf.Max(1, groove.savesPerRound + Mathf.Abs(extraSavesPerRound));

        groove.stepEditPoints = Mathf.RoundToInt(groove.stepEditPoints * actionPointsMultiplier);
        groove.volumeChangePoints = Mathf.RoundToInt(groove.volumeChangePoints * actionPointsMultiplier);
        groove.muteTogglePoints = Mathf.RoundToInt(groove.muteTogglePoints * actionPointsMultiplier);
        groove.bpmChangePoints = Mathf.RoundToInt(groove.bpmChangePoints * actionPointsMultiplier);
        groove.stepsPerBeatChangePoints = Mathf.RoundToInt(groove.stepsPerBeatChangePoints * actionPointsMultiplier);

        Debug.Log($"[Plugin] {pluginName}: savesPerRound = {groove.savesPerRound}, " +
                  $"action points scaled by {actionPointsMultiplier}");
    }
}
