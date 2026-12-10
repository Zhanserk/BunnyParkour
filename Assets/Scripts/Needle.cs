using UnityEngine;
using UnityEngine.Pool;

public class Needle : MonoBehaviour
{
    [SerializeField] HedgehogStats stats;
    [SerializeField] ParticleSystem hitFx;   // Assignment 13: маленький пых при попадании

    public ObjectPool<Needle> pool;          // Assignment 14-15: null = старый режим (Destroy)
    float life;                              // Assignment 14-15: сколько секунд ещё лететь

    // Assignment 14-15: OnEnable, а не Start: иголка "рождается" заново каждый раз, когда выходит из пула
    void OnEnable() { life = stats.needleLifetime; }

    void Update()
    {
        transform.position += transform.forward * stats.needleSpeed * Time.deltaTime;
        life -= Time.deltaTime;
        if (life <= 0f) Despawn();
    }

    // Assignment 13: иголка врезалась в землю или в зайца - пых и иголка исчезает
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Ground") || other.GetComponent<Health>() != null)
        {
            JuiceSwitch.Spawn(hitFx, transform.position);
            Despawn();
        }
    }

    // Assignment 14-15: в пул, а не Destroy. Проверка activeSelf - чтобы не вернуть дважды
    void Despawn()
    {
        if (!gameObject.activeSelf) return;
        if (pool != null) pool.Release(this);
        else Destroy(gameObject);
    }
}
