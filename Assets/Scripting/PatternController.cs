using System;
using UnityEngine;

/// <summary>
/// Хранит PatternData (все 4 дорожки) и даёт к нему доступ.
/// Живёт ОДИН раз на сцене (Singleton).
/// </summary>
public class PatternController : MonoBehaviour
{
    [Header("Размер паттерна")]
    [Tooltip("Сколько шагов в паттерне (столбцов).")]
    public int stepsCount = 16;

    /// <summary>
    /// Глобальный синглтон-контроллер паттерна.
    /// </summary>
    public static PatternController Instance { get; private set; }

    /// <summary>
    /// Внутренняя модель паттерна: все дорожки и их шаги.
    /// </summary>
    private PatternData pattern;

    /// <summary>
    /// Событие вызывается при любом изменении паттерна:
    /// - включили/выключили шаг;
    /// - сбросили всё и т.п.
    /// Подписывается, например, визуализатор волн на фоне.
    /// </summary>
    public event Action OnPatternChanged;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogWarning("PatternController: второй экземпляр в сцене, уничтожаю.");
            Destroy(gameObject);
            return;
        }

        Instance = this;

        // Создаём модель паттерна на заданное количество шагов.
        pattern = new PatternData(stepsCount);
    }

    /// <summary>
    /// Переключает состояние конкретной ячейки (дорожка + шаг).
    /// </summary>
    public void ToggleCell(TrackType trackType, int stepIndex)
    {
        if (pattern == null)
            pattern = new PatternData(stepsCount);

        pattern.ToggleCell(trackType, stepIndex);

        // Для отладки выводим текущую строку в консоль.
        pattern.PrintTrack(trackType);

        NotifyPatternChanged();
    }

    /// <summary>
    /// Активна ли данная ячейка (true = есть нота).
    /// </summary>
    public bool IsCellActive(TrackType trackType, int stepIndex)
    {
        if (pattern == null)
            pattern = new PatternData(stepsCount);

        return pattern.GetTrack(trackType).steps[stepIndex];
    }

    /// <summary>
    /// Сколько активных шагов у конкретной дорожки.
    /// Используется, например, визуализацией волн на фоне.
    /// </summary>
    public int GetActiveStepsCount(TrackType trackType)
    {
        if (pattern == null)
            return 0;

        var track = pattern.GetTrack(trackType);
        if (track == null || track.steps == null)
            return 0;

        int count = 0;
        int len = Mathf.Min(stepsCount, track.steps.Length);

        for (int i = 0; i < len; i++)
        {
            if (track.steps[i])
                count++;
        }

        return count;
    }

    /// <summary>
    /// Полный сброс паттерна — выключить все шаги на всех дорожках.
    /// </summary>
    public void ResetAll()
    {
        if (pattern == null)
            pattern = new PatternData(stepsCount);

        foreach (TrackType type in Enum.GetValues(typeof(TrackType)))
        {
            var track = pattern.GetTrack(type);
            if (track == null || track.steps == null)
                continue;

            int len = Mathf.Min(stepsCount, track.steps.Length);
            for (int i = 0; i < len; i++)
                track.steps[i] = false;
        }

        NotifyPatternChanged();
    }

    /// <summary>
    /// Хелпер для вызова события изменения паттерна.
    /// </summary>
    private void NotifyPatternChanged()
    {
        OnPatternChanged?.Invoke();
    }
}
