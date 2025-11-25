using System;
using System.Text;
using UnityEngine;

/// <summary>
/// Тип действия игрока, за которое начисляем очки.
/// </summary>
public enum GrooveActionType
{
    StepEdit,           // клик по шагу (вкл/выкл ноты)
    VolumeChange,       // движение фейдера громкости
    MuteToggle,         // включение/выключение mute
    TempoChangeBpm,     // изменение BPM
    TempoChangeSteps,   // изменение StepsPerBeat
    Other               // запасной тип
}

/// <summary>
/// Менеджер счёта для DAW-рогалика.
///
/// ВАЖНО:
/// - Действия копят очки в pendingScore.
/// - Очки попадают в общий счёт только при Save (OnPatternSaved).
/// - Save сам по себе очков не даёт, только фиксирует накопленное и тратит ход (savesLeft).
/// - Когда savesLeft == 0, раунд заканчивается (успех/провал по goal).
/// - С каждым уровнем goal увеличивается на (600 + i), где i — номер уровня (1,2,3...).
/// </summary>
public class GrooveScoreManager : MonoBehaviour
{
    public static GrooveScoreManager Instance { get; private set; }

    [Header("Ссылки")]
    [Tooltip("Контроллер паттерна, откуда берём активные шаги.")]
    public PatternController patternController;

    [Tooltip("Плеер секвенсора (для BPM и StepsPerBeat, если нужно).")]
    public SequencerPlayer sequencerPlayer;

    [Header("Очки за ноты (базовая формула из ГДД)")]
    public int kickPoints = 10;
    public int snarePoints = 15;
    public int hatPoints = 5;
    public int bassPoints = 20;

    [Header("Очки за действия игрока (рогалик-цикл)")]
    public int stepEditPoints = 5;
    public int volumeChangePoints = 2;
    public int muteTogglePoints = 3;
    public int bpmChangePoints = 2;
    public int stepsPerBeatChangePoints = 2;

    [Header("Комбо-система")]
    public float comboStepMultiplier = 0.15f;
    public float maxComboMultiplier = 3f;
    public float comboTimeoutSeconds = 3f;

    [SerializeField] private int currentComboCount = 0;
    [SerializeField] private float currentComboMultiplier = 1f;
    [SerializeField] private GrooveActionType lastActionType;
    [SerializeField] private bool hasLastAction = false;
    private float lastActionTime = 0f;

    [Header("Параметры раунда")]
    [Tooltip("Текущая цель для раунда (G_target).")]
    public int goal = 600;

    [Tooltip("Сколько сейвов выдаётся в НАЧАЛЕ КАЖДОГО раунда.")]
    public int savesPerRound = 8;

    [SerializeField, Tooltip("Сколько сейвов осталось в текущем раунде (рантайм).")]
    private int savesLeft;

    [Tooltip("Сколько правок можно сделать за раунд (пока только отображаем/баланс).")]
    public int editPoints = 16;

    [Header("Прогресс уровней")]
    [Tooltip("Начальный goal для первого раунда.")]
    public int baseGoal = 600;

    [Tooltip("Базовое увеличение goal на каждый новый уровень: goal += 600 + i.")]
    public int goalIncrementBase = 600;

    [SerializeField, Tooltip("Текущий индекс уровня (0 = первый раунд).")]
    private int currentLevelIndex = 0;

    [Header("Счёт")]
    [SerializeField, Tooltip("Уже зафиксированный счёт (по прошлым сейвам).")]
    private int totalGrooveScore = 0;

    [SerializeField, Tooltip("Отложенный счёт за действия после последнего сейва.")]
    private int pendingScore = 0;

    [Header("Последнее действие/сохранение")]
    [SerializeField] private int lastBaseGroove = 0;
    [SerializeField] private int lastAddedGroove = 0;
    [SerializeField] private int lastSavedGroove = 0;

    [Header("Настройки баланса")]
    public float difficultyMultiplier = 1f;
    public bool logScoring = true;

    [Header("Защита от фарма (на будущее)")]
    [SerializeField] private string lastScoredPatternHash = null;

    [Header("Поведение при старте")]
    [Tooltip("Сбрасывать ли забег при старте сцены.")]
    public bool resetOnStart = true;

    /// <summary>Событие для UI: любые изменения счёта/сейвов/комбо.</summary>
    public event Action OnStatsChanged;

    /// <summary>Событие конца раунда. true = успех, false = провал.</summary>
    public event Action<bool> OnRoundFinished;

    #region Свойства для UI

    public int TotalGrooveScore => totalGrooveScore;
    public int PendingScore => pendingScore;
    public int PreviewTotalScore => totalGrooveScore + pendingScore;

