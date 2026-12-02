using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Assignment 13: один раз создаёт все ассеты Juice и расставляет их по сценам.
// Меню: Bunny / Setup Juice. Можно запускать повторно: уже готовое не дублируется.
// Этот файл только для редактора (папка Editor), в сборку на телефон он не попадает.
public static class JuiceSetup
{
    const string FxDir = "Assets/Prefabs/FX";
    const string ProfilePath = "Assets/Settings/JuiceVolumeProfile.asset";
    static readonly string[] Scenes = { "MainMenu", "Level1", "Level2", "Level3", "Win" };

    [MenuItem("Bunny/Setup Juice")]
    public static void Run()
    {
        if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        string previousScene = SceneManager.GetActiveScene().path;

        if (!Directory.Exists(FxDir)) Directory.CreateDirectory(FxDir);
        AssetDatabase.Refresh();

        Material mat = MakeMaterial();
        Dictionary<string, ParticleSystem> fx = MakeAllFx(mat);
        VolumeProfile profile = MakeProfile();

        SetupHero(fx);
        SetupNeedle(fx);
        foreach (string s in Scenes) SetupScene(s, profile);

        AssetDatabase.SaveAssets();
        if (!string.IsNullOrEmpty(previousScene)) EditorSceneManager.OpenScene(previousScene);
        Debug.Log("Juice setup done.");
    }

    // ---------- частицы ----------

