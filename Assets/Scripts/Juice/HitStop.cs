using System.Collections;
using UnityEngine;

public class HitStop : MonoBehaviour
{
    static HitStop _instance;

    [SerializeField] float stopTime = 0.05f;   // с

    bool _active;

    void Awake() { _instance = this; }

    void OnDisable()
    {
        Time.timeScale = 1f;
        _active = false;
    }

    public static void Do()
    {
        if (!JuiceSwitch.On || _instance == null) return;
        if (Time.timeScale == 0f) return;   
        if (_instance._active) return;      
        _instance.StartCoroutine(_instance.Run());
    }

    public static void Cancel()
    {
        if (_instance == null) return;
        _instance.StopAllCoroutines();
        _instance._active = false;
    }

    IEnumerator Run()
    {
        _active = true;
        Time.timeScale = 0f;
        yield return new WaitForSecondsRealtime(stopTime);
        Time.timeScale = 1f;
        _active = false;
    }
}
