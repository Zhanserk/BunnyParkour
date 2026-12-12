using System.Collections;
using System.Collections.Generic;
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
    private bool _airJumpAvailable;
    private bool _ignoreGroundUntilDescending;
    private float _coyoteTimer;
    private float _jumpBufferTimer;
    private readonly HashSet<Collider> _groundContacts = new HashSet<Collider>();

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
        if (_rd.linearVelocity.y <= 0f)
        {
            _ignoreGroundUntilDescending = false;
        }

        _groundContacts.RemoveWhere(c => c == null || !c.enabled || !c.gameObject.activeInHierarchy);
        RefreshGroundState();

        if (_isGround)
        {
            _coyoteTimer = stats.coyoteTime;
        }
        else
        {
            _coyoteTimer = Mathf.Max(0f, _coyoteTimer - Time.fixedDeltaTime);
        }

        if (_jumpBufferTimer > 0f)
        {
            TryJump();
            if (_jumpBufferTimer > 0f)
            {
                _jumpBufferTimer = Mathf.Max(0f, _jumpBufferTimer - Time.fixedDeltaTime);
            }
        }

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
        Vector2 input = value.Get<Vector2>();
        float deadzone = Mathf.Clamp01(stats.moveDeadzone);

        if (input.magnitude < deadzone)
        {
            _move = Vector2.zero;
        }
        else
        {
            _move = input;
        }

    }

    public void OnJump()
    {
        _jumpBufferTimer = stats.jumpBufferTime;
        TryJump();
    }

    private void TryJump()
    {
        bool groundJump = _isGround || _coyoteTimer > 0f;
        float jumpSpeed = stats.jumpSpeed;

        if (!groundJump)
        {
            if (!_airJumpAvailable) return;

            _airJumpAvailable = false;
            jumpSpeed = stats.doubleJumpSpeed;
        }

        _jumpBufferTimer = 0f;
        _coyoteTimer = 0f;
        _groundContacts.Clear();
        _isGround = false;
        _ignoreGroundUntilDescending = true;
        _rd.linearVelocity = new Vector3(_rd.linearVelocity.x, jumpSpeed, _rd.linearVelocity.z);
        jumpSounds.Play(_audio);
        JuiceSwitch.Spawn(dustFx, transform.position + Vector3.up * 0.05f);

    }

    public void Bounce(float speed)
    {
        Vector3 current = _rd.linearVelocity;
        current.y = speed;
        _rd.linearVelocity = current;

        _coyoteTimer = 0f;
        _groundContacts.Clear();
        _isGround = false;
        _ignoreGroundUntilDescending = true;
        _airJumpAvailable = true;
    }

    public void ResetAfterFall()
    {
        _coyoteTimer = 0f;
        _jumpBufferTimer = 0f;
        _groundContacts.Clear();
        _ignoreGroundUntilDescending = false;
        _isGround = false;
        _airJumpAvailable = false;
    }

    // Only the upper surface of an island counts as ground.
    bool HasGroundContact(Collision collision)
    {
        if (!collision.gameObject.CompareTag("Ground")) return false;

        for (int i = 0; i < collision.contactCount; i++)
        {
            if (collision.GetContact(i).normal.y > 0.5f) return true;
        }

        return false;
    }

    void UpdateGroundContact(Collision collision, bool supported)
    {
        if (_ignoreGroundUntilDescending) supported = false;

        if (supported)
        {
            _groundContacts.Add(collision.collider);
            _coyoteTimer = stats.coyoteTime;
            _airJumpAvailable = true;
        }
        else
        {
            _groundContacts.Remove(collision.collider);
        }

        RefreshGroundState();
    }

    void OnCollisionEnter(Collision collision)
    {
        bool supported = HasGroundContact(collision);
        UpdateGroundContact(collision, supported);

        if (supported && !_ignoreGroundUntilDescending && Mathf.Abs(collision.relativeVelocity.y) > landMinSpeed)
        {
            _audio.pitch = 1f;
            _audio.PlayOneShot(landSound);
            JuiceSwitch.Spawn(dustFx, transform.position + Vector3.up * 0.05f);
        }
    }

    void OnCollisionStay(Collision collision)
    {
        UpdateGroundContact(collision, HasGroundContact(collision));
    }

    void OnCollisionExit(Collision collision)
    {
        _groundContacts.Remove(collision.collider);
        RefreshGroundState();
    }

    private void RefreshGroundState()
    {
        _isGround = _groundContacts.Count > 0;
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
