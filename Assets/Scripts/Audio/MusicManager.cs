using System.Collections;
using UnityEngine;

public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance { get; private set; }

    [SerializeField] AudioSource sourceA;
    [SerializeField] AudioSource sourceB;
    [SerializeField] float fadeTime = 1f;

    AudioSource current;
    AudioSource other;
    Coroutine fade;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Create()
    {
        if (Instance != null) return;
        GameObject root = Instantiate(Resources.Load<GameObject>("AudioRoot"));
        root.name = "AudioRoot";
        DontDestroyOnLoad(root);
    }

    void Awake()
    {
        Instance = this;
        current = sourceA;
        other = sourceB;
    }

    public void Play(AudioClip clip)
    {
        if (clip == null) return;
        if (current.clip == clip && current.isPlaying) return;

        if (fade != null) StopCoroutine(fade);

        AudioSource from = current;
        AudioSource to = other;
        to.clip = clip;
        to.volume = 0f;
        to.Play();
        current = to;
        other = from;
        fade = StartCoroutine(CrossFade(from, to));
    }

    IEnumerator CrossFade(AudioSource from, AudioSource to)
    {
        float startVolume = from.volume;
        for (float t = 0f; t < fadeTime; t += Time.unscaledDeltaTime)
        {
            float k = t / fadeTime;
            to.volume = k;
            from.volume = startVolume * (1f - k);
            yield return null;
        }
        to.volume = 1f;
        from.volume = 0f;
        from.Stop();
        fade = null;
    }
}
