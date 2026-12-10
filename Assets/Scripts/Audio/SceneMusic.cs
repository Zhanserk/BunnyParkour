using UnityEngine;

public class SceneMusic : MonoBehaviour
{
    [SerializeField] AudioClip track;

    void Start()
    {
        if (MusicManager.Instance != null) MusicManager.Instance.Play(track);
    }
}
