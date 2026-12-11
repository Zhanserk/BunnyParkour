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

    [SerializeField] RandomSound jumpSounds;
    [SerializeField] RandomSound pickupSounds;
    [SerializeField] AudioClip landSound;
    [SerializeField] AudioClip healSound;
    [SerializeField] float landMinSpeed = 2f;
    bool _finished;

    [SerializeField] ParticleSystem dustFx;
    [SerializeField] ParticleSystem carrotFx;
    [SerializeField] ParticleSystem heartFx;
    [SerializeField] ParticleSystem winFx;
    [SerializeField] float winDelay = 0.6f;

    private AudioSource _audio;

    private Health _health;

    private Animator _anim;

    private bool _isGround;
    private bool _bounceJumpAvailable;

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
        if(_rd.position.y <= stats.fallDeathY)
        {
            _health.Fall();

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
        if (!_isGround && !_bounceJumpAvailable)
        {
            return;
        }

        _bounceJumpAvailable = false;
        _isGround = false;
        _rd.linearVelocity = new Vector3(_rd.linearVelocity.x , stats.jumpSpeed , _rd.linearVelocity.z  );
        jumpSounds.Play(_audio);
        JuiceSwitch.Spawn(dustFx, transform.position + Vector3.up * 0.05f);

    }

    public void Bounce(float speed)
    {
        Vector3 current = _rd.linearVelocity;
        current.y = speed;
        _rd.linearVelocity = current;

        _isGround = false;
        _bounceJumpAvailable = true;
    }

    public void ResetAfterFall()
    {
        _isGround = false;
        _bounceJumpAvailable = false;
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Ground" && Mathf.Abs(collision.relativeVelocity.y) > landMinSpeed)
        {
            _audio.pitch = 1f;
            _audio.PlayOneShot(landSound);
            JuiceSwitch.Spawn(dustFx, transform.position + Vector3.up * 0.05f);
        }
    }

     void OnCollisionStay(Collision other) {
        if(other.gameObject.tag == "Ground")
        {
            _isGround = true;
            if (_rd.linearVelocity.y <= 0f)
            {
                _bounceJumpAvailable = false;
            }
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
        carrottext.text = Loc.T("Carrots") + ": " + _carrots + " / " + _totalcarrot;

    }

    void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.tag == "CollectiveCoin")
        {
            _carrots++;
            JuiceSwitch.Spawn(carrotFx, other.transform.position);
            Destroy(other.gameObject);
            pickupSounds.Play(_audio);

            ShowCarrots();

        }
        if(other.gameObject.tag == "Hazard")
        {
            _health.Hurt();
        }

        if(other.gameObject.tag == "Heart")

        {
            JuiceSwitch.Spawn(heartFx, other.transform.position);

            Destroy(other.gameObject);

            _audio.pitch = 1f;
            _audio.PlayOneShot(healSound);

            _health.Heal();

        }

        if(other.gameObject.tag == "Exit" && _carrots >= _totalcarrot)
        {
            if(_finished) return;
            _finished = true;
            SoundManager.Instance.PlayWin();
            if(levelManager != null) levelManager.Complete();
            StartCoroutine(LoadNext());

        }

    }

    IEnumerator LoadNext()
    {
        if (JuiceSwitch.On && winFx != null)
        {
            JuiceSwitch.Spawn(winFx, transform.position + Vector3.up * 0.5f);
            yield return new WaitForSecondsRealtime(winDelay);
        }
        Time.timeScale = 1;
        if (Ads.Instance != null) Ads.Instance.ShowInterstitialBetweenLevels();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }
}