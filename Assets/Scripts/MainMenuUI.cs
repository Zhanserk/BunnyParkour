using System.Globalization;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuUI : MonoBehaviour
{
    [SerializeField] LevelData[] levels;
    [SerializeField] Button[] levelButtons;
    [SerializeField] TMP_Text[] levelLabels;
    [SerializeField] Transform[] starRows = new Transform[0];
    [UnityEngine.Serialization.FormerlySerializedAs("volumeSlider")]
    [SerializeField] Slider musicSlider;
    [SerializeField] Slider sfxSlider;
    [SerializeField] GameObject confirmPanel;
    [SerializeField] Color lockedColor = new Color(0.45f, 0.45f, 0.45f, 1f);

    Color[] _unlockedColors;

    void Awake()
    {
        _unlockedColors = new Color[levelButtons.Length];
        for (int i = 0; i < levelButtons.Length; i++)
            _unlockedColors[i] = levelButtons[i].image.color;
    }

    void Start()
    {
        musicSlider.SetValueWithoutNotify(SaveSystem.Data.musicVolume);
        sfxSlider.SetValueWithoutNotify(SaveSystem.Data.sfxVolume);
        confirmPanel.SetActive(false);
        Refresh();
    }

    void Refresh()
    {
        SaveData save = SaveSystem.Data;
        for (int i = 0; i < levels.Length; i++)
        {
            int number = levels[i].levelNumber;
            bool unlocked = number <= save.unlockedLevel;

            levelButtons[i].interactable = unlocked;
            levelButtons[i].image.color = unlocked ? _unlockedColors[i] : lockedColor;

            if (!unlocked)
            {
                levelLabels[i].text = Loc.T("Locked");
            }
            else
            {
                float best = save.bestTimes[number - 1];
                string text = Loc.T("LEVEL") + " " + number;
                if (best > 0f)
                    text += "\n<size=70%>" + Loc.T("Best") + " " + best.ToString("0.0", CultureInfo.InvariantCulture) + " " + Loc.T("s") + "</size>";
                levelLabels[i].text = text;
            }

            ShowStars(i, levels[i].Stars(save.bestTimes[number - 1]));
        }
    }

    void ShowStars(int index, int count)
    {
        if (index >= starRows.Length) return;

        for (int k = 0; k < 3; k++)
            starRows[index].GetChild(k).gameObject.SetActive(k < count);
    }

    public void LoadLevel(int index)
    {
        SceneManager.LoadScene(levels[index].sceneName);
    }

    public void OnMusicChanged(float value)
    {
        SaveSystem.Data.musicVolume = value;
        ApplyAndSave();
    }

    public void OnSfxChanged(float value)
    {
        SaveSystem.Data.sfxVolume = value;
        ApplyAndSave();
    }

    void ApplyAndSave()
    {
        SoundManager.Instance.ApplyVolumes();
        SaveSystem.Save();
    }

    public void ShowConfirm(bool show)
    {
        confirmPanel.SetActive(show);
    }

    public void ConfirmReset()
    {
        SaveSystem.ResetProgress();
        Refresh();
        confirmPanel.SetActive(false);
    }
}
