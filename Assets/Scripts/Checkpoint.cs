using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    [SerializeField] Renderer flag;
    [SerializeField] Color activeColor = Color.green;

    bool active;

    void OnTriggerEnter(Collider other)
    {
        if (active || !other.CompareTag("Player")) return;

        active = true;
        flag.material.color = activeColor;
        other.GetComponent<Health>().SetRespawn(transform.position);
    }
}
