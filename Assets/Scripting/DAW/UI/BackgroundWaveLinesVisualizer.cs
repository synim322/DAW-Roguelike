using System;
using UnityEngine;

/// <summary>
/// Визуализатор двигающихся волн на фоне для каждой дорожки:
/// Kick / Snare / Hat / Bass.
///
/// НЕ использует события и специальные методы в PatternController.
/// Берёт только:
/// - pattern.stepsCount
/// - pattern.IsCellActive(trackType, stepIndex)
///
/// Волна = LineRenderer с синусоидой:
/// - амплитуда зависит от числа активных шагов;
/// - фаза двигается по времени, поэтому волна «течёт».
///// </summary>
public class BackgroundWaveLinesVisualizer : MonoBehaviour
{
    [Header("Источник данных")]
    [Tooltip("Контроллер паттерна. Если оставить пустым — возьмём PatternController.Instance.")]
    public PatternController pattern;

    [Header("Общие настройки волн")]
    [Tooltip("Сколько точек в каждой волне (качество кривой).")]
    [Min(4)]
    public int pointsPerWave = 64;

    [Tooltip("Длина волны по оси X (в локальных координатах LineRenderer).")]
    public float waveLength = 10f;

    [Tooltip("Скорость движения волны по фазе.")]
    public float scrollSpeed = 1.0f;

    [Tooltip("Скорость сглаживания изменения амплитуды.")]
    public float amplitudeLerpSpeed = 5f;

    [Header("Настройки по трекам")]
    [Tooltip("Конфиги для Kick / Snare / Hat / Bass.")]
    public TrackWaveConfig[] waves;

    [Serializable]
    public class TrackWaveConfig
    {
        [Tooltip("Тип дорожки.")]
        public TrackType trackType;    // Kick / Snare / Hat / Bass

        [Tooltip("LineRenderer, который рисует волну.")]
        public LineRenderer line;

        [Header("Вид волны")]
        [Tooltip("Цвет линии.")]
        public Color color = Color.white;

        [Tooltip("Минимальная амплитуда, когда шагов почти нет.")]
        public float minAmplitude = 0.1f;

        [Tooltip("Максимальная амплитуда, когда почти все шаги включены.")]
        public float maxAmplitude = 1.0f;

        [Tooltip("Вертикальный сдвиг линии (чтобы развести волны друг над другом).")]
        public float verticalOffset = 0f;

        [Tooltip("Частота синуса (количество пиков на длину).")]
        public float frequency = 1.0f;

        // Текущее значение амплитуды (по факту, что рисуем)
        [NonSerialized] public float currentAmplitude;

        // Цель, к которой плавно идём
        [NonSerialized] public float targetAmplitude;

        // Смещение фазы (для движения волны)
        [NonSerialized] public float phaseOffset;
    }

    private void Awake()
    {
        // Если не указали pattern — пробуем взять синглтон.
        if (pattern == null)
        {
            pattern = PatternController.Instance;
        }

        if (waves == null) return;

        // Инициализируем линии
        foreach (var wave in waves)
        {
            if (wave == null || wave.line == null)
                continue;

            // Цвет
            wave.line.startColor = wave.color;
            wave.line.endColor = wave.color;

            // Локальное пространство — так проще управлять
            wave.line.useWorldSpace = false;

            wave.currentAmplitude = 0f;
            wave.targetAmplitude = 0f;
            wave.phaseOffset = 0f;

            // Кол-во точек из настроек
            wave.line.positionCount = pointsPerWave;
        }
    }

    private void Update()
    {
        // 1) Если нет pattern — пробуем заново взять Instance
        if (pattern == null)
        {
            pattern = PatternController.Instance;
            if (pattern == null)
                return; // ещё не создан
        }

        // 2) Пересчитываем целевую амплитуду для каждой волны
        RecalculateTargetAmplitudes();

        // 3) Обновляем фазу и рисуем линии
        float dt = Time.deltaTime;

        if (waves == null) return;

        foreach (var wave in waves)
        {
            if (wave == null || wave.line == null)
                continue;

            // Движение по фазе (анимация)
            wave.phaseOffset += scrollSpeed * dt;

            // Плавно идём к targetAmplitude
            wave.currentAmplitude = Mathf.Lerp(
                wave.currentAmplitude,
                wave.targetAmplitude,
                dt * amplitudeLerpSpeed
            );

            // Перестраиваем линию
            RebuildWaveLine(wave);
        }
    }

    /// <summary>
    /// Для каждого трека считаем, сколько шагов включено,
    /// и на основе этого выставляем targetAmplitude.
    /// </summary>
    private void RecalculateTargetAmplitudes()
    {
        if (pattern == null || waves == null)
            return;

        int totalSteps = Mathf.Max(1, pattern.stepsCount); // защита от деления на 0

        foreach (var wave in waves)
        {
            if (wave == null || wave.line == null)
                continue;

            // Считаем активные шаги через IsCellActive
            int activeSteps = 0;
            for (int i = 0; i < totalSteps; i++)
            {
                if (pattern.IsCellActive(wave.trackType, i))
                    activeSteps++;
            }

            // Нормализуем [0..1]
            float normalized = Mathf.Clamp01((float)activeSteps / totalSteps);

            // Мапим в амплитуду
            wave.targetAmplitude = Mathf.Lerp(wave.minAmplitude, wave.maxAmplitude, normalized);
        }
    }

    /// <summary>
    /// Строим синусоиду для одной линии.
    /// </summary>
    private void RebuildWaveLine(TrackWaveConfig wave)
    {
        int count = pointsPerWave;
        if (count < 2) count = 2;

        wave.line.positionCount = count;

        float halfLength = waveLength * 0.5f;

        for (int i = 0; i < count; i++)
        {
            float t = (float)i / (count - 1);  // 0..1
                                               // X от -halfLength до +halfLength
            float x = Mathf.Lerp(-halfLength, halfLength, t);

            float angle = x * wave.frequency + wave.phaseOffset;
            float y = Mathf.Sin(angle) * wave.currentAmplitude + wave.verticalOffset;

            wave.line.SetPosition(i, new Vector3(x, y, 0f));
        }
    }
}
