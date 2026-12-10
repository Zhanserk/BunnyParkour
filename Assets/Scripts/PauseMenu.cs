using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    public GameObject pausePanel;
    [SerializeField] AudioMixerSnapshot normalSnapshot;
    [SerializeField] AudioMixerSnapshot pausedSnapshot;
    [SerializeField] float snapshotTime = 0.3f;

    public void SetPaused(bool paused)
    {
        pausePanel.SetActive(paused);
        (paused ? pausedSnapshot : normalSnapshot).TransitionTo(snapshotTime);

        if(paused == true)
        {
            HitStop.Cancel();
            Time.timeScale = 0;
        }
        else
        {
            Time.timeScale = 1;

        }

    }

    public void Restart()
    {
        Time.timeScale = 1;
        normalSnapshot.TransitionTo(snapshotTime);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);

    }
      public void ToMenu()
    {
        Time.timeScale = 1;
        normalSnapshot.TransitionTo(snapshotTime);
        SceneManager.LoadScene(0);

    }

}
