using UnityEngine;
using UnityEngine.Pool;
using TMPro;

public class Hedgehog : MonoBehaviour
{
    enum State { Idle, Aim, Cooldown }

    [SerializeField] Transform player;
    [SerializeField] Transform muzzle;
    [SerializeField] GameObject needle;
    [SerializeField] GameObject aimLaser;
    [SerializeField] TMP_Text stateLabel;
    [SerializeField] HedgehogStats stats;
    [SerializeField] RandomSound aimSound;    // Assignment 12: писк прицела
    [SerializeField] RandomSound shotSound;   // Assignment 12: выстрел

    [SerializeField] bool usePool = true;     // Assignment 14-15: выключи -> старый Instantiate (для Profiler "до")

    ObjectPool<Needle> pool;                  // Assignment 14-15: иголки создаются один раз и переиспользуются

    State state;
    float timer;
    AudioSource voice;
    Vector3 startForward;                      // ← мой: «перёд» в начале игры

    void Awake()   // Assignment 14-15
    {
        pool = new ObjectPool<Needle>(
            createFunc: () => { Needle n = Instantiate(needle).GetComponent<Needle>(); n.pool = pool; return n; },
            actionOnGet: n => n.gameObject.SetActive(true),
            actionOnRelease: n => n.gameObject.SetActive(false),
            actionOnDestroy: n => Destroy(n.gameObject),   // только если пул переполнен
            collectionCheck: true, defaultCapacity: 5, maxSize: 10);
    }

    void Start()
    {
        voice = GetComponent<AudioSource>();
        startForward = transform.forward;      // ← мой: запомнить, куда смотрю
        SetState(State.Idle);
    }

    void Update()
    {
        timer += Time.deltaTime;

        switch (state)
        {
            case State.Idle:
                if (PlayerInFront()) SetState(State.Aim);
                break;

            case State.Aim:
                TurnToPlayer();                // ← мой: поворачиваюсь к зайцу
                if (!PlayerInFront()) SetState(State.Idle);
                else if (timer > stats.aimTime)
                {
                    Fire();   // Assignment 14-15
                    shotSound.Play(voice);
                    SetState(State.Cooldown);
                }
                break;

            case State.Cooldown:
                if (timer > stats.cooldown) SetState(State.Idle);
                break;
        }
    }

    void Fire()   // Assignment 14-15
    {
        if (usePool)
        {
            Needle n = pool.Get();   // берёт выключенную иголку, новую создаёт только если свободных нет
            n.transform.SetPositionAndRotation(muzzle.position, muzzle.rotation);
        }
        else
        {
            Instantiate(needle, muzzle.position, muzzle.rotation);   // как было: мусор для GC каждый выстрел
        }
    }

    bool PlayerInFront()                       // ← мой: дистанция + угол от «перёда»
    {
        Vector3 toPlayer = player.position - transform.position;
        if (toPlayer.magnitude > stats.range) return false;
        if (Vector3.Angle(startForward, toPlayer) > stats.fov / 2f) return false;
        return true;
    }

    void TurnToPlayer()                        // ← мой: плавный поворот Slerp
    {
        Vector3 dir = player.position - transform.position;
        dir.y = 0f;
        Quaternion look = Quaternion.LookRotation(dir);
        transform.rotation = Quaternion.Slerp(transform.rotation, look, stats.turnSpeed * Time.deltaTime);
    }

    void SetState(State next)
    {
        state = next;
        timer = 0f;
        stateLabel.text = next.ToString();
        aimLaser.SetActive(next == State.Aim);
        if (next == State.Aim) aimSound.Play(voice);
    }
}