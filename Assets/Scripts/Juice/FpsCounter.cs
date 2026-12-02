using TMPro;
using UnityEngine;

// Assignment 13: счётчик FPS в углу и ограничение 60 кадров.
public class FpsCounter : MonoBehaviour
{
    [SerializeField] TMP_Text label;
    [SerializeField] float refreshTime = 0.5f;   // с, как часто обновлять число

    float _time;
    int _frames;

    // Работает во всех сценах, даже без FpsCounter
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Setup()
    {
        QualitySettings.vSyncCount = 0;    // иначе в редакторе targetFrameRate не работает
        Application.targetFrameRate = 60;
    }

    void Update()
    {
        // unscaled: число не зависит от паузы и hit stop
        _time += Time.unscaledDeltaTime;
        _frames++;
        if (_time < refreshTime) return;

        label.text = "FPS " + Mathf.RoundToInt(_frames / _time);
        _time = 0f;
        _frames = 0;
    }
}
