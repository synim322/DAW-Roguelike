using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class PatternStorage : MonoBehaviour
{
    [Header("Ссылки")]
    [Tooltip("Плеер секвенсора, откуда берём BPM и StepsPerBeat.")]
    public SequencerPlayer player;

    [Tooltip("Контроллер паттерна, который хранит все шаги.")]
    public PatternController pattern;

    [Header("Настройки")]
    [Tooltip("Имя файла для сохранения паттерна (в PersistentDataPath).")]
    public string fileName = "pattern1.json";

    // Порядок треков, в котором мы сохраняем/загружаем данные.
    private readonly TrackType[] trackOrder = new TrackType[]
    {
        TrackType.Kick,
        TrackType.Snare,
        TrackType.Hat,
        TrackType.Bass
    };

    /// <summary>
    /// Сохранить текущий паттерн в JSON.
    /// </summary>
    public void SavePattern()
    {
        if (!EnsureRefs()) return;

        PatternSaveData data = BuildSaveData();
        string json = JsonUtility.ToJson(data, true);

        string path = GetFilePath();
        File.WriteAllText(path, json);

        Debug.Log($"PatternStorage: сохранён паттерн в {path}\n{json}");

        // === НОВОЕ: начисляем очки за сохранённый трек ===
        if (GrooveScoreManager.Instance != null)
        {
            GrooveScoreManager.Instance.OnPatternSaved();
        }
    }

    /// <summary>
    /// Загрузить паттерн из JSON.
    /// </summary>
    public void LoadPattern()
    {
        if (!EnsureRefs()) return;

        string path = GetFilePath();
        if (!File.Exists(path))
        {
            Debug.LogWarning($"PatternStorage: файл не найден: {path}");
            return;
        }

        string json = File.ReadAllText(path);
        PatternSaveData data = JsonUtility.FromJson<PatternSaveData>(json);

        ApplySaveData(data);

        Debug.Log($"PatternStorage: загружен паттерн из {path}\n{json}");
    }

    /// <summary>
    /// Построить объект данных для сохранения.
    /// </summary>
    private PatternSaveData BuildSaveData()
    {
        PatternSaveData data = new PatternSaveData();

        if (player != null)
        {
            data.bpm = player.bpm;
            data.stepsPerBeat = player.stepsPerBeat;
        }
        else
        {
            data.bpm = 120f;
            data.stepsPerBeat = 4;
        }

        data.stepsCount = pattern != null ? pattern.stepsCount : 16;

        List<TrackRowSave> rows = new List<TrackRowSave>();

        foreach (TrackType track in trackOrder)
        {
            TrackRowSave row = new TrackRowSave();
            row.track = track;

            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            for (int i = 0; i < data.stepsCount; i++)
            {
                bool active = pattern != null && pattern.IsCellActive(track, i);
                sb.Append(active ? '1' : '0');
            }

            row.steps = sb.ToString();
            rows.Add(row);
        }

        data.tracks = rows.ToArray();
        return data;
    }

    /// <summary>
    /// Применить загруженные данные к плееру и паттерну.
    /// </summary>
    private void ApplySaveData(PatternSaveData data)
    {
        if (data == null) return;

        // Восстанавливаем BPM и StepsPerBeat
        if (player != null)
        {
            player.SetBpm(data.bpm);
            player.SetStepsPerBeat(data.stepsPerBeat);
        }

        if (pattern == null)
            return;

        int targetSteps = data.stepsCount;
        int currentSteps = pattern.stepsCount;

        // Если размерность не совпадает, пока просто игнорируем лишние/недостающие шаги.
        int stepsToApply = Mathf.Min(targetSteps, currentSteps);

        // Для каждого трека пробегаем по шагам и синхронизируем состояние.
        foreach (TrackRowSave row in data.tracks)
        {
            TrackType track = row.track;
            string steps = row.steps ?? string.Empty;

            for (int i = 0; i < stepsToApply; i++)
            {
                bool shouldBeOn = (i < steps.Length) && steps[i] == '1';
                bool isNowOn = pattern.IsCellActive(track, i);

                if (shouldBeOn != isNowOn)
                {
                    // Toggle меняет состояние, поэтому вызываем только если оно отличается.
                    pattern.ToggleCell(track, i);
                }
            }
        }

        // Обновляем визуал всех StepButton в сцене.
        StepButton[] buttons = FindObjectsOfType<StepButton>();
        foreach (var btn in buttons)
        {
            btn.RefreshFromPattern();
        }
    }

    /// <summary>
    /// Получить полный путь к файлу сохранения.
    /// </summary>
    private string GetFilePath()
    {
        string dir = Application.persistentDataPath;
        return Path.Combine(dir, fileName);
    }

    /// <summary>
    /// Проверить и, по возможности, найти ссылки на player/pattern.
    /// </summary>
    private bool EnsureRefs()
    {
        if (player == null)
        {
            player = FindObjectOfType<SequencerPlayer>();
        }

        if (pattern == null)
        {
            pattern = PatternController.Instance ?? FindObjectOfType<PatternController>();
        }

        if (pattern == null)
        {
            Debug.LogError("PatternStorage: не найден PatternController в сцене.");
            return false;
        }

        return true;
    }
}
