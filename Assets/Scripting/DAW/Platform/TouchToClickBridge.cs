using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Мостик тач-ввода в UI:
/// - Для каждого нажатия по экрану делаем Raycast по Canvas
///   и вручную шлём PointerClick в первый попавшийся UI-элемент.
/// Нужен на случай, если StandaloneInputModule / EventSystem
/// на WebGL/мобиле ведут себя нестабильно.
/// </summary>
public class TouchToClickBridge : MonoBehaviour
{
    [Tooltip("Явная ссылка на EventSystem (если не задано, возьмём EventSystem.current).")]
    public EventSystem eventSystem;

    [Tooltip("GraphicRaycaster Canvas'а с UI. Если не задан, найдём автоматически.")]
    public GraphicRaycaster raycaster;

    // Временный список результатов Raycast
    private readonly List<RaycastResult> raycastResults = new List<RaycastResult>();

    private void Awake()
    {
        if (eventSystem == null)
            eventSystem = EventSystem.current;

        if (raycaster == null)
            raycaster = FindObjectOfType<GraphicRaycaster>();
    }

    private void Update()
    {
        // На десктопе, где есть мышь, обычно это не нужно.
        // Ограничимся мобильными и WebGL.
#if UNITY_WEBGL || UNITY_ANDROID || UNITY_IOS
        HandleTouches();
#endif
    }

    private void HandleTouches()
    {
        if (eventSystem == null || raycaster == null)
            return;

        if (Input.touchCount == 0)
            return;

        for (int i = 0; i < Input.touchCount; i++)
        {
            Touch t = Input.GetTouch(i);

            // Нас интересует момент "тапа" — начало касания.
            if (t.phase != TouchPhase.Began)
                continue;

            // Готовим PointerEventData под координаты тапа.
            PointerEventData data = new PointerEventData(eventSystem)
            {
                position = t.position
            };

            raycastResults.Clear();
            raycaster.Raycast(data, raycastResults);

            if (raycastResults.Count == 0)
                continue;

            // Берём первый UI-объект под пальцем.
            GameObject target = raycastResults[0].gameObject;

            // Отправляем ему событие клика, как будто нажали мышью.
            ExecuteEvents.Execute(target, data, ExecuteEvents.pointerClickHandler);
        }
    }
}
