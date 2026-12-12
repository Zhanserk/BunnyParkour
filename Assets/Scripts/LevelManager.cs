using TMPro;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    [SerializeField] LevelData data;
    [SerializeField] Transform player;
    [SerializeField] PlayerController playerController;
    [SerializeField] TMP_Text levelText;

    float timer;
    bool finished;
    int shownSecond = -1;

    void Awake()
    {
        player.position = data.spawnPosition;
        levelText.text = data.displayName;
        playerController.SetCarrotGoal(data.carrotsGoal);
    }

    void Update()
    {
        if (finished) return;

        timer += Time.deltaTime;
        int second = (int)timer;
        if (second != shownSecond) ShowTime(second);
    }

    void ShowTime(int second)
    {
        shownSecond = second;
        levelText.text = "<size=65%>" + Loc.T(data.displayName) + "\n" + second + " " + Loc.T("s") + "</size>";
    }

    public void Complete()
    {
        if (finished) return;
        finished = true;

        SaveData save = SaveSystem.Data;
        int index = data.levelNumber - 1;

        if (index >= 0 && index < save.bestTimes.Length)
        {
            float best = save.bestTimes[index];
            if (best <= 0f || timer < best) save.bestTimes[index] = timer;
        }

        int next = Mathf.Min(data.levelNumber + 1, save.bestTimes.Length);
        if (next > save.unlockedLevel) save.unlockedLevel = next;

        SaveSystem.Save();
        Debug.Log(data.displayName + ": time " + timer.ToString("0.0") + " s (par " + data.parTime.ToString("0") + " s)");
    }
}
