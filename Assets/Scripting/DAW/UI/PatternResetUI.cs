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
    /// Вызывается из UI-кнопки Reset.
    /// Делает драмку полностью пустой.
    /// </summary>
    public void ResetPattern()
    {
        if (pattern == null)
        {
            pattern = PatternController.Instance;
            if (pattern == null)
            {
                Debug.LogWarning("PatternResetUI: PatternController не найден в сцене.");
                return;
            }
        }

        int steps = pattern.stepsCount;

        // Проходим по всем дорожкам и шагам, выключая активные ячейки.
        foreach (TrackType track in System.Enum.GetValues(typeof(TrackType)))
        {
            for (int i = 0; i < steps; i++)
            {
                if (pattern.IsCellActive(track, i))
                {
                    // ToggleCell переключит true -> false
                    pattern.ToggleCell(track, i);
                }
            }
        }

        // Обновляем визуал всех StepButton, чтобы сетка стала пустой и визуально.
#if UNITY_2023_1_OR_NEWER
        StepButton[] buttons = Object.FindObjectsByType<StepButton>(FindObjectsSortMode.None);
#else
        StepButton[] buttons = Object.FindObjectsOfType<StepButton>();
#endif

        foreach (var btn in buttons)
        {
            btn.RefreshFromPattern();
        }

        Debug.Log("[PatternResetUI] Паттерн сброшен, все шаги выключены.");
    }
}
