using UnityEngine;

/// <summary>
/// Очень простой тест: рисует одну зелёную линию через LineRenderer.
/// Никаких паттернов, волн и т.д.
/// </summary>
[RequireComponent(typeof(LineRenderer))]
public class TestLineRendererSimple : MonoBehaviour
{
    private void Start()
    {
        LineRenderer lr = GetComponent<LineRenderer>();

        // Рисуем в ЛОКАЛЬНЫХ координатах объекта
        lr.useWorldSpace = false;

        // Две точки
        lr.positionCount = 2;

        // Толщина линии (чтобы точно была видна)
        lr.startWidth = 0.1f;
        lr.endWidth = 0.1f;

        // Материал — простой спрайтовый (в URP и в обычном рендере виден)
        lr.material = new Material(Shader.Find("Sprites/Default"));

        // Цвет линии
        lr.startColor = Color.green;
        lr.endColor = Color.green;

        // Линия от (-5, 0) до (5, 0) в локальных координатах объекта
        lr.SetPosition(0, new Vector3(-5f, 0f, 0f));
        lr.SetPosition(1, new Vector3(5f, 0f, 0f));
    }
}
