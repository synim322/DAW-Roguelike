using UnityEngine;

/// <summary>
/// Простая инициализация для мобильных платформ:
/// - фиксируем ориентацию (LandscapeLeft);
/// - ставим целевой FPS;
/// - запрещаем гаснуть экран.
/// Вешается на пустой объект на первой сцене (например, HelloDAW).
/// </summary>
public class MobileBootstrap : MonoBehaviour
{
    [Header("Настройки FPS")]
    [Tooltip("Целевая частота кадров для мобильной версии.")]
    public int targetFrameRate = 60;

    [Header("Ориентация экрана")]
    [Tooltip("Разрешить ли авто-поворот (портрет/ландшафт).")]
    public bool allowAutoRotate = false;

    private void Awake()
    {
        // Ориентация — только ландшафт (горизонтально), как для DAW.
        Screen.orientation = ScreenOrientation.LandscapeLeft;

        if (!allowAutoRotate)
        {
            Screen.autorotateToPortrait = false;
            Screen.autorotateToPortraitUpsideDown = false;
            Screen.autorotateToLandscapeLeft = true;
            Screen.autorotateToLandscapeRight = true;
        }

        // Фиксируем целевой FPS.
        if (targetFrameRate > 0)
            Application.targetFrameRate = targetFrameRate;

        // Не даём экрану погаснуть во время игры.
        Screen.sleepTimeout = SleepTimeout.NeverSleep;
    }
}
