using TMPro;
using UnityEngine;

// Assignment 14-15, Part C: одна кнопка в меню, нажал -> следующий язык.
public class LanguageButton : MonoBehaviour
{
    [SerializeField] TMP_Text label;   // текст на кнопке: ҚАЗ / РУС / ENG

    void Start()
    {
        label.text = Loc.CurrentName;
    }

    public void Next()   // Button -> On Click
    {
        Loc.Next();
    }
}
