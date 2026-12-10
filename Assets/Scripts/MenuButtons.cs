using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuButtons : MonoBehaviour
{
    public void Play()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

        public void ToMenu()
    {
        SceneManager.LoadScene(0);
    }
    // Assignment 14-15: политика конфиденциальности (публичная страница GitHub Pages)
    public void OpenPrivacyPolicy()
    {
        Application.OpenURL("https://zhanserk.github.io/BunnyParkour/privacy.html");
    }

    // Assignment 14-15: окно согласия UMP ещё раз (для игроков из EEA/UK)
    public void PrivacyOptions()
    {
        if (Ads.Instance != null) Ads.Instance.ShowPrivacyOptions();
    }

            public void Quit()
    {
        Application.Quit();
        Debug.Log("Quit");
        
    }

}
