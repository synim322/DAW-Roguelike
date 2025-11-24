using UnityEngine;

/// <summary>
/// Kick & Snare Focus:
/// - Увеличивает очки за Kick и Snare;
/// - Снижает очки за Hat и Bass.
/// Mixed-плагин, меняет приоритет дорожек в базовом Groove.
/// </summary>
[CreateAssetMenu(
    menuName = "DAW/Plugins/Kick & Snare Focus",
    fileName = "KickSnareFocusPlugin")]
public class KickSnareFocusPlugin : RunPluginDefinition
{
    [Header("Effect Settings")]
    [Tooltip("Extra points added to Kick per active step.")]
    public int extraKickPoints = 5;

    [Tooltip("Extra points added to Snare per active step.")]
    public int extraSnarePoints = 5;

    [Tooltip("Multiplier for Hat points.")]
    [Range(0.2f, 1f)]
    public float hatPointsMultiplier = 0.5f;

    [Tooltip("Multiplier for Bass points.")]
    [Range(0.2f, 1f)]
    public float bassPointsMultiplier = 0.7f;

    private void OnEnable()
    {
        pluginName = "Kick & Snare Focus";
        description =
            "Kicks and snares score higher.";
        isPositive = true;
        isNegative = true;
    }

    public override void Apply(
        GrooveScoreManager groove,
        SequencerPlayer sequencer,
        PatternController pattern)
    {
        if (groove == null) return;

        groove.kickPoints += extraKickPoints;
        groove.snarePoints += extraSnarePoints;
        groove.hatPoints = Mathf.RoundToInt(groove.hatPoints * hatPointsMultiplier);
        groove.bassPoints = Mathf.RoundToInt(groove.bassPoints * bassPointsMultiplier);

        Debug.Log($"[Plugin] {pluginName}: kick+={extraKickPoints}, snare+={extraSnarePoints}, " +
                  $"hat x{hatPointsMultiplier}, bass x{bassPointsMultiplier}");
    }
}
