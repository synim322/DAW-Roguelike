using System;
using UnityEngine;

[Serializable]
public class TrackRowSave
{
    public TrackType track; // Kick / Snare / Hat / Bass
    public string steps;    // строка из '0' и '1' длиной stepsCount
}

[Serializable]
public class PatternSaveData
{
    public float bpm;
    public int stepsPerBeat;
    public int stepsCount;

    public TrackRowSave[] tracks;
}
