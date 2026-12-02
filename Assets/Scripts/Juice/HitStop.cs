using System.Collections;
using UnityEngine;

// Assignment 13: hit stop - игра замирает на 0.05 с при ударе.
// Ждём WaitForSecondsRealtime: обычный WaitForSeconds при timeScale 0 никогда бы не закончился.
public class HitStop : MonoBehaviour
{
    static HitStop _instance;

    [SerializeField] float stopTime = 0.05f;   // с, реальное время

    bool _active;

    void Awake() { _instance = this; }

    // Сцена закрывается или объект выключен - время всегда возвращаем
    void OnDisable()
    {
        Time.timeScale = 1f;
        _active = false;
    }

    public static void Do()
    {
        if (!JuiceSwitch.On || _instance == null) return;
        if (Time.timeScale == 0f) return;   // пауза: ничего не трогаем
        if (_instance._active) return;      // уже идёт
        _instance.StartCoroutine(_instance.Run());
    }

    // Зовёт PauseMenu: если пауза нажата во время hit stop, он не должен сам снять паузу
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
