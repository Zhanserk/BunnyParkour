using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class UiClickSound : MonoBehaviour
{
    void Awake()
    {
        GetComponent<Button>().onClick.AddListener(Click);
    }

    void Click()
    {
        if (SoundManager.Instance != null) SoundManager.Instance.PlayClick();
    }
}
