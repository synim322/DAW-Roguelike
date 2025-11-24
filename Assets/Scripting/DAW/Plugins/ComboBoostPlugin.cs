using UnityEngine;

[CreateAssetMenu(
    menuName = "DAW/Plugins/Combo Boost",
    fileName = "ComboBoostPlugin")]
public class ComboBoostPlugin : RunPluginDefinition
{
    [Header("Настройки эффекта")]
    [Tooltip("Дополнительный прирост множителя за каждый новый тип действия.")]
    public float extraComboStep = 0.1f;

    [Tooltip("Насколько увеличить максимальный множитель комбо.")]
    public float extraMaxMultiplier = 0.5f;

    public override void Apply(
        GrooveScoreManager groove,
        SequencerPlayer sequencer,
        PatternController pattern)
    {
        if (groove == null) return;

        groove.comboStepMultiplier += extraComboStep;
        groove.maxComboMultiplier += extraMaxMultiplier;

        Debug.Log($"[Plugin] {pluginName}: comboStepMultiplier = {groove.comboStepMultiplier}, " +
                  $"maxComboMultiplier = {groove.maxComboMultiplier}");
    }
}
