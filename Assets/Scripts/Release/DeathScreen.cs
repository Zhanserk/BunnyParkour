using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Assignment 14-15, Part A: экран смерти. "+1 life (ad)" (игрок выбирает сам) или "Restart".
public class DeathScreen : MonoBehaviour
{
    [SerializeField] GameObject panel;      // сама панель (выключена в начале)
    [SerializeField] Button lifeButton;     // "+1 life (ad)"
    [SerializeField] Health health;         // заяц

    bool usedLife;   // одна жизнь за рекламу на одну попытку уровня

    void Start()
    {
        panel.SetActive(false);
    }

    public void Show()
    {
        HitStop.Cancel();   // hit stop не должен потом вернуть timeScale = 1
        Time.timeScale = 0f;
        panel.SetActive(true);

        bool canAd = !usedLife && Ads.Instance != null && Ads.Instance.RewardReady;
        lifeButton.gameObject.SetActive(canAd);
        lifeButton.interactable = true;
    }

    public void OnLifeButton()   // Button -> On Click
    {
        lifeButton.interactable = false;   // второй раз не нажать
        Ads.Instance.ShowRewarded(GiveLife);
        // Закрыл рекламу раньше -> GiveLife не вызовется, панель остаётся, можно Restart
    }

    void GiveLife()
    {
        usedLife = true;
        panel.SetActive(false);
        Time.timeScale = 1f;
        health.Revive();
    }

    public void OnRestart()   // Button -> On Click
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
