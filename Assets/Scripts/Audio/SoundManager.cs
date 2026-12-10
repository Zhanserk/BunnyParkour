using UnityEngine;
using UnityEngine.Audio;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance { get; private set; }

    [SerializeField] AudioMixer mixer;
    [SerializeField] AudioSource sfxSource;
    [SerializeField] AudioSource loseSource;
    [SerializeField] AudioSource uiSource;
    [SerializeField] AudioClip deathClip;
    [SerializeField] AudioClip loseClip;
    [SerializeField] AudioClip winClip;
    [SerializeField] AudioClip clickClip;
    [SerializeField] float loseDelay = 0.6f;

    void Awake()
    {
        Instance = this;
        mixer.updateMode = AudioMixerUpdateMode.UnscaledTime;
    }

    void Start()
    {
        ApplyVolumes();
    }

    public static float ToDecibels(float value)
    {
        return Mathf.Log10(Mathf.Max(value, 0.0001f)) * 20f;
    }

    public void ApplyVolumes()
    {
        mixer.SetFloat("MusicVol", ToDecibels(SaveSystem.Data.musicVolume));
        mixer.SetFloat("SFXVol", ToDecibels(SaveSystem.Data.sfxVolume));
    }

    public void PlayDeath()
    {
        sfxSource.PlayOneShot(deathClip);
        loseSource.clip = loseClip;
        loseSource.PlayDelayed(loseDelay);
    }

    public void PlayWin() { sfxSource.PlayOneShot(winClip); }

    public void PlayClick() { uiSource.PlayOneShot(clickClip); }
}

[System.Serializable]
public class RandomSound
{
    [SerializeField] AudioClip[] clips;
    [SerializeField] float minPitch = 0.92f;
    [SerializeField] float maxPitch = 1.08f;

    int last = -1;

    public void Play(AudioSource source)
    {
        if (clips == null || clips.Length == 0) return;
        int i = Random.Range(0, clips.Length);
        if (clips.Length > 1 && i == last) i = (i + 1) % clips.Length;
        last = i;
        source.pitch = Random.Range(minPitch, maxPitch);
        source.PlayOneShot(clips[i]);
    }
}
