using UnityEngine;

/// <summary>
/// Tempo Gambler:
/// - Сильно усиливает очки за изменения BPM и StepsPerBeat;
/// - Но увеличивает текущую цель goal (сложнее победить раунд).
/// Mixed-плагин.
/// </summary>
[CreateAssetMenu(
    menuName = "DAW/Plugins/Tempo Gambler",
    fileName = "TempoGamblerPlugin")]
public class TempoGamblerPlugin : RunPluginDefinition
{
    [Header("Effect Settings")]
    [Tooltip("Multiplier for BPM change points.")]
    public float bpmPointsMultiplier = 2.0f;

    [Tooltip("Multiplier for StepsPerBeat change points.")]
    public float spbPointsMultiplier = 2.0f;

    [Tooltip("Flat increase added to current goal right now.")]
    public int currentGoalIncrease = 200;

    private void OnEnable()
    {
        pluginName = "Tempo Gambler";
        description =
            "Big rewards for tempo changes.";
        isPositive = true;
        isNegative = true;
    }

    public override void Apply(
        GrooveScoreManager groove,
        SequencerPlayer sequencer,
        PatternController pattern)
    {
        if (groove == null) return;

        groove.bpmChangePoints = Mathf.RoundToInt(groove.bpmChangePoints * bpmPointsMultiplier);
        groove.stepsPerBeatChangePoints = Mathf.RoundToInt(groove.stepsPerBeatChangePoints * spbPointsMultiplier);

        groove.goal += Mathf.Abs(currentGoalIncrease);

        Debug.Log($"[Plugin] {pluginName}: bpmPoints x{bpmPointsMultiplier}, spbPoints x{spbPointsMultiplier}, " +
                  $"goal increased by {currentGoalIncrease} -> {groove.goal}");
    }
}