    static Material MakeMaterial()
    {
        // Мягкая белая точка: альфа падает к краю
        string texPath = FxDir + "/FxDot.png";
        if (!File.Exists(texPath))
        {
            const int n = 32;
            Texture2D t = new Texture2D(n, n, TextureFormat.RGBA32, false);
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(n / 2f, n / 2f)) / (n / 2f);
                    float a = Mathf.SmoothStep(0f, 1f, 1f - d);
                    t.SetPixel(x, y, new Color(1f, 1f, 1f, a));
                }
            File.WriteAllBytes(texPath, t.EncodeToPNG());
            Object.DestroyImmediate(t);
            AssetDatabase.ImportAsset(texPath);
            TextureImporter imp = (TextureImporter)AssetImporter.GetAtPath(texPath);
            imp.alphaIsTransparency = true;
            imp.mipmapEnabled = false;
            imp.wrapMode = TextureWrapMode.Clamp;
            imp.SaveAndReimport();
        }

        string matPath = FxDir + "/FxAdditive.mat";
        Material m = AssetDatabase.LoadAssetAtPath<Material>(matPath);
        if (m == null)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Particles/Unlit");
            if (shader == null) Debug.LogError("Shader 'Universal Render Pipeline/Particles/Unlit' not found");
            m = new Material(shader);
            AssetDatabase.CreateAsset(m, matPath);
        }

        // То же, что делает Inspector: Surface Type = Transparent, Blending Mode = Additive
        m.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(texPath));
        m.SetColor("_BaseColor", Color.white);
        m.SetFloat("_Surface", 1f);   // Transparent
        m.SetFloat("_Blend", 2f);     // Additive
        m.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
        m.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.One);
        m.SetFloat("_SrcBlendAlpha", (float)UnityEngine.Rendering.BlendMode.One);
        m.SetFloat("_DstBlendAlpha", (float)UnityEngine.Rendering.BlendMode.One);
        m.SetFloat("_ZWrite", 0f);
        m.SetOverrideTag("RenderType", "Transparent");
        m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        m.DisableKeyword("_ALPHAPREMULTIPLY_ON");
        m.SetShaderPassEnabled("ShadowCaster", false);
        m.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
        EditorUtility.SetDirty(m);
        return m;
    }

    static Dictionary<string, ParticleSystem> MakeAllFx(Material mat)
    {
        Color orange = new Color(1f, 0.55f, 0.15f), yellow = new Color(1f, 0.9f, 0.4f);
        Color dust = new Color(0.85f, 0.75f, 0.55f, 0.7f);
        Dictionary<string, ParticleSystem> d = new Dictionary<string, ParticleSystem>();

        //                                 цвет 1  цвет 2  шт  скорость   жизнь        размер        гравит. форма
        d["FX_Hit"]       = Make("FX_Hit",       orange, yellow, 20, 3f, 5f,     0.20f, 0.35f, 0.10f, 0.20f, 0f, Shape.Sphere,       mat);
        d["FX_Carrot"]    = Make("FX_Carrot",    new Color(1f, 0.7f, 0.1f), new Color(1f, 0.95f, 0.5f), 12, 1.5f, 3f, 0.30f, 0.50f, 0.08f, 0.16f, 0f, Shape.Sphere, mat);
        d["FX_Heart"]     = Make("FX_Heart",     new Color(1f, 0.35f, 0.6f), new Color(1f, 0.7f, 0.85f), 14, 1.5f, 3f, 0.30f, 0.50f, 0.10f, 0.18f, 0f, Shape.Sphere, mat);
        d["FX_Dust"]      = Make("FX_Dust",      dust, dust,     14, 1f, 2.2f,   0.30f, 0.50f, 0.20f, 0.35f, 0f, Shape.HemisphereUp, mat);
        d["FX_Death"]     = Make("FX_Death",     new Color(1f, 0.3f, 0.3f), new Color(1f, 0.9f, 0.9f), 30, 3f, 6f, 0.30f, 0.50f, 0.12f, 0.25f, 0f, Shape.Sphere, mat);
        d["FX_Confetti"]  = Make("FX_Confetti",  Color.white, Color.white, 30, 4f, 7f, 0.35f, 0.50f, 0.12f, 0.20f, 1f, Shape.ConeUp, mat);
        d["FX_NeedleHit"] = Make("FX_NeedleHit", new Color(1f, 0.95f, 0.7f), new Color(0.9f, 0.75f, 0.4f), 12, 1.5f, 3f, 0.20f, 0.30f, 0.08f, 0.15f, 0f, Shape.Sphere, mat);
        return d;
    }

    enum Shape { Sphere, HemisphereUp, ConeUp }

    static ParticleSystem Make(string name, Color c1, Color c2, int count, float speedMin, float speedMax,
        float lifeMin, float lifeMax, float sizeMin, float sizeMax, float gravity, Shape shape, Material mat)
    {
        GameObject go = new GameObject(name, typeof(ParticleSystem));
        ParticleSystem ps = go.GetComponent<ParticleSystem>();
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        var main = ps.main;
        main.duration = 0.1f;
        main.loop = false;                                   // Looping off
        main.playOnAwake = true;
        main.stopAction = ParticleSystemStopAction.Destroy;  // Stop Action = Destroy
        main.maxParticles = 50;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.startLifetime = new ParticleSystem.MinMaxCurve(lifeMin, lifeMax);
        main.startSpeed = new ParticleSystem.MinMaxCurve(speedMin, speedMax);
        main.startSize = new ParticleSystem.MinMaxCurve(sizeMin, sizeMax);
        main.gravityModifier = gravity;
        if (name == "FX_Confetti")
        {
            // Конфетти: случайный цвет из радуги
            Gradient rainbow = new Gradient();
            rainbow.SetKeys(
                new[] {
                    new GradientColorKey(new Color(1f, 0.3f, 0.3f), 0f),
                    new GradientColorKey(new Color(1f, 0.9f, 0.2f), 0.33f),
                    new GradientColorKey(new Color(0.3f, 1f, 0.5f), 0.66f),
                    new GradientColorKey(new Color(0.4f, 0.6f, 1f), 1f) },
                new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 1f) });
            ParticleSystem.MinMaxGradient random = new ParticleSystem.MinMaxGradient(rainbow);
            random.mode = ParticleSystemGradientMode.RandomColor;
            main.startColor = random;
        }
        else
        {
            main.startColor = new ParticleSystem.MinMaxGradient(c1, c2);
        }

        var emission = ps.emission;
        emission.rateOverTime = 0f;                          // Rate over Time = 0
        emission.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)count) });   // один Burst

        var sh = ps.shape;
        switch (shape)
        {
            case Shape.HemisphereUp:
                sh.shapeType = ParticleSystemShapeType.Hemisphere;
                sh.radius = 0.25f;
                sh.rotation = new Vector3(-90f, 0f, 0f);     // полусфера смотрит вверх
                break;
            case Shape.ConeUp:
                sh.shapeType = ParticleSystemShapeType.Cone;
                sh.angle = 35f;
                sh.radius = 0.2f;
                sh.rotation = new Vector3(-90f, 0f, 0f);
                break;
            default:
                sh.shapeType = ParticleSystemShapeType.Sphere;
                sh.radius = name == "FX_NeedleHit" ? 0.08f : 0.2f;
                break;
        }

        // Color over Lifetime: альфа 255 -> 0
        var col = ps.colorOverLifetime;
        col.enabled = true;
        Gradient fade = new Gradient();
        fade.SetKeys(
            new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
            new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0f, 1f) });
        col.color = new ParticleSystem.MinMaxGradient(fade);

        // Size over Lifetime: 1 -> 0
        var size = ps.sizeOverLifetime;
        size.enabled = true;
        size.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 1f, 1f, 0f));

        ParticleSystemRenderer r = go.GetComponent<ParticleSystemRenderer>();
        r.sharedMaterial = mat;
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        r.receiveShadows = false;

        string path = FxDir + "/" + name + ".prefab";
        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(go, path);
        Object.DestroyImmediate(go);
        return prefab.GetComponent<ParticleSystem>();
    }

    // ---------- Volume ----------

    static VolumeProfile MakeProfile()
    {
        VolumeProfile existing = AssetDatabase.LoadAssetAtPath<VolumeProfile>(ProfilePath);
        if (existing != null) return existing;   // уже есть: значения можно крутить в Inspector

        VolumeProfile p = ScriptableObject.CreateInstance<VolumeProfile>();
        AssetDatabase.CreateAsset(p, ProfilePath);

        Bloom bloom = p.Add<Bloom>(true);
        bloom.highQualityFiltering.Override(false);
        bloom.downscale.Override(BloomDownscaleMode.Quarter);
        bloom.threshold.Override(1f);        // светится только то, что ярче 1
        bloom.intensity.Override(0.4f);

        ColorAdjustments color = p.Add<ColorAdjustments>(true);
        color.contrast.Override(10f);
        color.saturation.Override(10f);

        Vignette vignette = p.Add<Vignette>(true);
        vignette.intensity.Override(0.25f);

        foreach (VolumeComponent c in p.components) AssetDatabase.AddObjectToAsset(c, p);
        EditorUtility.SetDirty(p);
        AssetDatabase.SaveAssets();
        return p;
    }

    // ---------- префабы ----------

    static void SetupHero(Dictionary<string, ParticleSystem> fx)
    {
        string path = "Assets/Prefabs/Hero.prefab";
        GameObject root = PrefabUtility.LoadPrefabContents(path);
        if (root.GetComponent<HitFlash>() == null) root.AddComponent<HitFlash>();

        SetRefs(root.GetComponent<Health>(), ("hurtFx", fx["FX_Hit"]), ("deathFx", fx["FX_Death"]));
        SetRefs(root.GetComponent<PlayerController>(),
            ("dustFx", fx["FX_Dust"]), ("carrotFx", fx["FX_Carrot"]),
            ("heartFx", fx["FX_Heart"]), ("winFx", fx["FX_Confetti"]));

        PrefabUtility.SaveAsPrefabAsset(root, path);
        PrefabUtility.UnloadPrefabContents(root);
    }

    static void SetupNeedle(Dictionary<string, ParticleSystem> fx)
    {
        string path = "Assets/Prefabs/Enemies/Needle.prefab";
        GameObject root = PrefabUtility.LoadPrefabContents(path);
        SetRefs(root.GetComponent<Needle>(), ("hitFx", fx["FX_NeedleHit"]));
        PrefabUtility.SaveAsPrefabAsset(root, path);
        PrefabUtility.UnloadPrefabContents(root);
    }

    static void SetRefs(Object target, params (string field, Object value)[] refs)
    {
        SerializedObject so = new SerializedObject(target);
        foreach (var r in refs)
        {
            SerializedProperty p = so.FindProperty(r.field);
            if (p == null) Debug.LogError("No field " + r.field + " on " + target.GetType().Name);
            else p.objectReferenceValue = r.value;
        }
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    // ---------- сцены ----------

    static void SetupScene(string sceneName, VolumeProfile profile)
    {
        Scene scene = EditorSceneManager.OpenScene("Assets/Scenes/" + sceneName + ".unity", OpenSceneMode.Single);
        bool isLevel = Object.FindFirstObjectByType<PlayerController>() != null;

        // 1. Post Processing на камере
        Camera cam = Camera.main;
        UniversalAdditionalCameraData camData = cam.GetComponent<UniversalAdditionalCameraData>();
        camData.renderPostProcessing = true;
        EditorUtility.SetDirty(camData);

        // 2. Global Volume
        GameObject volGo = GameObject.Find("Global Volume");
        if (volGo == null) volGo = new GameObject("Global Volume");
        Volume vol = GetOrAdd<Volume>(volGo);
        vol.isGlobal = true;
        vol.sharedProfile = profile;

        // 3. Объект Juice: выключатель и hit stop
        GameObject juice = GameObject.Find("Juice");
        if (juice == null) juice = new GameObject("Juice");
        JuiceSwitch sw = GetOrAdd<JuiceSwitch>(juice);
        if (isLevel) GetOrAdd<HitStop>(juice);

        // 4. Только уровни: тряска камеры, FPS и кнопка FX
        if (isLevel)
        {
            GetOrAdd<CameraShake>(cam.gameObject);
            BuildHud(sw);
        }

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
    }

    static T GetOrAdd<T>(GameObject go) where T : Component
    {
        T c = go.GetComponent<T>();
        return c != null ? c : go.AddComponent<T>();
    }

    // Внизу по центру: здесь нет ни HP, ни паузы, ни джойстика, ни кнопки прыжка. Внутри SafeArea.
    static void BuildHud(JuiceSwitch sw)
    {
        SafeArea safe = Object.FindFirstObjectByType<SafeArea>();
        Transform parent = safe != null ? safe.transform : Object.FindFirstObjectByType<Canvas>().transform;

        TMP_Text hpText = parent.Find("HpText").GetComponent<TMP_Text>();       // берём шрифт отсюда
        Image hpPanel = parent.Find("HpPanel").GetComponent<Image>();           // и вид плашки отсюда
        Image pauseImage = GameObject.Find("PauseButton").GetComponent<Image>();
        TMP_Text pauseText = pauseImage.GetComponentInChildren<TMP_Text>();

        // --- FPS ---
        Transform fpsPanel = parent.Find("FpsPanel");
        if (fpsPanel == null) fpsPanel = NewUi("FpsPanel", parent).transform;
        Image bg = GetOrAdd<Image>(fpsPanel.gameObject);
        CopyLook(bg, hpPanel);
        bg.raycastTarget = false;                                // не перехватывает нажатия
        Place(fpsPanel.GetComponent<RectTransform>(), new Vector2(-150f, 30f), new Vector2(240f, 90f));

        TMP_Text fpsLabel = MakeLabel(fpsPanel, "FpsText", hpText, pauseText.color, 64f, "FPS 60");
        fpsLabel.raycastTarget = false;
        FpsCounter counter = GetOrAdd<FpsCounter>(fpsPanel.gameObject);
        SetRefs(counter, ("label", fpsLabel));

        // --- кнопка FX ON / OFF ---
        Transform fxBtn = parent.Find("FxButton");
        if (fxBtn == null) fxBtn = NewUi("FxButton", parent).transform;
        Image btnImage = GetOrAdd<Image>(fxBtn.gameObject);
        CopyLook(btnImage, pauseImage);
        Button button = GetOrAdd<Button>(fxBtn.gameObject);
        button.targetGraphic = btnImage;
        GetOrAdd<UiClickSound>(fxBtn.gameObject);
        Place(fxBtn.GetComponent<RectTransform>(), new Vector2(150f, 30f), new Vector2(220f, 90f));

        TMP_Text btnLabel = MakeLabel(fxBtn, "Label", hpText, pauseText.color, 44f, "FX ON");
        btnLabel.raycastTarget = false;
        SetRefs(sw, ("label", btnLabel));

        if (button.onClick.GetPersistentEventCount() == 0)
            UnityEventTools.AddPersistentListener(button.onClick, sw.Toggle);
    }

    static GameObject NewUi(string name, Transform parent)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        return go;
    }

    static void CopyLook(Image to, Image from)
    {
        to.sprite = from.sprite;
        to.type = from.type;
        to.color = from.color;
    }

    // Якорь внизу по центру, pos - сдвиг от центра
    static void Place(RectTransform rt, Vector2 pos, Vector2 size)
    {
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0f);
        rt.pivot = new Vector2(0.5f, 0f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
    }

    static TMP_Text MakeLabel(Transform parent, string name, TMP_Text fontFrom, Color color, float size, string text)
    {
        Transform t = parent.Find(name);
        if (t == null) t = NewUi(name, parent).transform;
        TextMeshProUGUI label = GetOrAdd<TextMeshProUGUI>(t.gameObject);
        RectTransform rt = label.rectTransform;
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = rt.offsetMax = Vector2.zero;
        label.font = fontFrom.font;
        label.fontSize = size;
        label.color = color;
        label.alignment = TextAlignmentOptions.Center;
        label.text = text;
        return label;
    }

    // ---------- проверка ----------

    [MenuItem("Bunny/Check Juice")]
    public static void Check()
    {
        int bad = 0;
        foreach (string name in new[] { "FX_Hit", "FX_Carrot", "FX_Heart", "FX_Dust", "FX_Death", "FX_Confetti", "FX_NeedleHit" })
        {
            ParticleSystem ps = AssetDatabase.LoadAssetAtPath<ParticleSystem>(FxDir + "/" + name + ".prefab");
            if (ps == null) { Debug.LogError("CHECK FAIL: no prefab " + name); bad++; continue; }
            var main = ps.main; var em = ps.emission;
            ParticleSystem.Burst b = em.GetBurst(0);
            bool ok = !main.loop && main.stopAction == ParticleSystemStopAction.Destroy && em.rateOverTime.constant == 0f
                && em.burstCount == 1 && b.count.constant >= 12 && b.count.constant <= 30
                && main.startLifetime.constantMin >= 0.2f && main.startLifetime.constantMax <= 0.5f
                && main.maxParticles <= 50 && ps.colorOverLifetime.enabled && ps.sizeOverLifetime.enabled;
            if (!ok) { Debug.LogError("CHECK FAIL: settings of " + name); bad++; }
        }

        GameObject hero = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Hero.prefab");
        foreach (string f in new[] { "hurtFx", "deathFx" }) bad += RefMissing(hero.GetComponent<Health>(), f);
        foreach (string f in new[] { "dustFx", "carrotFx", "heartFx", "winFx" }) bad += RefMissing(hero.GetComponent<PlayerController>(), f);
        if (hero.GetComponent<HitFlash>() == null) { Debug.LogError("CHECK FAIL: no HitFlash on Hero"); bad++; }
        bad += RefMissing(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/Needle.prefab").GetComponent<Needle>(), "hitFx");

        foreach (string s in Scenes)
        {
            EditorSceneManager.OpenScene("Assets/Scenes/" + s + ".unity", OpenSceneMode.Single);
            bool level = Object.FindFirstObjectByType<PlayerController>() != null;
            Volume v = Object.FindFirstObjectByType<Volume>();
            if (v == null || v.sharedProfile == null || !v.isGlobal) { Debug.LogError("CHECK FAIL: Volume in " + s); bad++; }
            if (!Camera.main.GetComponent<UniversalAdditionalCameraData>().renderPostProcessing) { Debug.LogError("CHECK FAIL: Post Processing off in " + s); bad++; }
            if (Object.FindFirstObjectByType<JuiceSwitch>() == null) { Debug.LogError("CHECK FAIL: no JuiceSwitch in " + s); bad++; }
            if (level)
            {
                if (Object.FindFirstObjectByType<HitStop>() == null) { Debug.LogError("CHECK FAIL: no HitStop in " + s); bad++; }
                if (Camera.main.GetComponent<CameraShake>() == null) { Debug.LogError("CHECK FAIL: no CameraShake in " + s); bad++; }
                FpsCounter fc = Object.FindFirstObjectByType<FpsCounter>();
                if (fc == null) { Debug.LogError("CHECK FAIL: no FpsCounter in " + s); bad++; }
                else bad += RefMissing(fc, "label");
                bad += RefMissing(Object.FindFirstObjectByType<JuiceSwitch>(), "label");
                Button fx = GameObject.Find("FxButton").GetComponent<Button>();
                if (fx.onClick.GetPersistentEventCount() != 1) { Debug.LogError("CHECK FAIL: FxButton has no click action in " + s); bad++; }
            }
        }
        Debug.Log(bad == 0 ? "CHECK JUICE: all OK" : "CHECK JUICE: " + bad + " problem(s)");
    }

    static int RefMissing(Object target, string field)
    {
        SerializedProperty p = new SerializedObject(target).FindProperty(field);
        if (p != null && p.objectReferenceValue != null) return 0;
        Debug.LogError("CHECK FAIL: empty field " + field + " on " + target.GetType().Name);
        return 1;
    }
}
