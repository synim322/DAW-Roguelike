using UnityEngine;

public enum TrackType
{
    Kick,   // 0
    Snare,  // 1
    Hat,    // 2
    Bass    // 3
}

// Обычный класс-данные, НЕ MonoBehaviour
public class TrackData
{
    public string name;
    public int stepsCount;
    public bool[] steps;

    public TrackData(string name, int stepsCount)
    {
        this.name = name;
        this.stepsCount = stepsCount;
        steps = new bool[stepsCount];
    }

    public void ToggleStep(int index)
    {
        steps[index] = !steps[index];
    }
}

public class PatternData
{
    public int stepsCount;      // Сколько шагов в паттерне (обычно 16)
    public TrackData[] tracks;  // Массив треков: 4 штуки — Kick/Snare/Hat/Bass

    public PatternData(int stepsCount)
    {
        this.stepsCount = stepsCount;

        // создаём массив на 4 трека
        tracks = new TrackData[4];

        tracks[0] = new TrackData("Kick", stepsCount);
        tracks[1] = new TrackData("Snare", stepsCount);
        tracks[2] = new TrackData("Hat", stepsCount);
        tracks[3] = new TrackData("Bass", stepsCount);
    }
    public TrackData GetTrack(TrackType type)
    {
        // (int)type превращает Kick/Snare/... в число 0–3
        return tracks[(int)type];
    }

    public void ToggleCell(TrackType trackType, int stepIndex)
    {
        // trackType -> Kick/Snare/Hat/Bass
        // stepIndex -> номер шага (0–15)
        GetTrack(trackType).ToggleStep(stepIndex);
    }

    public void PrintTrack(TrackType type)
    {
        TrackData track = GetTrack(type);

        string line = type + ": ";

        for (int i = 0; i < stepsCount; i++)
        {
            // если шаг включён — пишем "X", если выключен — "."
            if (track.steps[i])
                line += "X ";
            else
                line += ". ";
        }

        Debug.Log(line);
    }
}

// Класс-скрипт, который висит на GameObject
public class TrackTester : MonoBehaviour
{
    //private TrackData kickTrack;
    private PatternData pattern;

    void Start()
    {
        pattern = new PatternData(16);

        // включаем несколько шагов
        pattern.ToggleCell(TrackType.Kick, 0);
        pattern.ToggleCell(TrackType.Snare, 4);
        pattern.ToggleCell(TrackType.Hat, 2);
        pattern.ToggleCell(TrackType.Bass, 7);

        // печатаем треки в консоль
        pattern.PrintTrack(TrackType.Kick);
        pattern.PrintTrack(TrackType.Snare);
        pattern.PrintTrack(TrackType.Hat);
        pattern.PrintTrack(TrackType.Bass);
    }
}
