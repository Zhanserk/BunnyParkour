using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using TMPro;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Assignment 14-15: вся ручная работа из RELEASE_STEPS.md одним скриптом.
// Меню Bunny/Release/1..6. Нажимать по порядку. Каждый пункт можно повторять: дублей не будет.
// Файл лежит в Editor, в сборку на телефон не попадает.
public static class ReleaseSetup
{
    // ТОЛЬКО тестовые ID Google
    const string TestAndroidAppId = "ca-app-pub-3940256099942544~3347511713";
    const string TestIosAppId = "ca-app-pub-3940256099942544~1458002511";
    const string TestPublisher = "3940256099942544";

    const string NotoTtf = "Assets/Fonts/NotoSans-Black.ttf";
    const string NotoAsset = "Assets/Fonts/NotoSans-Black SDF.asset";
    const string LilitaAsset = "Assets/Fonts/LilitaOne SDF.asset";
    const string IconSource = "docs/store/icon_512.png";
    const string IconPath = "Assets/Art/UI/AppIcon.png";
    const string PackageName = "com.qoyanstudio.bunnyparkour";

    static readonly string[] Levels = { "Level1", "Level2", "Level3" };

    static int problems;   // счётчик для "6 Check All"

    // ---------- общие мелочи ----------

    static void Report(bool ok, string text)
    {
        if (ok) Debug.Log("OK: " + text);
        else { problems++; Debug.LogError("ПРОБЛЕМА: " + text); }
    }

    static Type FindType(string fullName)
    {
        foreach (Assembly a in AppDomain.CurrentDomain.GetAssemblies())
        {
            Type t = a.GetType(fullName);
            if (t != null) return t;
        }
        return null;
    }

    // Настройки плагина рекламы: класс internal, поэтому через reflection
    static UnityEngine.Object LoadAdsSettings()
    {
        Type t = FindType("GoogleMobileAds.Editor.GoogleMobileAdsSettings");
        if (t == null) return null;
        MethodInfo m = t.GetMethod("LoadInstance", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
        return m == null ? null : (UnityEngine.Object)m.Invoke(null, null);
    }

    // Ищет объект по имени в открытой сцене, в том числе выключенный (панель паузы выключена)
    static GameObject Find(string name)
    {
        Scene scene = SceneManager.GetActiveScene();
        return Resources.FindObjectsOfTypeAll<GameObject>()
            .FirstOrDefault(g => g.name == name && g.scene == scene && !EditorUtility.IsPersistent(g));
    }

    // Открывает каждую сцену, вызывает work, потом возвращает ту, что была открыта
    static void ForScenes(string[] names, bool save, Action<string> work)
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        string previous = SceneManager.GetActiveScene().path;
        foreach (string n in names)
        {
            EditorSceneManager.OpenScene("Assets/Scenes/" + n + ".unity");
            work(n);
            if (save)
            {
                Scene s = SceneManager.GetActiveScene();
                EditorSceneManager.MarkSceneDirty(s);
                EditorSceneManager.SaveScene(s);
            }
        }
        if (!string.IsNullOrEmpty(previous)) EditorSceneManager.OpenScene(previous);
    }

    // Копия готовой кнопки (стиль, шрифт, звук клика), но без старых OnClick
    static GameObject CloneButton(GameObject source, Transform parent, string name, string text, Vector2 anchorPos, Vector2 size)
    {
        GameObject go = UnityEngine.Object.Instantiate(source, parent, false);
        go.name = name;
        go.SetActive(true);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchoredPosition = anchorPos;
        rt.sizeDelta = size;
        go.GetComponent<Button>().onClick = new Button.ButtonClickedEvent();
        go.GetComponentInChildren<TMP_Text>(true).text = text;
        return go;
    }

    static void SetAnchor(RectTransform rt, Vector2 anchor)
    {
        rt.anchorMin = anchor;
        rt.anchorMax = anchor;
        rt.pivot = new Vector2(0.5f, 0.5f);
    }

    // ---------- 1. плагин рекламы ----------

