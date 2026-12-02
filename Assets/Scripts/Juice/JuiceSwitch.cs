using TMPro;
using UnityEngine;
using UnityEngine.Rendering;

// Assignment 13: главный выключатель эффектов (кнопка "FX ON / FX OFF").
// Когда On = false: нет частиц, вспышки, тряски, hit stop и Volume.
// Все остальные скрипты Juice спрашивают JuiceSwitch.On перед работой.
public class JuiceSwitch : MonoBehaviour
{
    public static bool On = true;

    [SerializeField] TMP_Text label;   // надпись на кнопке (можно пустую)

    // Сбрасываем при старте игры, чтобы в редакторе не оставался старый OFF
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatic() { On = true; }

    void Start() { Apply(); }

    // Вызывается кнопкой
    public void Toggle()
    {
        On = !On;
        Apply();
    }

    void Apply()
    {
        if (label != null) label.text = On ? "FX ON" : "FX OFF";
        foreach (Volume v in FindObjectsByType<Volume>(FindObjectsSortMode.None)) v.enabled = On;
    }

    // Общий способ запустить частицы: у префаба Stop Action = Destroy, он убирает себя сам
    public static void Spawn(ParticleSystem fx, Vector3 position)
    {
        if (!On || fx == null) return;
        Instantiate(fx, position, Quaternion.identity);
    }
}
