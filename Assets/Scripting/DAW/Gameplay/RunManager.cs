using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// RunManager управляет циклом забега/раундов:
/// - слушает событие окончания раунда из GrooveScoreManager;
/// - показывает экран конца раунда (успех / провал);
/// - при успехе предлагает выбрать 1 из 2 плагинов (если настроены);
/// - после выбора плагина повышает уровень и запускает новый раунд;
/// - умеет полностью перезапустить забег.
/// </summary>
public class RunManager : MonoBehaviour
{
    public static RunManager Instance { get; private set; }

    [Header("Ссылки на ядро")]
    [Tooltip("Менеджер счёта и прогресса раунда.")]
    public GrooveScoreManager groove;

    [Tooltip("Плеер секвенсора (для передачи в плагины).")]
    public SequencerPlayer sequencer;

    [Tooltip("Контроллер паттерна (для передачи в плагины).")]
    public PatternController pattern;

    [Header("UI конца раунда")]
    public GameObject roundEndPanel;
    public TMP_Text titleText;
    public TMP_Text scoreText;
    public TMP_Text levelText;
    public TMP_Text savesInfoText;
    public TMP_Text comboInfoText;

    [Tooltip("Кнопка 'Следующий раунд' (fallback, если нет системы плагинов).")]
    public Button nextRoundButton;

    [Tooltip("Кнопка 'Перезапустить забег'.")]
    public Button restartRunButton;

    [Header("UI выбора плагинов")]
    [Tooltip("Корень панели выбора плагинов внутри RoundEndPanel.")]
    public GameObject pluginChoiceRoot;

    [Tooltip("Левая карточка плагина.")]
    public RunPluginCardUI pluginCardA;

    [Tooltip("Правая карточка плагина.")]
    public RunPluginCardUI pluginCardB;

    [Header("Список всех доступных плагинов")]
    public List<RunPluginDefinition> availablePlugins = new List<RunPluginDefinition>();

    // Активные плагины в текущем забеге
    private readonly List<RunPluginDefinition> activePlugins = new List<RunPluginDefinition>();

    // Какие два плагина сейчас предложены игроку
    private readonly RunPluginDefinition[] currentOfferedPlugins = new RunPluginDefinition[2];

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogWarning("RunManager: второй экземпляр, удаляем.");
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void OnEnable()
    {
        if (groove == null)
            groove = GrooveScoreManager.Instance;

        if (groove != null)
        {
            groove.OnRoundFinished += HandleRoundFinished;
        }
        else
        {
            Debug.LogWarning("RunManager: не найден GrooveScoreManager в сцене.");
        }
    }

    private void OnDisable()
    {
        if (groove != null)
        {
            groove.OnRoundFinished -= HandleRoundFinished;
        }
    }

    private void Start()
    {
        if (groove == null)
            groove = GrooveScoreManager.Instance;

        if (sequencer == null)
            sequencer = FindObjectOfType<SequencerPlayer>();

        if (pattern == null)
            pattern = PatternController.Instance;
        // Если GrooveScoreManager сам не ресетит забег,
        // запускаем новый забег отсюда.
        if (groove != null && !groove.resetOnStart)
        {
            groove.ResetForNewRun();
        }

        if (roundEndPanel != null)
            roundEndPanel.SetActive(false);

        if (pluginChoiceRoot != null)
            pluginChoiceRoot.SetActive(false);
    }

    /// <summary>
    /// Обработчик события окончания раунда из GrooveScoreManager.
    /// success = true, если totalGrooveScore >= goal.
    /// </summary>
    private void HandleRoundFinished(bool success)
    {
        if (roundEndPanel != null)
            roundEndPanel.SetActive(true);

        if (titleText != null)
            titleText.text = success ? "Раунд пройден!" : "Раунд провален";

        if (groove != null)
        {
            if (scoreText != null)
            {
                scoreText.text = $"Score: {groove.TotalGrooveScore} / {groove.goal}";
            }

            if (levelText != null)
            {
                int humanLevel = groove.CurrentLevelIndex + 1;
                levelText.text = $"Level: {humanLevel}";
            }

            if (savesInfoText != null)
            {
                int used = groove.savesPerRound - groove.SavesLeft;
                if (used < 0) used = 0;
                savesInfoText.text = $"Saves used: {used} / {groove.savesPerRound}";
            }

            if (comboInfoText != null)
            {
                comboInfoText.text =
                    $"Last combo: x{groove.CurrentComboCount} (mult={groove.CurrentComboMultiplier:F2})";
            }
        }

        // Если провал — только кнопка рестарта.
        if (!success)
        {
            if (nextRoundButton != null)
                nextRoundButton.gameObject.SetActive(false);

            if (pluginChoiceRoot != null)
                pluginChoiceRoot.SetActive(false);

            if (restartRunButton != null)
                restartRunButton.gameObject.SetActive(true);

            return;
        }

        // Если успех — пробуем показать выбор плагинов.
        bool havePluginUI =
            pluginChoiceRoot != null &&
            pluginCardA != null &&
            pluginCardB != null &&
            availablePlugins != null &&
            availablePlugins.Count > 0;

        if (havePluginUI)
        {
            ShowPluginChoice();

            if (nextRoundButton != null)
                nextRoundButton.gameObject.SetActive(false);
        }
        else
        {
            // Fallback: если плагинов нет, оставляем старое поведение
            if (nextRoundButton != null)
                nextRoundButton.gameObject.SetActive(true);
        }

        if (restartRunButton != null)
            restartRunButton.gameObject.SetActive(true);
    }

