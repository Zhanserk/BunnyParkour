using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.AI;

public class Fox : MonoBehaviour
{
    enum State { Patrol , Chase , Attack , Rest}

    [SerializeField] Transform player;
    [SerializeField] Transform[] points;
    [SerializeField] TMP_Text stateLabel;
    [SerializeField] GameObject warnRing;
    [SerializeField] LayerMask walls;

    [SerializeField] FoxStats stats;




    NavMeshAgent agent;
    State state;

    float timer;
    float lostTimer;
    int i;


    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        SetState(State.Patrol);


        
        
    }

    void Update()
    {
        
        timer += Time.deltaTime;



        switch (state)
        {
            case State.Patrol:
                Patrol();
                if (CanSeePlayer())
                {
                    SetState(State.Chase);
                }
                break;
            case State.Chase:
                Chase();
                break;

            case State.Attack:
                Attack();
                break;

            case State.Rest:
                if(timer >= stats.restTime)
                {
                    SetState(State.Chase);
                }
                break;


             




            


        }
    }

    void SetState(State next)
    {
        state = next;
        timer = 0f;
        lostTimer = 0f;
        stateLabel.text = next.ToString();
        agent.isStopped = (next == State.Attack ||  next == State.Rest);
        warnRing.SetActive (next == State.Attack);
        if(next == State.Patrol)
        {
            agent.SetDestination(points[i].position);
        }



    }

    void Patrol()
    {

        // Debug.Log("строю: " + agent.pathPending + "   осталось: " + agent.remainingDistance);

        if(!agent.pathPending && agent.remainingDistance < stats.arriveDistance)
        {
            i = (i + 1 ) % points.Length;
            agent.SetDestination(points[i].position);

        }
    }


    bool CanSeePlayer()
    {
        Vector3 toPlayer = player.position - transform.position;
        if(toPlayer.magnitude > stats.viewRange)
        {
            return false;

        }
        if (Vector3.Angle(transform.forward , toPlayer) > stats.fov / 2f)
        {
            return false;
        }

        Vector3 eye = transform.position + Vector3.up * stats.eyeHeight;
        Vector3 target = player.position + Vector3.up * stats.eyeHeight;
        Vector3 dir = target - eye;
        Debug.DrawRay(eye, dir, Color.red);   // нарисовать луч красным
        if(Physics.Raycast(eye , dir.normalized , dir.magnitude , walls))
        {
            return false;

        }


        return true;


        
        }

    void Chase()
    {
       agent.SetDestination(player.position);
        if (CanSeePlayer())
        {
            lostTimer = 0f;
        }
        else
        {
            lostTimer += Time.deltaTime;

        }

        if(stats.loseTime < lostTimer)
        {
            SetState(State.Patrol);
            return;

        }

        if(Vector3.Distance(transform.position , player.position) <= stats.attackRange)
        {
            SetState(State.Attack);

        }


    }

    void Attack()
    {
        if(timer >= stats.windUp)
        {
            if(Vector3.Distance(transform.position , player.position) <= stats.attackRange + stats.biteExtraRange)
            {
                player.GetComponent<Health>().Hurt();
            } 

            
        SetState(State.Rest);
        }
    }
    




    void LateUpdate()
    {
        stateLabel.transform.rotation = Camera.main.transform.rotation;

    }



}