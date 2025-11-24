using UnityEngine;
using UnityEngine.UI;

public class TrackVolumeUI : MonoBehaviour
{
    [Header("Связь")]
    public SequencerPlayer player;
    public TrackType trackType;   // для какой дорожки этот фейдер
    public Slider slider;         // сам UI-слайдер

    private void Awake()
    {
        if (slider == null)
            slider = GetComponent<Slider>();
    }

    private void Start()
    {
        if (player == null)
            player = SequencerPlayer.Instance;

        if (player == null || slider == null)
        {
            Debug.LogWarning("TrackVolumeUI: нет player или slider.");
            return;
        }

        // инициализируем слайдер текущим значением громкости дорожки
        slider.minValue = 0f;
        slider.maxValue = 1f;
        slider.value = player.GetTrackVolume(trackType);

        // подписываемся на изменение
        slider.onValueChanged.AddListener(OnSliderValueChanged);
    }

    private void OnDestroy()
    {
        if (slider != null)
            slider.onValueChanged.RemoveListener(OnSliderValueChanged);
    }

    private void OnSliderValueChanged(float value)
    {
        if (player == null) return;

        player.SetTrackVolume(trackType, value);

        // === НОВОЕ: регистрируем изменение громкости как действие ===
        if (GrooveScoreManager.Instance != null)
        {
            GrooveScoreManager.Instance.RegisterVolumeChange(trackType);
        }
    }
}
