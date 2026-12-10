using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class Loc
{
    static readonly Dictionary<string, string[]> words = new Dictionary<string, string[]>
    {
        { "BUNNY PARKOUR",   new[] { "ҚОЯН ПАРКУРЫ",     "БАННИ ПАРКУР",      "BUNNY PARKOUR" } },
        { "PLAY",            new[] { "ОЙНАУ",            "ИГРАТЬ",            "PLAY" } },
        { "QUIT",            new[] { "ШЫҒУ",             "ВЫХОД",             "QUIT" } },
        { "MUSIC",           new[] { "МУЗЫКА",           "МУЗЫКА",            "MUSIC" } },
        { "SOUNDS",          new[] { "ДЫБЫСТАР",         "ЗВУКИ",             "SOUNDS" } },
        { "RESET PROGRESS",  new[] { "ПРОГРЕСТІ ӨШІРУ",  "СБРОСИТЬ ПРОГРЕСС", "RESET PROGRESS" } },
        { "Are you sure?",   new[] { "Сенімдісіз бе?",   "Вы уверены?",       "Are you sure?" } },
        { "All levels will be locked again.", new[] { "Барлық деңгейлер қайта жабылады.", "Все уровни снова закроются.", "All levels will be locked again." } },
        { "Yes",             new[] { "Иә",               "Да",                "Yes" } },
        { "No",              new[] { "Жоқ",              "Нет",               "No" } },
        { "PRIVACY",         new[] { "ҚҰПИЯЛЫЛЫҚ",       "КОНФИДЕНЦИАЛЬНОСТЬ","PRIVACY" } },
        { "LEVEL",           new[] { "ДЕҢГЕЙ",           "УРОВЕНЬ",           "LEVEL" } },
        { "Locked",          new[] { "Жабық",            "Закрыто",           "Locked" } },
        { "Best",            new[] { "Үздік",            "Лучшее",            "Best" } },
        { "s",               new[] { "с",                "с",                 "s" } },
        { "LEVEL 1 - EASY",  new[] { "1-ДЕҢГЕЙ - ОҢАЙ",  "УРОВЕНЬ 1 - ЛЕГКО", "LEVEL 1 - EASY" } },
        { "LEVEL 2 - MEDIUM",new[] { "2-ДЕҢГЕЙ - ОРТАША","УРОВЕНЬ 2 - СРЕДНЕ","LEVEL 2 - MEDIUM" } },
        { "LEVEL 3 - HARD",  new[] { "3-ДЕҢГЕЙ - ҚИЫН",  "УРОВЕНЬ 3 - СЛОЖНО","LEVEL 3 - HARD" } },
        { "PAUSED",          new[] { "ҮЗІЛІС",           "ПАУЗА",             "PAUSED" } },
        { "Resume",          new[] { "Жалғастыру",       "Продолжить",        "Resume" } },
        { "Restart",         new[] { "Қайта бастау",     "Заново",            "Restart" } },
        { "Menu",            new[] { "Мәзір",            "Меню",              "Menu" } },
        { "MENU",            new[] { "МӘЗІР",            "МЕНЮ",              "MENU" } },
        { "YOU WIN!",        new[] { "ЖЕҢДІҢ!",          "ПОБЕДА!",           "YOU WIN!" } },
        { "HP",              new[] { "ӨМІР",             "ЖИЗНИ",             "HP" } },
        { "Carrots",         new[] { "Сәбіз",            "Морковки",          "Carrots" } },
        { "YOU FELL!",       new[] { "ҚҰЛАДЫҢ!",         "ТЫ ПРОИГРАЛ!",      "YOU FELL!" } },
        { "+1 life (ad)",    new[] { "+1 өмір (жарнама)","+1 жизнь (реклама)","+1 life (ad)" } },
    };

    static readonly string[] codes = { "kk", "ru", "en" };
    static readonly string[] names = { "ҚАЗ", "РУС", "ENG" };

    static int Index
    {
        get
        {
            int i = System.Array.IndexOf(codes, SaveSystem.Data.language);
            return i < 0 ? 0 : i;
        }
    }

    public static string CurrentName => names[Index];

    public static string T(string en)
    {
        if (words.TryGetValue(en, out string[] w)) return w[Index];
        return en;
    }

    public static void Next()
    {
        SaveSystem.Data.language = codes[(Index + 1) % codes.Length];
        SaveSystem.Save();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Hook()
    {
        SceneManager.sceneLoaded += (scene, mode) => TranslateScene();
    }

    static void TranslateScene()
    {
        foreach (TMP_Text t in Object.FindObjectsByType<TMP_Text>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            t.text = T(t.text);
    }
}
