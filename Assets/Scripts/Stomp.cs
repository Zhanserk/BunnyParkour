using UnityEngine;
using UnityEngine.Events;

public class Stomp : MonoBehaviour
{

    [SerializeField] StompStats stats;
    [SerializeField] UnityEvent onStopm;

    void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.tag != "Player")
        {
            return;

        }
        float dy = collision.transform.position.y - transform.position.y;
        Debug.Log(name + ": hero is " + dy.ToString("0.00") + "m.higer");

        if(dy < stats.headHeight)
        {
            return;

        }

        // Rigidbody rb = collision.rigidbody;
        // rb.linearVelocity = new Vector3(rb.linearVelocity.x , stats.bounceSpeed, rb.linearVelocity.z);

        collision.gameObject.GetComponent<PlayerController>().Bounce(stats.bounceSpeed);
        


        onStopm.Invoke();


    }



}
