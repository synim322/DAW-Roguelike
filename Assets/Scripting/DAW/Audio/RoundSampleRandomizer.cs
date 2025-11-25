using UnityEngine;

/// <summary>
/// Хранит пулы сэмплов для Kick/Snare/Hat/Bass
/// и умеет при старте нового раунда выбрать случайный набор.
/// </summary>
public class RoundSampleRandomizer : MonoBehaviour
{
    [Header("References")]
    [Tooltip("Ссылка на SequencerPlayer. Если не задана, возьмётся синглтон Instance.")]
    public SequencerPlayer sequencer;

    [Header("Kick samples")]
    public AudioClip[] kickClips;

    [Header("Snare samples")]
    public AudioClip[] snareClips;

    [Header("Hat samples")]
    public AudioClip[] hatClips;

    [Header("Bass samples")]
    public AudioClip[] bassClips;

    [Header("Behaviour")]
    [Tooltip("Случайно выбрать набор сэмплов при старте сцены.")]
    public bool randomizeOnStart = false;

    private void Start()
    {
        if (sequencer == null)
            sequencer = SequencerPlayer.Instance;

        if (randomizeOnStart)
        {
            AssignRandomClips();
        }
    }

    /// <summary>
    /// Выбрать случайный сэмпл для каждой дорожки
    /// и назначить его в SequencerPlayer.
    /// </summary>
    public void AssignRandomClips()
    {
        if (sequencer == null)
            sequencer = SequencerPlayer.Instance;

        if (sequencer == null)
        {
            Debug.LogWarning("[RoundSampleRandomizer] Нет SequencerPlayer в сцене.");
            return;
        }

        sequencer.kickClip = GetRandomClip(kickClips, sequencer.kickClip);
        sequencer.snareClip = GetRandomClip(snareClips, sequencer.snareClip);
        sequencer.hatClip = GetRandomClip(hatClips, sequencer.hatClip);
        sequencer.bassClip = GetRandomClip(bassClips, sequencer.bassClip);

        Debug.Log("[RoundSampleRandomizer] Назначен новый рандомный набор сэмплов для раунда.");
    }

    private AudioClip GetRandomClip(AudioClip[] pool, AudioClip fallback)
    {
        if (pool == null || pool.Length == 0)
            return fallback;

        int index = Random.Range(0, pool.Length);
        var clip = pool[index];
        return clip != null ? clip : fallback;
    }
}
