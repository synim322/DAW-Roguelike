using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(GridLayoutGroup))]
public class TrackHeaderColumnBuilder : MonoBehaviour
{
    public TrackHeaderUI headerPrefab;

    public Color kickColor = new Color(0.0f, 0.9f, 0.9f); // подгони под свои
    public Color snareColor = new Color(1.0f, 0.6f, 0.0f);
    public Color hatColor = new Color(1.0f, 0.3f, 0.8f);
    public Color bassColor = new Color(0.5f, 0.5f, 1.0f);

    private TrackType[] trackOrder = new TrackType[]
    {
        TrackType.Kick,
        TrackType.Snare,
        TrackType.Hat,
        TrackType.Bass
    };

    private void Start()
    {
        Build();
    }

    private void Build()
    {
        if (headerPrefab == null)
        {
            Debug.LogError("TrackHeaderColumnBuilder: не назначен headerPrefab.");
            return;
        }

        for (int i = 0; i < trackOrder.Length; i++)
        {
            TrackType type = trackOrder[i];

            TrackHeaderUI header = Instantiate(headerPrefab, transform);
            header.Setup(type, GetColorFor(type));
            header.gameObject.name = "Header_" + type;
        }
    }

    private Color GetColorFor(TrackType type)
    {
        switch (type)
        {
            case TrackType.Kick: return kickColor;
            case TrackType.Snare: return snareColor;
            case TrackType.Hat: return hatColor;
            case TrackType.Bass: return bassColor;
            default: return Color.white;
        }
    }
}