    [MenuItem("Bunny/Release/1 Check Ads Plugin")]
    public static void CheckAdsPlugin()
    {
        problems = 0;
        Report(File.ReadAllText("Packages/manifest.json").Contains("com.google.ads.mobile"), "пакет com.google.ads.mobile есть в manifest.json");
        Report(FindType("GoogleMobileAds.Api.MobileAds") != null, "код плагина GoogleMobileAds скомпилирован");

        UnityEngine.Object settings = LoadAdsSettings();
        if (settings == null) { Report(false, "GoogleMobileAdsSettings не найден (пакет не скачался?)"); return; }

        SerializedObject so = new SerializedObject(settings);
        so.FindProperty("adMobAndroidAppId").stringValue = TestAndroidAppId;
        so.FindProperty("adMobIOSAppId").stringValue = TestIosAppId;
        so.ApplyModifiedProperties();
        EditorUtility.SetDirty(settings);
        AssetDatabase.SaveAssets();
        Debug.Log("OK: App ID выставлены (тестовые Google): Android и iOS");
    }

    // ---------- 2. казахский шрифт ----------

    [MenuItem("Bunny/Release/2 Kazakh Font")]
    public static void KazakhFont()
    {
        TMP_FontAsset noto = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(NotoAsset);
        if (noto == null)
        {
            Font ttf = AssetDatabase.LoadAssetAtPath<Font>(NotoTtf);
            if (ttf == null) { Debug.LogError("ПРОБЛЕМА: нет " + NotoTtf); return; }

            noto = TMP_FontAsset.CreateFontAsset(ttf, 90, 9, UnityEngine.TextCore.LowLevel.GlyphRenderMode.SDFAA,
                                                 1024, 1024, AtlasPopulationMode.Dynamic, true);
            AssetDatabase.CreateAsset(noto, NotoAsset);
            // Атлас и материал надо положить внутрь ассета, иначе после перезапуска Unity они пропадут
            noto.atlasTexture.name = "NotoSans-Black Atlas";
            AssetDatabase.AddObjectToAsset(noto.atlasTexture, noto);
            noto.material.name = "NotoSans-Black Material";
            AssetDatabase.AddObjectToAsset(noto.material, noto);
        }

        // Заранее кладём в атлас все буквы казахского и русского (Dynamic дорисует остальное сам)
        string letters = "ӘәҒғҚқҢңӨөҰұҮүҺһІі" + string.Concat(Enumerable.Range('А', 64).Select(c => (char)c)) + "Ёё";
        noto.TryAddCharacters(letters, out string missing);
        if (!string.IsNullOrEmpty(missing)) Debug.LogWarning("Нет в шрифте: " + missing);
        EditorUtility.SetDirty(noto);

        // Noto становится запасным шрифтом у LilitaOne: латиница Lilita, кириллица Noto
        TMP_FontAsset lilita = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(LilitaAsset);
        if (lilita == null) { Debug.LogError("ПРОБЛЕМА: нет " + LilitaAsset); return; }
        if (!lilita.fallbackFontAssetTable.Contains(noto)) lilita.fallbackFontAssetTable.Add(noto);
        EditorUtility.SetDirty(lilita);

        AssetDatabase.SaveAssets();
        Debug.Log("OK: шрифт " + NotoAsset + " создан и добавлен в Fallback у LilitaOne SDF");
    }

    // ---------- 3. кнопки в главном меню ----------