    /// <summary>
    /// Сгенерировать 2 варианта плагинов и показать их в UI.
    /// </summary>
    private void ShowPluginChoice()
    {
        if (pluginChoiceRoot != null)
            pluginChoiceRoot.SetActive(true);

        if (availablePlugins == null || availablePlugins.Count == 0)
            return;

        if (availablePlugins.Count == 1)
        {
            currentOfferedPlugins[0] = availablePlugins[0];
            currentOfferedPlugins[1] = availablePlugins[0];
        }
        else
        {
            int indexA = Random.Range(0, availablePlugins.Count);
            int indexB;

            do
            {
                indexB = Random.Range(0, availablePlugins.Count);
            } while (indexB == indexA && availablePlugins.Count > 1);

            currentOfferedPlugins[0] = availablePlugins[indexA];
            currentOfferedPlugins[1] = availablePlugins[indexB];
        }

        if (pluginCardA != null)
            pluginCardA.Bind(currentOfferedPlugins[0], this);

        if (pluginCardB != null)
            pluginCardB.Bind(currentOfferedPlugins[1], this);
    }

    /// <summary>
    /// Вызывается из RunPluginCardUI, когда игрок нажимает на карточку.
    /// </summary>
    public void OnPluginChosen(RunPluginDefinition plugin)
    {
        if (groove == null)
            groove = GrooveScoreManager.Instance;

        if (sequencer == null)
            sequencer = FindObjectOfType<SequencerPlayer>();

        if (pattern == null)
            pattern = PatternController.Instance;

        if (plugin == null || groove == null)
        {
            Debug.LogWarning("RunManager.OnPluginChosen: нет плагина или GrooveScoreManager.");
            return;
        }

        if (!activePlugins.Contains(plugin))
            activePlugins.Add(plugin);

        // Применяем эффект плагина один раз.
        plugin.Apply(groove, sequencer, pattern);

        Debug.Log($"[RunManager] Plugin chosen: {plugin.pluginName}");

        // Скрываем UI конца раунда.
        if (pluginChoiceRoot != null)
            pluginChoiceRoot.SetActive(false);

        if (roundEndPanel != null)
            roundEndPanel.SetActive(false);

        // Повышаем уровень и начинаем новый раунд по очкам.
        groove.AdvanceLevel();
        groove.ResetScoreAndRound();

        // 🔁 Очистка паттерна (вся драмка в ноль)
        if (pattern != null)
        {
            pattern.ResetAll();

            // Обновляем визуал всех StepButton (как в PatternResetUI)
#if UNITY_2023_1_OR_NEWER
            StepButton[] buttons = Object.FindObjectsByType<StepButton>(FindObjectsSortMode.None);
#else
            StepButton[] buttons = Object.FindObjectsOfType<StepButton>();
#endif
            foreach (var btn in buttons)
            {
                if (btn != null)
                    btn.RefreshFromPattern();
            }
        }

        // 🎲 Новый рандомный набор звуков
        var randomizer = FindObjectOfType<RoundSampleRandomizer>();
        if (randomizer != null)
        {
            randomizer.AssignRandomClips();
        }
    }

    /// <summary>
    /// Fallback: кнопка 'Next Round', если плагинов нет.
    /// </summary>
    public void OnNextRoundButtonPressed()
    {
        if (groove == null)
            groove = GrooveScoreManager.Instance;

        if (groove == null)
        {
            Debug.LogWarning("RunManager.OnNextRoundButtonPressed: нет GrooveScoreManager.");
            return;
        }

        groove.AdvanceLevel();
        groove.ResetScoreAndRound();

        // Очистка паттерна
        if (pattern == null)
            pattern = PatternController.Instance;

        if (pattern != null)
        {
            pattern.ResetAll();

#if UNITY_2023_1_OR_NEWER
            StepButton[] buttons = Object.FindObjectsByType<StepButton>(FindObjectsSortMode.None);
#else
        StepButton[] buttons = Object.FindObjectsOfType<StepButton>();
#endif
            foreach (var btn in buttons)
            {
                if (btn != null)
                    btn.RefreshFromPattern();
            }
        }

        // Новый набор сэмплов
        var randomizer = FindObjectOfType<RoundSampleRandomizer>();
        if (randomizer != null)
        {
            randomizer.AssignRandomClips();
        }

        if (roundEndPanel != null)
            roundEndPanel.SetActive(false);
    }

    /// <summary>
    /// Кнопка 'Restart Run' — полный сброс забега.
    /// </summary>
    public void OnRestartRunButtonPressed()
    {
        if (groove == null)
            groove = GrooveScoreManager.Instance;

        if (groove == null)
        {
            Debug.LogWarning("RunManager.OnRestartRunButtonPressed: нет GrooveScoreManager.");
            return;
        }

        activePlugins.Clear();

        groove.ResetForNewRun();

        // Очистка паттерна
        if (pattern == null)
            pattern = PatternController.Instance;

        if (pattern != null)
        {
            pattern.ResetAll();

#if UNITY_2023_1_OR_NEWER
            StepButton[] buttons = Object.FindObjectsByType<StepButton>(FindObjectsSortMode.None);
#else
        StepButton[] buttons = Object.FindObjectsOfType<StepButton>();
#endif
            foreach (var btn in buttons)
            {
                if (btn != null)
                    btn.RefreshFromPattern();
            }
        }

        // Новый набор сэмплов
        var randomizer = FindObjectOfType<RoundSampleRandomizer>();
        if (randomizer != null)
        {
            randomizer.AssignRandomClips();
        }

        if (pluginChoiceRoot != null)
            pluginChoiceRoot.SetActive(false);

        if (roundEndPanel != null)
            roundEndPanel.SetActive(false);
    }

}
