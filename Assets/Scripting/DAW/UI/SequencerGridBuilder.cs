using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(GridLayoutGroup))]
public class SequencerGridBuilder : MonoBehaviour
{
    // Префаб одной ячейки шага (кнопка со StepButton).
    public StepButton stepButtonPrefab;

    // Сколько шагов по горизонтали (столбцов).
    public int stepsPerTrack = 16;

    // === Спрайты для цветов дорожек ===

    // Общий тёмный спрайт для выключенного шага.
    public Sprite inactiveSprite;

    // Цветные активные спрайты для каждой дорожки.
    public Sprite kickActiveSprite;
    public Sprite snareActiveSprite;
    public Sprite hatActiveSprite;
    public Sprite bassActiveSprite;

    // Порядок дорожек сверху вниз.
    private TrackType[] trackOrder = new TrackType[]
    {
        TrackType.Kick,
        TrackType.Snare,
        TrackType.Hat,
        TrackType.Bass
    };

    private void Start()
    {
        BuildGrid();
    }

    private void BuildGrid()
    {
        if (stepButtonPrefab == null)
        {
            Debug.LogError("SequencerGridBuilder: не назначен stepButtonPrefab.");
            return;
        }

        // Для каждой дорожки (строки)
        for (int row = 0; row < trackOrder.Length; row++)
        {
            TrackType currentTrack = trackOrder[row];

            // Для каждого шага (столбца)
            for (int col = 0; col < stepsPerTrack; col++)
            {
                // Создаём копию префаба как дочерний объект this.transform
                StepButton newButton = Instantiate(stepButtonPrefab, transform);

                // Настраиваем адрес ячейки
                newButton.trackType = currentTrack;
                newButton.stepIndex = col;

                // Назначаем спрайты
                newButton.inactiveSprite = inactiveSprite;
                newButton.activeSprite = GetActiveSpriteForTrack(currentTrack);

                // Для удобства — имя в иерархии
                newButton.gameObject.name = $"{currentTrack}_step_{col}";
            }
        }

        Debug.Log("SequencerGridBuilder: сетка шагов создана.");
    }

    // Выбираем активный спрайт по типу дорожки.
    private Sprite GetActiveSpriteForTrack(TrackType type)
    {
        switch (type)
        {
            case TrackType.Kick:
                return kickActiveSprite;
            case TrackType.Snare:
                return snareActiveSprite;
            case TrackType.Hat:
                return hatActiveSprite;
            case TrackType.Bass:
                return bassActiveSprite;
            default:
                return kickActiveSprite; // безопасный фолбэк
        }
    }
}
