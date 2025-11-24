using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// UI-панель над секвенсором, которая показывает:
/// - общий Groove Score;
/// - Goal;
/// - количество оставшихся сейвов (savesLeft);
/// - EditPoints;
/// - сколько очков дали за последний сейв;
/// - базовый Groove последнего сейва (для отладки/читаемости).
/// Подписывается на GrooveScoreManager.OnStatsChanged.
/// </summary>
public class GrooveScoreUI : MonoBehaviour
{
    [Header("Ссылки")]
    [Tooltip("Менеджер счёта. Если не указать, возьмётся из синглтона.")]
    public GrooveScoreManager scoreManager;

    [Header("Тексты")]
    [Tooltip("Groove: общий набранный счёт.")]
    public TMP_Text totalGrooveText;   // "Groove: 120"

    [Tooltip("Goal: целевое значение счёта.")]
    public TMP_Text goalText;          // "Goal: 300"

    [Tooltip("Saves: сколько сохранений паттерна осталось в этом раунде.")]
    public TMP_Text savesLeftText;     // "Saves: 5"

    [Tooltip("Edits: правки (пока просто число из менеджера).")]
    public TMP_Text editPointsText;    // "Edits: 16"

    [Tooltip("+X: сколько очков дали за ПОСЛЕДНИЙ сейв.")]
    public TMP_Text lastAddedText;     // "+80"

    [Tooltip("Base: базовый Groove без множителей за последний сейв (опционально).")]
    public TMP_Text lastBaseText;      // "Base: 60" (можно не использовать)

    [Header("Полоска прогресса (опционально)")]
    [Tooltip("Слайдер прогресса от 0 до Goal.")]
    public Slider grooveProgressSlider;

    private void OnEnable()
    {
        if (scoreManager == null)
        {
            scoreManager = GrooveScoreManager.Instance;
        }

        if (scoreManager != null)
        {
            scoreManager.OnStatsChanged += RefreshUI;
            RefreshUI();
        }
        else
        {
            Debug.LogWarning("GrooveScoreUI: не найден GrooveScoreManager в сцене.");
        }
    }

    private void OnDisable()
    {
        if (scoreManager != null)
        {
            scoreManager.OnStatsChanged -= RefreshUI;
        }
    }

    /// <summary>
    /// Обновить все текстовые поля и слайдеры из текущего состояния менеджера.
    /// </summary>
    private void RefreshUI()
    {
        if (scoreManager == null)
            return;

        // Общий Groove
        if (totalGrooveText != null)
        {
            totalGrooveText.text = $"Groove: {scoreManager.TotalGrooveScore}";
        }

        // Цель
        if (goalText != null)
        {
            goalText.text = $"Goal: {scoreManager.goal}";
        }

        // Количество оставшихся сейвов
        if (savesLeftText != null)
        {
            // ИСПОЛЬЗУЕМ СВОЙСТВО, А НЕ ПОЛЕ
            savesLeftText.text = $"Saves: {scoreManager.SavesLeft}";
        }

        // EditPoints (пока просто число)
        if (editPointsText != null)
        {
            editPointsText.text = $"Edits: {scoreManager.editPoints}";
        }

        // Сколько очков дали за последний сейв
        if (lastAddedText != null)
        {
            // Берём именно LastSavedGroove, а не LastAddedGroove (действие)
            int added = scoreManager.LastSavedGroove;
            lastAddedText.text = added > 0 ? $"+{added}" : "+0";
        }

        // Базовый Groove последнего сейва (можно отключить в UI, если не нужен)
        if (lastBaseText != null)
        {
            int baseGroove = scoreManager.LastBaseGroove;
            lastBaseText.text = $"Base: {baseGroove}";
        }

        // Прогресс к Goal
        if (grooveProgressSlider != null)
        {
            grooveProgressSlider.maxValue = Mathf.Max(1, scoreManager.goal);
            grooveProgressSlider.value = Mathf.Clamp(scoreManager.TotalGrooveScore, 0, scoreManager.goal);
        }
    }
}