    public int SavesLeft => savesLeft;
    public int CurrentComboCount => currentComboCount;
    public float CurrentComboMultiplier => currentComboMultiplier;
    public int LastBaseGroove => lastBaseGroove;
    public int LastAddedGroove => lastAddedGroove;
    public int LastSavedGroove => lastSavedGroove;
    public int CurrentLevelIndex => currentLevelIndex;

    #endregion

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogWarning("GrooveScoreManager: второй экземпляр в сцене, уничтожаем лишний.");
            Destroy(gameObject);
            return;
        }

        Instance = this;

        if (patternController == null)
            patternController = PatternController.Instance;

        if (sequencerPlayer == null)
            sequencerPlayer = FindObjectOfType<SequencerPlayer>();
    }

    private void Start()
    {
        if (resetOnStart)
        {
            ResetForNewRun();
        }
        else
        {
            // на всякий случай убедимся, что сейвы инициализированы
            if (savesLeft <= 0)
                savesLeft = savesPerRound;

            OnStatsChanged?.Invoke();
        }
    }

    /// <summary>
    /// Полный сброс забега: уровень = 0, goal = baseGoal, сейвы = savesPerRound, счёт = 0.
    /// </summary>
    public void ResetForNewRun()
    {
        currentLevelIndex = 0;
        goal = baseGoal;

        ResetScoreAndRound();
    }

    /// <summary>
    /// Сброс счёта и параметров ТЕКУЩЕГО раунда (для старта нового раунда на том же уровне).
    /// Используем при начале каждого раунда.
    /// </summary>
    public void ResetScoreAndRound()
    {
        totalGrooveScore = 0;
        pendingScore = 0;

        lastBaseGroove = 0;
        lastAddedGroove = 0;
        lastSavedGroove = 0;

        currentComboCount = 0;
        currentComboMultiplier = 1f;
        hasLastAction = false;
        lastActionTime = 0f;

        lastScoredPatternHash = null;

        // ВАЖНО: здесь мы выдаём НОВЫЕ сейвы на раунд
        savesLeft = savesPerRound;

        if (logScoring)
        {
            Debug.Log($"[GrooveScore] New round started. level={currentLevelIndex}, goal={goal}, savesLeft={savesLeft}");
        }

        OnStatsChanged?.Invoke();
    }

    #region Прогресс уровней

    /// <summary>
    /// Перейти на следующий уровень/раунд сложности.
    /// Формула: goal += 600 + i, где i = номер уровня (1,2,3...).
    /// </summary>
    public void AdvanceLevel()
    {
        currentLevelIndex++;
        int i = currentLevelIndex; // 1,2,3,...

        goal += goalIncrementBase + i;

        if (logScoring)
        {
            Debug.Log($"[GrooveScore] AdvanceLevel -> level={currentLevelIndex}, newGoal={goal}");
        }

        OnStatsChanged?.Invoke();
    }

    #endregion

    #region API для действий игрока

    public void RegisterStepEdit(TrackType trackType, int stepIndex, bool isNowOn)
    {
        RegisterAction(GrooveActionType.StepEdit, stepEditPoints);
    }

    public void RegisterVolumeChange(TrackType trackType)
    {
        RegisterAction(GrooveActionType.VolumeChange, volumeChangePoints);
    }

    public void RegisterMuteToggle(TrackType trackType, bool isMuted)
    {
        RegisterAction(GrooveActionType.MuteToggle, muteTogglePoints);
    }

    public void RegisterBpmChange(float newBpm)
    {
        RegisterAction(GrooveActionType.TempoChangeBpm, bpmChangePoints);
    }

    public void RegisterStepsPerBeatChange(int newStepsPerBeat)
    {
        RegisterAction(GrooveActionType.TempoChangeSteps, stepsPerBeatChangePoints);
    }

    private void RegisterAction(GrooveActionType actionType, int basePoints)
    {
        if (basePoints <= 0)
            basePoints = 0;

        float now = Time.unscaledTime;

        // таймаут комбо
        if (now - lastActionTime > comboTimeoutSeconds)
        {
            currentComboCount = 0;
            currentComboMultiplier = 1f;
            hasLastAction = false;
        }

        if (!hasLastAction || actionType != lastActionType)
        {
            currentComboCount++;
            hasLastAction = true;
            lastActionType = actionType;
        }
        else
        {
            if (currentComboCount == 0)
                currentComboCount = 1;
        }

        currentComboMultiplier = 1f + (currentComboCount - 1) * comboStepMultiplier;
        currentComboMultiplier = Mathf.Min(currentComboMultiplier, maxComboMultiplier);

        lastActionTime = now;

        int baseWithDifficulty = Mathf.RoundToInt(basePoints * difficultyMultiplier);
        int addedGroove = Mathf.RoundToInt(baseWithDifficulty * currentComboMultiplier);

        lastBaseGroove = baseWithDifficulty;
        lastAddedGroove = addedGroove;

        pendingScore += addedGroove;

        if (logScoring)
        {
            Debug.Log($"[GrooveScore] Action={actionType}, base={basePoints}, " +
                      $"base*difficulty={baseWithDifficulty}, comboCount={currentComboCount}, " +
                      $"mult={currentComboMultiplier:F2}, addedToPending={addedGroove}, " +
                      $"pending={pendingScore}, total={totalGrooveScore}");
        }

        OnStatsChanged?.Invoke();
    }

    #endregion

    #region Save / окончание раунда

    public void OnPatternSaved()
    {
        if (savesLeft <= 0)
        {
            if (logScoring)
                Debug.Log("[GrooveScore] Save нажат, но savesLeft уже 0. Новые очки не начисляем.");
            return;
        }

        if (patternController == null)
            patternController = PatternController.Instance;

        int baseGrooveFromPattern = 0;

        if (patternController != null)
        {
            // как и раньше: считаем приблизительный базовый грув из паттерна
            baseGrooveFromPattern = CalculateBaseGroove();
        }

        lastBaseGroove = baseGrooveFromPattern;
        lastSavedGroove = pendingScore;

        if (pendingScore > 0)
        {
            totalGrooveScore += pendingScore;
            pendingScore = 0;
        }

        // тратим сейв
        savesLeft = Mathf.Max(0, savesLeft - 1);

        if (logScoring)
        {
            Debug.Log($"[GrooveScore] Pattern saved. baseGrooveEstimate={baseGrooveFromPattern}, " +
                      $"savedScore={lastSavedGroove}, total={totalGrooveScore}, " +
                      $"goal={goal}, savesLeft={savesLeft}");
        }

        OnStatsChanged?.Invoke();

        // 🔥 НОВОЕ: как только набрали достаточно очков — сразу успех раунда
        if (totalGrooveScore >= goal)
        {
            if (logScoring)
            {
                Debug.Log($"[GrooveScore] ROUND FINISHED EARLY BY GOAL. " +
                          $"Total={totalGrooveScore}, Goal={goal}, Level={currentLevelIndex}");
            }

            OnRoundFinished?.Invoke(true);
            return;
        }

        // СТАРОЕ ПОВЕДЕНИЕ: если сейвы кончились — проверяем успех/фейл
        if (savesLeft == 0)
        {
            bool success = totalGrooveScore >= goal;

            if (logScoring)
            {
                Debug.Log($"[GrooveScore] ROUND FINISHED. Success = {success}. " +
                          $"Total={totalGrooveScore}, Goal={goal}, Level={currentLevelIndex}");
            }

            OnRoundFinished?.Invoke(success);
        }
    }

    #endregion

    #region Подсчёт базового Groove / хэш

    private int CalculateBaseGroove()
    {
        if (patternController == null)
        {
            Debug.LogWarning("GrooveScoreManager.CalculateBaseGroove: patternController == null");
            return 0;
        }

        int stepsCount = patternController.stepsCount;
        int result = 0;

        for (int step = 0; step < stepsCount; step++)
        {
            if (patternController.IsCellActive(TrackType.Kick, step))
                result += kickPoints;

            if (patternController.IsCellActive(TrackType.Snare, step))
                result += snarePoints;

            if (patternController.IsCellActive(TrackType.Hat, step))
                result += hatPoints;

            if (patternController.IsCellActive(TrackType.Bass, step))
                result += bassPoints;
        }

        return result;
    }

    private string BuildPatternHash()
    {
        if (patternController == null)
        {
            Debug.LogWarning("GrooveScoreManager.BuildPatternHash: patternController == null");
            return string.Empty;
        }

        int stepsCount = patternController.stepsCount;
        StringBuilder sb = new StringBuilder(stepsCount * 4 + 16);

        if (sequencerPlayer != null)
        {
            sb.Append("BPM=").Append(Mathf.RoundToInt(sequencerPlayer.bpm)).Append(";");
            sb.Append("SPB=").Append(sequencerPlayer.stepsPerBeat).Append(";");
        }

        foreach (TrackType track in Enum.GetValues(typeof(TrackType)))
        {
            sb.Append(track.ToString()).Append(":");
            for (int step = 0; step < stepsCount; step++)
            {
                bool active = patternController.IsCellActive(track, step);
                sb.Append(active ? '1' : '0');
            }
            sb.Append(";");
        }

        return sb.ToString();
    }

    #endregion
}
