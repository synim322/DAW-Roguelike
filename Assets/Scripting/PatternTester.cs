using UnityEngine;

public class PatternTester : MonoBehaviour
{
    private PatternData pattern;

    void Start()
    {
        pattern = new PatternData(16);

        // Включаем несколько шагов
        pattern.ToggleCell(TrackType.Kick, 0);
        pattern.ToggleCell(TrackType.Snare, 4);
        pattern.ToggleCell(TrackType.Hat, 2);
        pattern.ToggleCell(TrackType.Bass, 7); // твоя строка


        Debug.Log("Kick step 0: " + pattern.GetTrack(TrackType.Kick).steps[0]);
        Debug.Log("Snare step 4: " + pattern.GetTrack(TrackType.Snare).steps[4]);
        Debug.Log("Hat step 2: " + pattern.GetTrack(TrackType.Hat).steps[2]);
        Debug.Log("Bass step 0: " + pattern.GetTrack(TrackType.Bass).steps[0]); // должно быть False
    }
}
