using UnityEngine;

/// <summary>
/// Шаговый плеер секвенсора:
/// крутит индекс шага по таймеру и играет сэмплы Kick/Snare/Hat/Bass.
/// НИКАКИХ очков здесь не считаем, это чисто аудио.
/// </summary>
public class SequencerPlayer : MonoBehaviour
{
    public static SequencerPlayer Instance { get; private set; }

    [Header("Tempo")]
    [Tooltip("Удары в минуту (Beats Per Minute). Например, 120.")]
    public float bpm = 120f;

    [Tooltip("Сколько шагов приходится на один beat. Обычно 4.")]
    public int stepsPerBeat = 4;

    [Header("Playback State")]
    [Tooltip("Идёт ли сейчас проигрывание паттерна.")]
    public bool isPlaying = false;

    [Tooltip("Текущий индекс шага (0..stepsCount-1).")]
    public int currentStepIndex = 0;

    // Внутренний таймер между шагами
    private float stepTimer = 0f;

    // Контроллер паттерна (сетка шагов)
    private PatternController patternController;

    [Header("Audio")]
    [Tooltip("Общий AudioSource, через который играем все сэмплы.")]
    public AudioSource audioSource;

    [Tooltip("Сэмпл KICK.")]
    public AudioClip kickClip;

    [Tooltip("Сэмпл SNARE.")]
    public AudioClip snareClip;

    [Tooltip("Сэмпл HAT.")]
    public AudioClip hatClip;

    [Tooltip("Сэмпл BASS.")]
    public AudioClip bassClip;

    [Header("Track Volumes (0..1)")]
    [Range(0f, 1f)] public float kickVolume = 0.8f;
    [Range(0f, 1f)] public float snareVolume = 0.8f;
    [Range(0f, 1f)] public float hatVolume = 0.6f;
    [Range(0f, 1f)] public float bassVolume = 0.8f;

    [Header("Track Mute")]
    public bool kickMuted = false;
    public bool snareMuted = false;
    public bool hatMuted = false;
    public bool bassMuted = false;

    [Header("Debug")]
    [Tooltip("Логировать ли каждый шаг в консоль (может тормозить).")]
    public bool logSteps = false;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogWarning("SequencerPlayer: второй экземпляр, удаляем.");
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        patternController = PatternController.Instance;

