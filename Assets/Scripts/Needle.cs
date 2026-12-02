using UnityEngine;

public class Needle : MonoBehaviour
{
    [SerializeField] HedgehogStats stats;
    [SerializeField] ParticleSystem hitFx;   // Assignment 13: маленький пых при попадании

    void Start()  { Destroy(gameObject, stats.needleLifetime); }
    void Update() { transform.position += transform.forward * stats.needleSpeed * Time.deltaTime; }

    // Assignment 13: иголка врезалась в землю или в зайца - пых и иголка исчезает
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Ground") || other.GetComponent<Health>() != null)
        {
            JuiceSwitch.Spawn(hitFx, transform.position);
            Destroy(gameObject);
        }
    }
}
