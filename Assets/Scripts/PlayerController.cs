using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using UnityEngine.SceneManagement;



public class PlayerController : MonoBehaviour

{
    [SerializeField] PlayerStats stats;

    [SerializeField] LevelManager levelManager;

    bool _goalSet;

    [SerializeField] RandomSound jumpSounds;      // Assignment 12: прыжок (2-3 варианта)
    [SerializeField] RandomSound pickupSounds;    // Assignment 12: морковка (2-3 варианта)
    [SerializeField] AudioClip landSound;         // Assignment 12: приземление
    [SerializeField] AudioClip healSound;         // Assignment 12: сердечко
    [SerializeField] float landMinSpeed = 2f;     // Assignment 12: м/с, при более медленном падении приземление не звучит
    bool _finished;                               // Assignment 12: уровень уже пройден (чтобы победа не звучала дважды)

    [SerializeField] ParticleSystem dustFx;       // Assignment 13: пыль при прыжке и приземлении
    [SerializeField] ParticleSystem carrotFx;     // Assignment 13: блёстки морковки
    [SerializeField] ParticleSystem heartFx;      // Assignment 13: блёстки сердечка
    [SerializeField] ParticleSystem winFx;        // Assignment 13: конфетти у портала
    [SerializeField] float winDelay = 0.6f;       // Assignment 13: с, пауза перед следующей сценой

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
       if(!_goalSet)
       {
           _totalcarrot =  GameObject.FindGameObjectsWithTag("CollectiveCoin").Length;
       }
        ShowCarrots();


    }

    public void SetCarrotGoal(int goal)
    {
        _totalcarrot = goal;
        _goalSet = true;
    }

    void FixedUpdate()
    {
        _rd.linearVelocity = (new Vector3 (_move.x  * stats.moveSpeed, _rd.linearVelocity.y , _move.y * stats.moveSpeed));
        if(_move.magnitude > 0.1f)
        {
           transform.rotation = Quaternion.LookRotation(new Vector3(_move.x ,  0 , _move.y));
        }
        
    }

    void Update()
    {
        if(transform.position.y <= stats.fallDeathY)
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
        jumpSounds.Play(_audio);   // Assignment 12: звук прыжка
        JuiceSwitch.Spawn(dustFx, transform.position + Vector3.up * 0.05f);   // Assignment 13: пыль под ногами


    }

    // Assignment 12: звук приземления, если заяц упал на землю с заметной скоростью
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Ground" && Mathf.Abs(collision.relativeVelocity.y) > landMinSpeed)
        {
            _audio.pitch = 1f;
            _audio.PlayOneShot(landSound);
            JuiceSwitch.Spawn(dustFx, transform.position + Vector3.up * 0.05f);   // Assignment 13: пыль при приземлении
        }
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
        carrottext.text = Loc.T("Carrots") + ": " + _carrots + " / " + _totalcarrot;   // Assignment 14-15

    }

    void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.tag == "CollectiveCoin")
        {
            _carrots++;
            JuiceSwitch.Spawn(carrotFx, other.transform.position);   // Assignment 13: блёстки (без тряски)
            Destroy(other.gameObject);
            pickupSounds.Play(_audio);   // Assignment 12: звук морковки

            ShowCarrots();


        }
        if(other.gameObject.tag == "Hazard")
        {
            _health.Hurt();
        }

        if(other.gameObject.tag == "Heart")

        {
            JuiceSwitch.Spawn(heartFx, other.transform.position);   // Assignment 13: блёстки другого цвета

            Destroy(other.gameObject);

            _audio.pitch = 1f;
            _audio.PlayOneShot(healSound);   // Assignment 12: звук сердечка


            _health.Heal();

        }

        if(other.gameObject.tag == "Exit" && _carrots >= _totalcarrot)
        {
            if(_finished) return;                 // Assignment 12
            _finished = true;
            SoundManager.Instance.PlayWin();      // Assignment 12: победа (звук не обрывается при смене сцены)
            if(levelManager != null) levelManager.Complete();
            StartCoroutine(LoadNext());   // Assignment 13: конфетти, пауза, потом следующая сцена


        }

    }

    // Assignment 13: то же самое, что было (LoadScene), но с конфетти и паузой 0.6 с
    IEnumerator LoadNext()
    {
        if (JuiceSwitch.On && winFx != null)
        {
            JuiceSwitch.Spawn(winFx, transform.position + Vector3.up * 0.5f);
            yield return new WaitForSecondsRealtime(winDelay);   // Realtime: не зависит от timeScale
        }
        Time.timeScale = 1;   // если нажали паузу за эти 0.6 с, новая сцена не должна стоять
        if (Ads.Instance != null) Ads.Instance.ShowInterstitialBetweenLevels();   // Assignment 14-15: уровень пройден = естественная пауза
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }
}