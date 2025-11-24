using UnityEngine;
using TMPro;
using System.Globalization;

public class SequencerTransportUI : MonoBehaviour
{
    [Header("Связь с плеером")]
    public SequencerPlayer player;

    [Header("Поля ввода")]
    public TMP_InputField bpmInputField;          // поле под BPM
    public TMP_InputField stepsPerBeatInputField; // поле под шаги на удар

    private void Start()
    {
        if (player == null)
        {
            player = FindObjectOfType<SequencerPlayer>();
        }

        if (player != null)
        {
            if (bpmInputField != null)
                bpmInputField.text = Mathf.RoundToInt(player.bpm).ToString();

            if (stepsPerBeatInputField != null)
                stepsPerBeatInputField.text = player.stepsPerBeat.ToString();
        }
    }

    public void OnBpmInputEndEdit(string _)
    {
        if (bpmInputField == null)
        {
            Debug.LogWarning("[UI] bpmInputField == null");
            return;
        }

        // Берём текст прямо из поля
        string rawText = bpmInputField.text;

        Debug.Log("[UI] OnBpmInputEndEdit raw: '" + rawText + "'");

        if (player == null) return;

        // поддержим и точку, и запятую
        rawText = rawText.Replace(',', '.');

        if (float.TryParse(rawText, NumberStyles.Float, CultureInfo.InvariantCulture, out float value))
        {
            player.SetBpm(value);

            // === НОВОЕ: регистрируем изменение BPM как действие ===
            if (GrooveScoreManager.Instance != null)
            {
                GrooveScoreManager.Instance.RegisterBpmChange(player.bpm);
            }
        }
        else
        {
            Debug.LogWarning("[UI] Некорректный BPM: " + rawText);
            // вернём старое значение
            bpmInputField.text = Mathf.RoundToInt(player.bpm).ToString();
        }
    }


    public void OnStepsPerBeatEndEdit(string _)
    {
        if (stepsPerBeatInputField == null)
        {
            Debug.LogWarning("[UI] stepsPerBeatInputField == null");
            return;
        }

        string rawText = stepsPerBeatInputField.text;

        Debug.Log("[UI] OnStepsPerBeatEndEdit raw: '" + rawText + "'");

        if (player == null) return;

        if (int.TryParse(rawText, out int value))
        {
            player.SetStepsPerBeat(value);

            // === НОВОЕ: регистрируем изменение StepsPerBeat как действие ===
            if (GrooveScoreManager.Instance != null)
            {
                GrooveScoreManager.Instance.RegisterStepsPerBeatChange(player.stepsPerBeat);
            }
        }
        else
        {
            Debug.LogWarning("[UI] Некорректный StepsPerBeat: " + rawText);
            stepsPerBeatInputField.text = player.stepsPerBeat.ToString();
        }
    }
}
