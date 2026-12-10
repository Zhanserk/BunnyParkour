using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class DeathScreen : MonoBehaviour
{
    [SerializeField] GameObject panel;
    [SerializeField] Button lifeButton;
    [SerializeField] Health health;

    bool usedLife;

    void Start()
    {
        panel.SetActive(false);
    }

    public void Show()
    {
        HitStop.Cancel();
        Time.timeScale = 0f;
        panel.SetActive(true);

        bool canAd = !usedLife && Ads.Instance != null && Ads.Instance.RewardReady;
        lifeButton.gameObject.SetActive(canAd);
        lifeButton.interactable = true;
    }

    public void OnLifeButton()
    {
        lifeButton.interactable = false;
        Ads.Instance.ShowRewarded(GiveLife);
    }

    void GiveLife()
    {
        usedLife = true;
        panel.SetActive(false);
        Time.timeScale = 1f;
        health.Revive();
    }

    public void OnRestart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
