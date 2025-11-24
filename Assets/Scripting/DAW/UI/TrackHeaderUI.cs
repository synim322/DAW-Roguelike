using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TrackHeaderUI : MonoBehaviour
{
    [Header("Ссылки UI")]
    public TMP_Text label;        // надпись KICK / SNARE / HAT / BASS
    public Image background;      // фон заголовка
    public Image muteIcon;        // иконка mute
    public Button muteButton;     // кнопка mute

    [Header("Цвета mute")]
    public Color muteOffColor = Color.white;  // иконка, когда трек звучит
    public Color muteOnColor = Color.red;     // иконка, когда трек заглушён

    // для какой дорожки этот header
    [HideInInspector] public TrackType trackType;

    private SequencerPlayer player;

    private void Awake()
    {
        player = SequencerPlayer.Instance;

        // на всякий случай попробуем найти компоненты автоматически
        if (muteButton == null && muteIcon != null)
            muteButton = muteIcon.GetComponent<Button>();
    }

    private void OnEnable()
    {
        if (muteButton != null)
            muteButton.onClick.AddListener(OnMuteClicked);
    }

    private void OnDisable()
    {
        if (muteButton != null)
            muteButton.onClick.RemoveListener(OnMuteClicked);
    }

    // Вызывается из билдера колонок при создании заголовка
    public void Setup(TrackType type, Color bgColor)
    {
        trackType = type;

        if (label != null)
            label.text = type.ToString().ToUpper();

        if (background != null)
            background.color = bgColor;

        // обновляем внешний вид исходя из текущего состояния mute в плеере
        player = SequencerPlayer.Instance;
        RefreshMuteVisual();
    }

    // Обработчик нажатия кнопки mute
    private void OnMuteClicked()
    {
        if (player == null)
            player = SequencerPlayer.Instance;

        if (player == null)
        {
            Debug.LogWarning("TrackHeaderUI: нет SequencerPlayer.");
            return;
        }

        // берём текущее состояние, инвертируем и сохраняем
        bool currentMuted = player.GetTrackMuted(trackType);
        bool newMuted = !currentMuted;
        player.SetTrackMuted(trackType, newMuted);

        RefreshMuteVisual();

        // === НОВОЕ: регистрируем переключение mute как действие ===
        if (GrooveScoreManager.Instance != null)
        {
            GrooveScoreManager.Instance.RegisterMuteToggle(trackType, newMuted);
        }
    }

    // Обновление цвета иконки/надписи в зависимости от mute
    private void RefreshMuteVisual()
    {
        bool isMuted = false;

        if (player != null)
            isMuted = player.GetTrackMuted(trackType);

        if (muteIcon != null)
            muteIcon.color = isMuted ? muteOnColor : muteOffColor;

        // чуть притушим подпись, когда muted
        if (label != null)
        {
            var c = label.color;
            c.a = isMuted ? 0.5f : 1f;
            label.color = c;
        }
    }
}
