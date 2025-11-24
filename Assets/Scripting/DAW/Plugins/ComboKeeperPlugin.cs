using UnityEngine;

/// <summary>
/// Combo Keeper:
/// - Увеличивает время жизни комбо;
/// - Немного поднимает максимальный множитель.
/// Чистый бафф.
/// </summary>
[CreateAssetMenu(
    menuName = "DAW/Plugins/Combo Keeper",
    fileName = "ComboKeeperPlugin")]
public class ComboKeeperPlugin : RunPluginDefinition
{
    [Header("Effect Settings")]
    [Tooltip("Additional seconds before the combo times out.")]
    public float extraComboTimeoutSeconds = 1.5f;

    [Tooltip("Additional max combo multiplier.")]
    public float extraMaxMultiplier = 0.5f;

    private void OnEnable()
    {
        pluginName = "Combo Keeper";
        description =
            "Combo lasts much longer.";
        isPositive = true;
        isNegative = false;
    }

    public override void Apply(
        GrooveScoreManager groove,
        SequencerPlayer sequencer,
        PatternController pattern)
    {
        if (groove == null) return;

        groove.comboTimeoutSeconds += Mathf.Abs(extraComboTimeoutSeconds);
        groove.maxComboMultiplier += extraMaxMultiplier;

        Debug.Log($"[Plugin] {pluginName}: comboTimeoutSeconds = {groove.comboTimeoutSeconds}, " +
                  $"maxComboMultiplier = {groove.maxComboMultiplier}");
    }
}
