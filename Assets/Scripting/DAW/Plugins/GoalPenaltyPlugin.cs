using UnityEngine;

[CreateAssetMenu(
    menuName = "DAW/Plugins/Goal Penalty",
    fileName = "GoalPenaltyPlugin")]
public class GoalPenaltyPlugin : RunPluginDefinition
{
    [Header("Настройки эффекта")]
    [Tooltip("На сколько увеличить baseGoal и текущий goal (сложнее добираться).")]
    public int flatGoalIncrease = 300;

    public override void Apply(
        GrooveScoreManager groove,
        SequencerPlayer sequencer,
        PatternController pattern)
    {
        if (groove == null) return;

        groove.baseGoal += flatGoalIncrease;
        groove.goal += flatGoalIncrease;

        isNegative = true;

        Debug.Log($"[Plugin] {pluginName}: goal увеличен на {flatGoalIncrease}. " +
                  $"baseGoal={groove.baseGoal}, goal={groove.goal}");
    }
}
