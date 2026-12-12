using UnityEngine;

public class SwitchButton : MonoBehaviour
{
    [SerializeField] Transform cap;
    [SerializeField] GameObject bridge;
    [SerializeField] float pressDepth = 0.12f;

    bool pressed;

    void OnTriggerEnter(Collider other)
    {
        if (pressed || !other.CompareTag("Player")) return;

        pressed = true;
        cap.localPosition += Vector3.down * pressDepth;
        bridge.SetActive(true);
    }
}
