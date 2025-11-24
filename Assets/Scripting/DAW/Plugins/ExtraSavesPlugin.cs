using UnityEngine;

[CreateAssetMenu(
    menuName = "DAW/Plugins/Extra Saves",
    fileName = "ExtraSavesPlugin")]
public class ExtraSavesPlugin : RunPluginDefinition
{
    [Header("Настройки эффекта")]
    [Tooltip("Сколько ДОПОЛНИТЕЛЬНЫХ сейвов давать на каждый раунд после выбора плагина.")]
    public int additionalSavesPerRound = 2;

    public override void Apply(
        GrooveScoreManager groove,
        SequencerPlayer sequencer,
        PatternController pattern)
    {
        if (groove == null) return;

        groove.savesPerRound = Mathf.Max(1, groove.savesPerRound + additionalSavesPerRound);

        Debug.Log($"[Plugin] {pluginName}: savesPerRound теперь = {groove.savesPerRound}");
    }
}