        if (patternController == null)
        {
            Debug.LogError("SequencerPlayer: не найден PatternController в сцене.");
        }

        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
            if (audioSource == null)
            {
                Debug.LogError("SequencerPlayer: не найден AudioSource.");
            }
        }
    }

    private void Update()
    {
        if (!isPlaying) return;
        if (patternController == null) return;

        stepTimer += Time.deltaTime;
        float secondsPerStep = GetSecondsPerStep();

        if (stepTimer >= secondsPerStep)
        {
            stepTimer -= secondsPerStep;
            AdvanceStep();
        }
    }

    /// <summary>
    /// Переходим к следующему шагу и играем нужные ноты.
    /// Здесь же делаем нормализацию громкости, чтобы избежать клиппинга.
    /// </summary>
    private void AdvanceStep()
    {
        int stepsCount = patternController.stepsCount;

        // Сдвигаем шаг
        currentStepIndex++;

        // Зацикливаем
        if (currentStepIndex >= stepsCount)
        {
            currentStepIndex = 0;
        }

        if (audioSource == null)
            return;

        // 1. Определяем, какие ноты должны сыграть на этом шаге
        bool playKick = !kickMuted && kickClip != null &&
                         patternController.IsCellActive(TrackType.Kick, currentStepIndex);

        bool playSnare = !snareMuted && snareClip != null &&
                         patternController.IsCellActive(TrackType.Snare, currentStepIndex);

        bool playHat = !hatMuted && hatClip != null &&
                         patternController.IsCellActive(TrackType.Hat, currentStepIndex);

        bool playBass = !bassMuted && bassClip != null &&
                         patternController.IsCellActive(TrackType.Bass, currentStepIndex);

        int voicesCount = 0;
        if (playKick) voicesCount++;
        if (playSnare) voicesCount++;
        if (playHat) voicesCount++;
        if (playBass) voicesCount++;

        if (voicesCount == 0)
        {
            if (logSteps)
            {
                Debug.Log($"Step {currentStepIndex}: (пусто)");
            }
            return;
        }

        // 2. Нормализуем громкость (мастер-уровень)
        const float masterVolume = 0.9f;
        float perVoiceBase = masterVolume / voicesCount;

        // 3. Играем ноты с учётом дорожечной громкости
        if (playKick && kickVolume > 0f)
        {
            float v = perVoiceBase * kickVolume;
            audioSource.PlayOneShot(kickClip, v);
        }

        if (playSnare && snareVolume > 0f)
        {
            float v = perVoiceBase * snareVolume;
            audioSource.PlayOneShot(snareClip, v);
        }

        if (playHat && hatVolume > 0f)
        {
            float v = perVoiceBase * hatVolume;
            audioSource.PlayOneShot(hatClip, v);
        }

        if (playBass && bassVolume > 0f)
        {
            float v = perVoiceBase * bassVolume;
            audioSource.PlayOneShot(bassClip, v);
        }

        if (logSteps)
        {
            string line = $"Step {currentStepIndex}: " +
                          $"K={(playKick ? "X" : ".")}  " +
                          $"S={(playSnare ? "X" : ".")}  " +
                          $"H={(playHat ? "X" : ".")}  " +
                          $"B={(playBass ? "X" : ".")}";
            Debug.Log(line);
        }
    }

    /// <summary>
    /// Сколько секунд длится один шаг в зависимости от BPM и StepsPerBeat.
    /// </summary>
    private float GetSecondsPerStep()
    {
        float secondsPerBeat = 60f / bpm;
        float secondsPerStep = secondsPerBeat / stepsPerBeat;
        return secondsPerStep;
    }

    // === Публичные методы для UI ===

    public void Play()
    {
        if (patternController == null)
        {
            patternController = PatternController.Instance;
            if (patternController == null)
            {
                Debug.LogError("SequencerPlayer.Play: нет PatternController в сцене.");
                return;
            }
        }

        currentStepIndex = -1; // первый AdvanceStep переведёт на 0
        stepTimer = 0f;
        isPlaying = true;

        Debug.Log("SequencerPlayer: PLAY");
        // ВАЖНО: здесь НЕТ подсчёта очков, это только аудио.
    }

    public void Stop()
    {
        isPlaying = false;
        currentStepIndex = 0;
        stepTimer = 0f;

        Debug.Log("SequencerPlayer: STOP");
    }

    public void SetBpm(float newBpm)
    {
        bpm = Mathf.Clamp(newBpm, 40f, 240f);
        stepTimer = 0f;
        Debug.Log("SequencerPlayer: BPM = " + bpm);
    }

    public void SetStepsPerBeat(int newStepsPerBeat)
    {
        stepsPerBeat = Mathf.Clamp(newStepsPerBeat, 1, 16);
        stepTimer = 0f;
        Debug.Log("SequencerPlayer: StepsPerBeat = " + stepsPerBeat);
    }

    public void SetTrackVolume(TrackType type, float volume)
    {
        float v = Mathf.Clamp01(volume);

        switch (type)
        {
            case TrackType.Kick:
                kickVolume = v;
                break;
            case TrackType.Snare:
                snareVolume = v;
                break;
            case TrackType.Hat:
                hatVolume = v;
                break;
            case TrackType.Bass:
                bassVolume = v;
                break;
        }
    }

    public float GetTrackVolume(TrackType type)
    {
        return type switch
        {
            TrackType.Kick => kickVolume,
            TrackType.Snare => snareVolume,
            TrackType.Hat => hatVolume,
            TrackType.Bass => bassVolume,
            _ => 1f
        };
    }

    public void SetTrackMuted(TrackType type, bool muted)
    {
        switch (type)
        {
            case TrackType.Kick:
                kickMuted = muted;
                break;
            case TrackType.Snare:
                snareMuted = muted;
                break;
            case TrackType.Hat:
                hatMuted = muted;
                break;
            case TrackType.Bass:
                bassMuted = muted;
                break;
        }
    }

    public bool GetTrackMuted(TrackType type)
    {
        return type switch
        {
            TrackType.Kick => kickMuted,
            TrackType.Snare => snareMuted,
            TrackType.Hat => hatMuted,
            TrackType.Bass => bassMuted,
            _ => false
        };
    }
}
