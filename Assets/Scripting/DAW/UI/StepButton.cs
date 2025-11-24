using UnityEngine;
using UnityEngine.UI;

public class StepButton : MonoBehaviour
{
    // === ЛОГИКА ШАГА ===
    public TrackType trackType;   // Kick / Snare / Hat / Bass
    public int stepIndex;         // номер шага: 0–15

    // === СПРАЙТЫ СОСТОЯНИЯ ШАГА ===
    public Sprite inactiveSprite; // тёмный
    public Sprite activeSprite;   // цветной (по дорожке)

    // === ЦВЕТА ПОДСВЕТКИ ПЛЕЙХЕДА ===
    [Header("Highlight")]
    public Color normalColor = Color.white;          // обычный цвет
    public Color highlightColor = Color.yellow;      // цвет колонки, где сейчас плейхед

    private Image buttonImage;

    private void Awake()
    {
        buttonImage = GetComponent<Image>();
    }

    private void Start()
    {
        RefreshVisual();
    }

    private void Update()
    {
        RefreshHighlight();
    }

    public void OnClick()
    {
        Debug.Log($"Нажата ячейка. Track = {trackType}, Step = {stepIndex}");

        if (PatternController.Instance == null)
        {
            Debug.LogWarning("PatternController.Instance == null. Нет контроллера паттерна в сцене.");
            return;
        }

        // Меняем состояние шага в данных
        PatternController.Instance.ToggleCell(trackType, stepIndex);

        // Обновляем спрайт (X/.)
        RefreshVisual();

        // === НОВОЕ: регистрируем действие для системы счёта ===
        if (GrooveScoreManager.Instance != null)
        {
            bool isActiveNow = PatternController.Instance.IsCellActive(trackType, stepIndex);
            GrooveScoreManager.Instance.RegisterStepEdit(trackType, stepIndex, isActiveNow);
        }
    }

    // Выбор спрайта по активности шага
    private void RefreshVisual()
    {
        if (buttonImage == null || PatternController.Instance == null)
            return;

        bool isActive = PatternController.Instance.IsCellActive(trackType, stepIndex);

        buttonImage.sprite = isActive ? activeSprite : inactiveSprite;

        // После смены спрайта сразу обновим подсветку,
        // чтобы цвет не "откатился"
        RefreshHighlight();
    }

    // Подсветка текущего столбца по currentStepIndex
    private void RefreshHighlight()
    {
        if (buttonImage == null) return;

        SequencerPlayer player = SequencerPlayer.Instance;

        bool isCurrentColumn =
            player != null &&
            player.isPlaying &&
            stepIndex == player.currentStepIndex;

        buttonImage.color = isCurrentColumn ? highlightColor : normalColor;
    }

    public void RefreshFromPattern()
    {
        RefreshVisual();
    }
}
