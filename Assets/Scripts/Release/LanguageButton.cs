using TMPro;
using UnityEngine;

public class LanguageButton : MonoBehaviour
{
    [SerializeField] TMP_Text label;

    void Start()
    {
        label.text = Loc.CurrentName;
    }

    public void Next()
    {
        Loc.Next();
    }
}
