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
    [SerializeField] RandomSound aimSound;
    [SerializeField] RandomSound shotSound;

    [SerializeField] bool usePool = true;

    ObjectPool<Needle> pool;

    State state;
    float timer;
    AudioSource voice;
    Vector3 startForward;

    void Awake()
    {
        pool = new ObjectPool<Needle>(
            createFunc: () => { Needle n = Instantiate(needle).GetComponent<Needle>(); n.pool = pool; return n; },
            actionOnGet: n => n.gameObject.SetActive(true),
            actionOnRelease: n => n.gameObject.SetActive(false),
            actionOnDestroy: n => Destroy(n.gameObject),
            collectionCheck: true, defaultCapacity: 5, maxSize: 10);
    }

    void Start()
    {
        voice = GetComponent<AudioSource>();
        startForward = transform.forward;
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
                TurnToPlayer();
                if (!PlayerInFront()) SetState(State.Idle);
                else if (timer > stats.aimTime)
                {
                    Fire();
                    shotSound.Play(voice);
                    SetState(State.Cooldown);
                }
                break;

            case State.Cooldown:
                if (timer > stats.cooldown) SetState(State.Idle);
                break;
        }
    }

    void Fire()
    {
        if (usePool)
        {
            Needle n = pool.Get();
            n.transform.SetPositionAndRotation(muzzle.position, muzzle.rotation);
        }
        else
        {
            Instantiate(needle, muzzle.position, muzzle.rotation);
        }
    }

    bool PlayerInFront()
    {
        Vector3 toPlayer = player.position - transform.position;
        if (toPlayer.magnitude > stats.range) return false;
        if (Vector3.Angle(startForward, toPlayer) > stats.fov / 2f) return false;
        return true;
    }

    void TurnToPlayer()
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