    [MenuItem("Bunny/Release/3 Main Menu Buttons")]
    public static void MainMenuButtons()
    {
        ForScenes(new[] { "MainMenu" }, true, _ =>
        {
            GameObject quit = Find("QuitButton");
            MenuButtons menu = UnityEngine.Object.FindAnyObjectByType<MenuButtons>();
            if (quit == null || menu == null) { Debug.LogError("ПРОБЛЕМА: в MainMenu нет QuitButton или MenuButtons"); return; }

            // Старые копии удаляем, чтобы повторный запуск не плодил кнопки
            foreach (string old in new[] { "LanguageButton", "PrivacyButton" })
            {
                GameObject g = Find(old);
                if (g != null) UnityEngine.Object.DestroyImmediate(g);
            }

            // Внизу в углах: слева язык, справа privacy. Баннер сверху, QUIT по центру - не пересекаются
            GameObject lang = CloneButton(quit, quit.transform.parent, "LanguageButton", "ҚАЗ", new Vector2(200, 90), new Vector2(300, 100));
            SetAnchor(lang.GetComponent<RectTransform>(), new Vector2(0, 0));
            lang.GetComponent<RectTransform>().anchoredPosition = new Vector2(200, 90);

            GameObject priv = CloneButton(quit, quit.transform.parent, "PrivacyButton", "PRIVACY", new Vector2(-260, 90), new Vector2(420, 100));
            SetAnchor(priv.GetComponent<RectTransform>(), new Vector2(1, 0));
            priv.GetComponent<RectTransform>().anchoredPosition = new Vector2(-260, 90);

            foreach (GameObject b in new[] { lang, priv })   // длинный текст (русский) должен влезать в кнопку
            {
                TMP_Text t = b.GetComponentInChildren<TMP_Text>(true);
                t.enableAutoSizing = true;
                t.fontSizeMax = t.fontSize;
                t.fontSizeMin = 24;
            }

            LanguageButton lb = lang.AddComponent<LanguageButton>();
            SerializedObject so = new SerializedObject(lb);
            so.FindProperty("label").objectReferenceValue = lang.GetComponentInChildren<TMP_Text>(true);
            so.ApplyModifiedProperties();

            UnityEventTools.AddPersistentListener(lang.GetComponent<Button>().onClick, lb.Next);
            UnityEventTools.AddPersistentListener(priv.GetComponent<Button>().onClick, menu.OpenPrivacyPolicy);
            Debug.Log("OK: в MainMenu созданы LanguageButton и PrivacyButton");
        });
    }

    // ---------- 4. экран смерти в Level1-3 ----------

    [MenuItem("Bunny/Release/4 Death Screen")]
    public static void DeathScreens()
    {
        ForScenes(Levels, true, scene =>
        {
            GameObject canvas = Find("Canvas");
            GameObject pause = Find("PausePanel");
            GameObject restartSrc = Find("RestartButton");   // кнопка паузы: от неё берём стиль
            Health health = UnityEngine.Object.FindAnyObjectByType<Health>();
            if (canvas == null || pause == null || restartSrc == null || health == null)
            {
                Debug.LogError("ПРОБЛЕМА: в " + scene + " нет Canvas, PausePanel, RestartButton или Health");
                return;
            }

            GameObject panel = Find("DeathPanel");
            if (panel == null) panel = BuildDeathPanel(pause.transform.parent, restartSrc);

            Button life = panel.transform.Find("LifeButton").GetComponent<Button>();
            Button restart = panel.transform.Find("DeathRestartButton").GetComponent<Button>();

            DeathScreen ds = canvas.GetComponent<DeathScreen>();
            if (ds == null) ds = canvas.AddComponent<DeathScreen>();
            SerializedObject so = new SerializedObject(ds);
            so.FindProperty("panel").objectReferenceValue = panel;
            so.FindProperty("lifeButton").objectReferenceValue = life;
            so.FindProperty("health").objectReferenceValue = health;
            so.ApplyModifiedProperties();

            // Сначала чистим OnClick, потом добавляем: повторный запуск не даёт дублей
            life.onClick = new Button.ButtonClickedEvent();
            restart.onClick = new Button.ButtonClickedEvent();
            UnityEventTools.AddPersistentListener(life.onClick, ds.OnLifeButton);
            UnityEventTools.AddPersistentListener(restart.onClick, ds.OnRestart);

            SerializedObject hso = new SerializedObject(health);
            hso.FindProperty("deathScreen").objectReferenceValue = ds;
            hso.ApplyModifiedProperties();

            panel.SetActive(false);
            Debug.Log("OK: " + scene + ": DeathPanel, DeathScreen на Canvas, Health.deathScreen");
        });
    }

