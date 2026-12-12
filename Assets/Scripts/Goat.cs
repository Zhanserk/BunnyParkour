using TMPro;
using UnityEngine;
using UnityEngine.AI;

public class Goat : MonoBehaviour
{
    enum State { Idle, WindUp, Dash, Stunned, Return }

    [SerializeField] Transform player;
    [SerializeField] GameObject dashLane;
    [SerializeField] TMP_Text stateLabel;
    [SerializeField] GoatStats stats;
    [SerializeField]  ParticleSystem  defeatFx;


    NavMeshAgent agent;
    State state;
    float timer;

    Vector3 home;
    Vector3 startForward;

    Vector3 dashDir;
    float dashed;
    bool hasHit;

    int hits;


    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.speed = stats.returnSpeed;
        agent.angularSpeed = stats.returnTurnSpeed;

        home = transform.position;
        startForward = transform.forward;
        SetState(State.Idle);
    }

    void Update()
    {
        timer += Time.deltaTime;

        switch (state)
        {
            case State.Idle:
                if (timer >= stats.idleCooldown && CanSeePlayer())
                    SetState(State.WindUp);
                break;

            case State.WindUp:
                TurnToPlayer();
                if (timer > stats.windUp)
                {
                    dashDir = transform.forward;
                    SetState(State.Dash);
                }
                break;

            case State.Dash:
                float step = stats.dashSpeed * Time.deltaTime;
                agent.Move(dashDir * step);
                dashed += step;

                if (!hasHit && Vector3.Distance(transform.position, player.position) < stats.hitRange)
                {
                    player.GetComponent<Health>().Hurt();
                    hasHit = true;
                }

                if (dashed >= stats.dashDistance) SetState(State.Stunned);
                break;

            case State.Stunned:
                if (timer >= stats.stunTime) SetState(State.Return);
                break;

            case State.Return:
                if (!agent.pathPending && agent.remainingDistance < stats.arriveDistance)
                    SetState(State.Idle);
                break;
        }
    }

    void LateUpdate()
    {
        stateLabel.transform.rotation = Camera.main.transform.rotation;
    }

    void SetState(State next)
    {
        state = next;
        timer = 0f;
        stateLabel.text = next.ToString();
        dashLane.SetActive(next == State.WindUp);
        agent.isStopped = (next != State.Return);

        if (next == State.Dash)
        {
            dashed = 0f;
            hasHit = false;
        }
        if (next == State.Return) agent.SetDestination(home);
        if (next == State.Idle) transform.forward = startForward;
    }

    bool CanSeePlayer()
    {
        Vector3 toPlayer = player.position - transform.position;
        if (toPlayer.magnitude > stats.triggerRange) return false;
        if (Vector3.Angle(startForward, toPlayer) > stats.fov / 2f) return false;
        return true;
    }

    void TurnToPlayer()
    {
        Vector3 dir = player.position - transform.position;
        dir.y = 0f;
        if (dir == Vector3.zero) return;
        Quaternion look = Quaternion.LookRotation(dir);
        transform.rotation = Quaternion.Slerp(transform.rotation, look, stats.turnSpeed * Time.deltaTime);
    }

    public void OnStomped()
    {


        hits++;
        if(hits >= stats.stompsToDefeat)
        {
            JuiceSwitch.Spawn(defeatFx , transform.position + Vector3.up * 0.5f);
            gameObject.SetActive(false);
            return;


        }
        SetState(State.Stunned);

    }
}