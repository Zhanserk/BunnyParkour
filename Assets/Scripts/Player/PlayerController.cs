using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using Unity.VisualScripting;
using UnityEngine.SceneManagement;



public class PlayerController : MonoBehaviour

{
    [SerializeField] PlayerStats stats;


    public AudioClip jumpSound;

    public AudioClip coinSound;

    private AudioSource _audio;

    private Health _health;

    private Animator _anim;

    









      

    private bool _isGround;

    public TMP_Text carrottext;


    private int _carrots;

    private int _totalcarrot;





    private Rigidbody _rd;

    private Vector2 _move;


     void Awake()
    {
        _rd = GetComponent<Rigidbody>();

        _health = GetComponent<Health>();
        _audio = GetComponent<AudioSource>();
        _anim = GetComponentInChildren<Animator>();




        
    }

    void Start()
    {
        ShowCarrots();


    }

    void FixedUpdate()
    {
        _rd.linearVelocity = (new Vector3 (_move.x  * stats.movespeed, _rd.linearVelocity.y , _move.y * stats.movespeed));
        if(_move.magnitude > 0.1f)
        {
           transform.rotation = Quaternion.LookRotation(new Vector3(_move.x ,  0 , _move.y));
        }
        
    }

    void Update()
    {
        if(transform.position.y <= stats.fallDeatY)
        {
            _health.Die();

        }

        _anim.SetFloat("Speed" , _move.magnitude);
        _anim.SetBool("Grounded" , _isGround);
    }

    public void OnMove(InputValue value)
    {
        _move = value.Get<Vector2>();

    }

    public void OnJump()
    {
        if(!_isGround)
        {
            return;

        }

        _rd.linearVelocity = new Vector3(_rd.linearVelocity.x , stats.jumpSpeed , _rd.linearVelocity.z  );
        _audio.PlayOneShot(jumpSound);


    }

     void OnCollisionStay(Collision other) {
        if(other.gameObject.tag == "Ground")
        {
            _isGround = true;
        }   
    }





    void OnCollisionExit(Collision collision)
    {
       if(collision.gameObject.tag == "Ground")
        {
            _isGround = false;

        } 
    }


    void ShowCarrots()
    {
        carrottext.text = "Carrots: " + _carrots + " / " + _totalcarrot;

    }

    void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.tag == "CollectiveCoin")
        {
            _carrots++;
            Destroy(other.gameObject);
            _audio.PlayOneShot(coinSound);

            ShowCarrots();


        }
        if(other.gameObject.tag == "Hazard")
        {
            _health.Hurt();
        }

        if(other.gameObject.tag == "Heart")

        {      
            

            Destroy(other.gameObject);

            _audio.PlayOneShot(coinSound);


            _health.Heal();

        }

        if(other.gameObject.tag == "Exit" && _carrots >= _totalcarrot)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);


        }
        
    }

    public void SetCarrotGoal(int goal)
    {
        // Debug.Log("пришёл конверт: " + goal);
        
        _totalcarrot = goal;

        ShowCarrots();


    }
}