    static GameObject BuildDeathPanel(Transform parent, GameObject restartSrc)
    {
        GameObject panel = new GameObject("DeathPanel", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        panel.transform.SetParent(parent, false);
        RectTransform rt = panel.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
        panel.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.8f);   // тёмная, клики за панель не проходят

        // Заголовок: тот же шрифт, что у кнопок паузы
        TMP_Text style = restartSrc.GetComponentInChildren<TMP_Text>(true);
        GameObject title = new GameObject("DeathTitle", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        title.transform.SetParent(panel.transform, false);
        TextMeshProUGUI tmp = title.GetComponent<TextMeshProUGUI>();
        tmp.font = style.font;
        tmp.fontSharedMaterial = style.fontSharedMaterial;
        tmp.fontSize = 120;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = Color.white;
        tmp.raycastTarget = false;
        tmp.text = "YOU FELL!";
        RectTransform trt = title.GetComponent<RectTransform>();
        SetAnchor(trt, new Vector2(0.5f, 0.5f));
        trt.anchoredPosition = new Vector2(0, 300);
        trt.sizeDelta = new Vector2(1400, 200);

        CloneButton(restartSrc, panel.transform, "LifeButton", "+1 life (ad)", new Vector2(0, 60), new Vector2(700, 140));
        CloneButton(restartSrc, panel.transform, "DeathRestartButton", "Restart", new Vector2(0, -120), new Vector2(700, 140));

        panel.transform.SetAsLastSibling();   // поверх остального интерфейса
        return panel;
    }

    // ---------- 5. Player Settings ----------

    [MenuItem("Bunny/Release/5 Player Settings")]
    public static void PlayerSettingsSetup()
    {
        PlayerSettings.companyName = "Qoyan Studio";
        PlayerSettings.productName = "Bunny Parkour";
        PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, PackageName);
        PlayerSettings.bundleVersion = "1.0.0";
        PlayerSettings.Android.bundleVersionCode = 1;
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;
        PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevelAuto;
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);   // сначала IL2CPP, потом ARM64
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;

        // Иконка: копируем в Assets, ставим как Default Icon
        if (File.Exists(IconSource))
        {
            Directory.CreateDirectory(Path.GetDirectoryName(IconPath));
            File.Copy(IconSource, IconPath, true);
            AssetDatabase.ImportAsset(IconPath);
            Texture2D icon = AssetDatabase.LoadAssetAtPath<Texture2D>(IconPath);
            PlayerSettings.SetIcons(NamedBuildTarget.Unknown, new[] { icon }, IconKind.Any);
        }
        else Debug.LogError("ПРОБЛЕМА: нет " + IconSource);

