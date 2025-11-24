using UnityEngine;

/// <summary>
/// Groove Surge:
/// - Увеличивает глобальный множитель очков difficultyMultiplier;
/// - Поднимает максимальный множитель комбо.
/// Чистый бафф, но делает игру более "взрывной".
/// </summary>
[CreateAssetMenu(
    menuName = "DAW/Plugins/Groove Surge",
    fileName = "GrooveSurgePlugin")]
public class GrooveSurgePlugin : RunPluginDefinition
{
    [Header("Effect Settings")]
    [Tooltip("Additional difficulty multiplier applied to all score gains.")]
    public float extraDifficultyMultiplier = 0.5f;

    [Tooltip("Additional max combo multiplier.")]
    public float extraMaxComboMultiplier = 1.0f;

    private void OnEnable()
    {
        pluginName = "Groove Surge";
        description =
            "Global score and combo boost.";
        isPositive = true;
        isNegative = false;
    }

    public override void Apply(
        GrooveScoreManager groove,
        SequencerPlayer sequencer,
        PatternController pattern)
    {
        if (groove == null) return;

        groove.difficultyMultiplier += extraDifficultyMultiplier;
        groove.maxComboMultiplier += extraMaxComboMultiplier;

        Debug.Log($"[Plugin] {pluginName}: difficultyMultiplier = {groove.difficultyMultiplier}, " +
                  $"maxComboMultiplier = {groove.maxComboMultiplier}");
    }
}
