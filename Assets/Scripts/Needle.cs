using UnityEngine;
using UnityEngine.Pool;

public class Needle : MonoBehaviour
{
    [SerializeField] HedgehogStats stats;
    [SerializeField] ParticleSystem hitFx;

    public ObjectPool<Needle> pool;
    float life;

    void OnEnable() { life = stats.needleLifetime; }

    void Update()
    {
        transform.position += transform.forward * stats.needleSpeed * Time.deltaTime;
        life -= Time.deltaTime;
        if (life <= 0f) Despawn();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Ground") || other.GetComponent<Health>() != null)
        {
            JuiceSwitch.Spawn(hitFx, transform.position);
            Despawn();
        }
    }

    void Despawn()
    {
        if (!gameObject.activeSelf) return;
        if (pool != null) pool.Release(this);
        else Destroy(gameObject);
    }
}
