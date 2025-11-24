using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Кнопка переключения полноэкранного режима для WebGL.
/// На других платформах прячется автоматически.
/// </summary>
[RequireComponent(typeof(Button))]
public class WebGLFullscreenButton : MonoBehaviour
{
    private Button button;

    private void Awake()
    {
        button = GetComponent<Button>();

#if UNITY_WEBGL && !UNITY_EDITOR
        button.onClick.AddListener(ToggleFullscreen);
#else
        // В редакторе и на не-WebGL платформах кнопку просто скрываем.
        gameObject.SetActive(false);
#endif
    }

#if UNITY_WEBGL && !UNITY_EDITOR
    private void ToggleFullscreen()
    {
        Screen.fullScreen = !Screen.fullScreen;
    }
#endif
}
