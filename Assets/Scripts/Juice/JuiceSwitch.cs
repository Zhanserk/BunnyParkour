using TMPro;
using UnityEngine;
using UnityEngine.Rendering;

public class JuiceSwitch : MonoBehaviour
{
    public static bool On = true;

    [SerializeField] TMP_Text label; 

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

    public static void Spawn(ParticleSystem fx, Vector3 position)
    {
        if (!On || fx == null) return;
        Instantiate(fx, position, Quaternion.identity);
    }
}
