using UnityEngine;

public class Needle : MonoBehaviour
{
    [SerializeField] HedgehogStats stats;


    void Start()  { Destroy(gameObject, stats.lifetimeNeedle); }                                        // через 3 с исчезнуть
    void Update() { transform.position += transform.forward * stats.speedNeedle * Time.deltaTime; } // лететь вперёд
}