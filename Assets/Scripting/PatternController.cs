using UnityEngine;

// Этот класс будет жить ОДИН раз на сцене и хранить PatternData.
public class PatternController : MonoBehaviour
{
    // Сколько шагов в паттерне (столбцов). Для MVP = 16.
    public int stepsCount = 16;

    // Синглтон — удобный способ добраться до контроллера из других скриптов.
    public static PatternController Instance { get; private set; }

    // Внутренняя модель паттерна: все 4 трека и их шаги.
    private PatternData pattern;

    private void Awake()
    {
        // Делаем из этого объекта "единственный экземпляр".
        if (Instance != null && Instance != this)
        {
            Debug.LogWarning("В сцене уже есть PatternController, лишний будет уничтожен.");
            Destroy(gameObject);
            return;
        }

        Instance = this;

        // Создаём паттерн на заданное количество шагов.
        pattern = new PatternData(stepsCount);
    }

    // Вызывается кнопками: переключить ячейку и вывести трек в консоль.
    public void ToggleCell(TrackType trackType, int stepIndex)
    {
        pattern.ToggleCell(trackType, stepIndex);

        // Для наглядности каждый раз печатаем строку трека.
        pattern.PrintTrack(trackType);
    }

    // На будущее: можно спрашивать состояние ячейки (для подсветки кнопок).
    public bool IsCellActive(TrackType trackType, int stepIndex)
    {
        return pattern.GetTrack(trackType).steps[stepIndex];
    }
}
