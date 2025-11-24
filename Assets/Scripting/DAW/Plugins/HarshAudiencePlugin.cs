using UnityEngine;

/// <summary>
/// Harsh Audience:
/// - Увеличивает текущую цель goal;
/// - Увеличивает baseGoal и goalIncrementBase, так что будущие уровни растут быстрее.
/// Чистый дебафф.
/// </summary>
[CreateAssetMenu(
    menuName = "DAW/Plugins/Harsh Audience",
    fileName = "HarshAudiencePlugin")]
public class HarshAudiencePlugin : RunPluginDefinition
{
    [Header("Effect Settings")]
    [Tooltip("Flat increase added to current goal.")]
    public int currentGoalIncrease = 300;

    [Tooltip("Additional increase applied to baseGoal.")]
    public int baseGoalIncrease = 300;

    [Tooltip("Additional increase added to goalIncrementBase for future levels.")]
    public int goalIncrementIncrease = 50;

    private void OnEnable()
    {
        pluginName = "Harsh Audience";
        description =
            "Goal grows harder each level.";
        isPositive = false;
        isNegative = true;
    }

    public override void Apply(
        GrooveScoreManager groove,
        SequencerPlayer sequencer,
        PatternController pattern)
    {
        if (groove == null) return;

        groove.goal += Mathf.Abs(currentGoalIncrease);
        groove.baseGoal += Mathf.Abs(baseGoalIncrease);
        groove.goalIncrementBase += Mathf.Abs(goalIncrementIncrease);

        Debug.Log($"[Plugin] {pluginName}: goal += {currentGoalIncrease}, baseGoal += {baseGoalIncrease}, " +
                  $"goalIncrementBase += {goalIncrementIncrease}");
    }
}
