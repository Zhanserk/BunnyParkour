using UnityEngine;

public class FallingPlatform : MonoBehaviour
{
    enum State { Idle, Shaking, Falling, Waiting }

    [SerializeField] PlatformStats stats;
    [SerializeField] Transform look;

    State state = State.Idle;
    float timer;
    Vector3 startPosition;
    Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        startPosition = transform.position;
    }

    void OnCollisionEnter(Collision collision)
    {
        if (state == State.Idle && collision.gameObject.CompareTag("Player"))
            ChangeState(State.Shaking);
    }

    void FixedUpdate()
    {
        timer += Time.fixedDeltaTime;

        switch (state)
        {
            case State.Shaking:
                look.localPosition = new Vector3(Mathf.Sin(timer * 60f) * 0.06f, 0f, 0f);
                if (timer >= stats.shakeTime) ChangeState(State.Falling);
                break;

            case State.Falling:
                rb.MovePosition(rb.position + Vector3.down * stats.fallSpeed * Time.fixedDeltaTime);
                if (timer >= stats.fallTime) ChangeState(State.Waiting);
                break;

            case State.Waiting:
                if (timer >= stats.returnTime)
                {
                    rb.position = startPosition;
                    ChangeState(State.Idle);
                }
                break;
        }
    }

    void ChangeState(State next)
    {
        state = next;
        timer = 0f;
        look.localPosition = Vector3.zero;
    }
}
