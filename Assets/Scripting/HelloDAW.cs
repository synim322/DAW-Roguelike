using UnityEngine;                // Подключаем Unity API

public class HelloDAW : MonoBehaviour
{
    public string trackName = "Kick";  // Публичная переменная (видна в инспекторе)
    private int bpm = 120;             // Приватная переменная (только внутри кода)

    void Start()
    {
        // Start вызывается один раз при запуске сцены/активации объекта
        Debug.Log("Игра запущена. Трек: " + trackName + ", BPM: " + bpm);
    }

    void Update()
    {
        // Update вызывается каждый кадр
        //Debug.Log("Кадр обновлён");
    }
}