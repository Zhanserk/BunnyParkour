using UnityEngine;

public class JumpPad : MonoBehaviour
{
    [SerializeField] PlatformStats stats;
    [SerializeField] Transform look;

    float timer;

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        other.GetComponent<PlayerController>().Bounce(stats.padSpeed);
        timer = stats.squashTime;
    }

    void Update()
    {
        if (timer <= 0f) return;

        timer = Mathf.Max(0f, timer - Time.deltaTime);
        float squash = Mathf.Sin(timer / stats.squashTime * Mathf.PI);
        look.localScale = new Vector3(1f + 0.2f * squash, 1f - 0.6f * squash, 1f + 0.2f * squash);
    }
}
