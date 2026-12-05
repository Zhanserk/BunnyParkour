using TMPro;
using UnityEngine;

public class FpsCounter : MonoBehaviour
{
    [SerializeField] TMP_Text label;
    [SerializeField] float refreshTime = 0.5f;  
    float _time;
    int _frames;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Setup()
    {
        QualitySettings.vSyncCount = 0;  
        Application.targetFrameRate = 60;
    }

    void Update()
    {
        _time += Time.unscaledDeltaTime;
        _frames++;
        if (_time < refreshTime) return;

        label.text = "FPS " + Mathf.RoundToInt(_frames / _time);
        _time = 0f;
        _frames = 0;
    }
}
