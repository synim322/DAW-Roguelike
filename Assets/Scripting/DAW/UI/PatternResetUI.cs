using UnityEngine;

/// <summary>
/// Компонент для кнопки Reset:
/// - очищает все шаги всех дорожек в PatternController;
/// - обновляет визуал всех StepButton.
/// </summary>
public class PatternResetUI : MonoBehaviour
{
    [Tooltip("Контроллер паттерна. Если не задан, возьмётся из синглтона.")]
    public PatternController pattern;

    private void Awake()
    {
        if (pattern == null)
            pattern = PatternController.Instance;
    }

    /// <summary>
    /// Вызывается из кнопки UI (OnClick).
    /// </summary>
    public void OnResetClicked()
    {
        if (pattern == null)
            pattern = PatternController.Instance;

        if (pattern == null)
        {
            Debug.LogWarning("[PatternResetUI] Нет PatternController в сцене.");
            return;
        }

        // Сбрасываем паттерн (выключаем все шаги).
        pattern.ResetAll();

        // Обновляем визуал всех StepButton, чтобы спрятать активные клетки.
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

        Debug.Log("[PatternResetUI] Паттерн сброшен, все шаги выключены.");
    }
}
