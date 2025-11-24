using UnityEngine;

/// <summary>
/// Action Junkie:
/// - Каждое действие (step edit / volume / mute / tempo) даёт больше очков;
/// - Но доступно меньше сейвов на раунд.
/// Mixed-плагин: и бафф, и дебафф.
/// </summary>
[CreateAssetMenu(
    menuName = "DAW/Plugins/Action Junkie",
    fileName = "ActionJunkiePlugin")]
public class ActionJunkiePlugin : RunPluginDefinition
{
    [Header("Effect Settings")]
    [Tooltip("How many extra points each step edit gives.")]
    public int extraStepEditPoints = 3;

    [Tooltip("How many extra points each volume change gives.")]
    public int extraVolumePoints = 1;

    [Tooltip("How many extra points each mute toggle gives.")]
    public int extraMutePoints = 1;

    [Tooltip("How many extra points each BPM change gives.")]
    public int extraBpmPoints = 1;

    [Tooltip("How many extra points each StepsPerBeat change gives.")]
    public int extraSpbPoints = 1;

    [Tooltip("How many saves per round are removed.")]
    public int savesPenalty = 2;

    private void OnEnable()
    {
        // Значения по умолчанию для инспектора
        pluginName = "Action Junkie";
        description =
            "Big points for every edit.";
        isPositive = true;
        isNegative = true;
    }

    public override void Apply(
        GrooveScoreManager groove,
        SequencerPlayer sequencer,
        PatternController pattern)
    {
        if (groove == null) return;

        groove.stepEditPoints += extraStepEditPoints;
        groove.volumeChangePoints += extraVolumePoints;
        groove.muteTogglePoints += extraMutePoints;
        groove.bpmChangePoints += extraBpmPoints;
        groove.stepsPerBeatChangePoints += extraSpbPoints;

        groove.savesPerRound = Mathf.Max(1, groove.savesPerRound - Mathf.Abs(savesPenalty));

        Debug.Log($"[Plugin] {pluginName}: action points boosted, savesPerRound = {groove.savesPerRound}");
    }
}