        AssetDatabase.SaveAssets();
        Debug.Log("OK: Player Settings выставлены (keystore не трогали: его создаёшь сам)");
    }

    // ---------- 6. проверка всего ----------

    [MenuItem("Bunny/Release/6 Check All")]
    public static void CheckAll()
    {
        problems = 0;

        // Реклама
        UnityEngine.Object settings = LoadAdsSettings();
        if (settings == null) Report(false, "GoogleMobileAdsSettings не найден");
        else
        {
            SerializedObject so = new SerializedObject(settings);
            Report(so.FindProperty("adMobAndroidAppId").stringValue == TestAndroidAppId, "Android App ID = тестовый");
            Report(so.FindProperty("adMobIOSAppId").stringValue == TestIosAppId, "iOS App ID = тестовый");
        }

        // Шрифт
        TMP_FontAsset noto = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(NotoAsset);
        TMP_FontAsset lilita = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(LilitaAsset);
        Report(noto != null, "NotoSans-Black SDF существует");
        Report(noto != null && lilita != null && lilita.fallbackFontAssetTable.Contains(noto), "Noto стоит в Fallback у LilitaOne SDF");

        // Реальных рекламных ID в проекте быть не должно
        CheckNoRealAdIds();

        // Player Settings
        Report(PlayerSettings.companyName == "Qoyan Studio", "Company Name");
        Report(PlayerSettings.productName == "Bunny Parkour", "Product Name");
        Report(PlayerSettings.GetApplicationIdentifier(NamedBuildTarget.Android) == PackageName, "package name = " + PackageName);
        Report(PlayerSettings.bundleVersion == "1.0.0", "версия 1.0.0");
        Report(PlayerSettings.Android.bundleVersionCode >= 1, "Bundle Version Code >= 1");
        Report(PlayerSettings.Android.minSdkVersion >= AndroidSdkVersions.AndroidApiLevel26, "Min SDK >= 26 (Unity 6.6 ниже не поддерживает)");
        Report(PlayerSettings.GetScriptingBackend(NamedBuildTarget.Android) == ScriptingImplementation.IL2CPP, "Scripting Backend = IL2CPP");
        Report(PlayerSettings.Android.targetArchitectures == AndroidArchitecture.ARM64, "только ARM64");
        Report(AssetDatabase.LoadAssetAtPath<Texture2D>(IconPath) != null, "иконка " + IconPath);

        // .gitignore: keystore и сборки не должны попасть в git
        string ignore = File.ReadAllText(".gitignore");
        foreach (string pattern in new[] { "*.keystore", "*.jks", "*.aab", "*.apk" })
            Report(ignore.Contains(pattern), ".gitignore содержит " + pattern);

        // Сцены (открываем по очереди, ничего не сохраняем)
        ForScenes(new[] { "MainMenu" }, false, _ => CheckMenu());
        ForScenes(Levels, false, CheckLevel);

        Debug.Log(problems == 0 ? "ИТОГ: всё OK" : "ИТОГ: проблем: " + problems + " (красные строки выше)");
    }

    static void CheckNoRealAdIds()
    {
        Regex real = new Regex("ca-app" + "-pub-(?!" + TestPublisher + ")");   // кусками, чтобы не найти самих себя
        string[] ext = { ".cs", ".asset", ".json", ".unity", ".prefab", ".xml", ".txt", ".md", ".html" };
        int bad = 0;
        foreach (string dir in new[] { "Assets", "ProjectSettings" })
            foreach (string f in Directory.EnumerateFiles(dir, "*", SearchOption.AllDirectories))
            {
                if (!ext.Contains(Path.GetExtension(f).ToLower())) continue;
                if (real.IsMatch(File.ReadAllText(f))) { bad++; Debug.LogError("ПРОБЛЕМА: чужой рекламный ID в " + f); }
            }
        Report(bad == 0, "в проекте нет рекламных ID кроме тестовых");
    }

    static void CheckMenu()
    {
        GameObject lang = Find("LanguageButton");
        GameObject priv = Find("PrivacyButton");
        Report(lang != null && lang.GetComponent<LanguageButton>() != null, "MainMenu: LanguageButton с компонентом");
        Report(priv != null, "MainMenu: PrivacyButton");
        if (lang != null)
        {
            LanguageButton lb = lang.GetComponent<LanguageButton>();
            Report(lb != null && new SerializedObject(lb).FindProperty("label").objectReferenceValue != null, "MainMenu: у LanguageButton заполнен label");
            Report(lang.GetComponent<Button>().onClick.GetPersistentEventCount() == 1, "MainMenu: LanguageButton имеет OnClick");
        }
        if (priv != null)
            Report(priv.GetComponent<Button>().onClick.GetPersistentEventCount() == 1
                   && priv.GetComponent<Button>().onClick.GetPersistentMethodName(0) == "OpenPrivacyPolicy", "MainMenu: PrivacyButton -> OpenPrivacyPolicy");
    }

    static void CheckLevel(string scene)
    {
        Health health = UnityEngine.Object.FindAnyObjectByType<Health>();
        DeathScreen ds = UnityEngine.Object.FindAnyObjectByType<DeathScreen>(FindObjectsInactive.Include);
        Report(ds != null, scene + ": DeathScreen есть на Canvas");
        if (ds == null) return;

        SerializedObject so = new SerializedObject(ds);
        Report(so.FindProperty("panel").objectReferenceValue != null, scene + ": DeathScreen.panel заполнен");
        Report(so.FindProperty("lifeButton").objectReferenceValue != null, scene + ": DeathScreen.lifeButton заполнен");
        Report(so.FindProperty("health").objectReferenceValue != null, scene + ": DeathScreen.health заполнен");
        Report(health != null && new SerializedObject(health).FindProperty("deathScreen").objectReferenceValue == ds, scene + ": Health.deathScreen = DeathScreen");

        GameObject panel = Find("DeathPanel");
        Report(panel != null && !panel.activeSelf, scene + ": DeathPanel есть и выключена");
    }
}
