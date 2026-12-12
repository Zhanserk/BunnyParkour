using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class Health : MonoBehaviour
{

    [SerializeField] PlayerStats stats;

    public int hp;

    public TMP_Text hptext;

    [SerializeField] RandomSound hurtSounds;

    private bool _dead;

    [SerializeField] ParticleSystem hurtFx;
    [SerializeField] ParticleSystem deathFx;
    [SerializeField] float deathDelay = 0.4f;
    private HitFlash _flash;

    [SerializeField] DeathScreen deathScreen;
    private Vector3 _startPos;
    private bool _respawnSet;

    private AudioSource _audio;

    private bool _safe;

    private Renderer[] _parts;

    void Awake()
    {
        _parts = GetComponentsInChildren<Renderer>();
        _audio = GetComponent<AudioSource>();
        _flash = GetComponent<HitFlash>();
        hp = stats.maxHp;
    }

    void Start()
    {
        if (!_respawnSet) _startPos = transform.position;
        Showhp();

    }

    private void Showhp()
    {
        hptext.text = Loc.T("HP") + ": " + hp;

    }

    public void Hurt()
    {

        if (_safe || _dead)
        {
            return;

        }

        hp -= stats.hurtDamage;
        if (hp > 0) hurtSounds.Play(_audio);
        Showhp();

        JuiceSwitch.Spawn(hurtFx, transform.position + Vector3.up * 0.5f);
        if (_flash != null) _flash.Flash();
        CameraShake.Shake();
        HitStop.Do();
        if(hp <= 0)
        {
            Die();

        }
        else
        {
            StartCoroutine(Blink());
        }

    }

    public void SetRespawn(Vector3 point)
    {
        _startPos = point;
        _respawnSet = true;
    }

    public void Fall()
    {
        if (_dead) return;

        // Falling costs one HP even during damage invulnerability.
        hp = Mathf.Max(0, hp - 1);
        Showhp();

        if (hp <= 0)
        {
            Die();
            return;
        }

        RespawnAtCheckpoint();
    }

    private void RespawnAtCheckpoint()
    {
        transform.SetParent(null);
        Rigidbody rb = GetComponent<Rigidbody>();

        if (rb != null)
        {
            rb.position = _startPos;
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
        else
        {
            transform.position = _startPos;
        }

        PlayerController player = GetComponent<PlayerController>();
        if (player != null) player.ResetAfterFall();
    }

    public void Die()
    {
        if (_dead) return;
        _dead = true;
        SoundManager.Instance.PlayDeath();
        StopAllCoroutines();
        StartCoroutine(Restart());
    }

    private IEnumerator Restart()
    {
        if (JuiceSwitch.On)
        {
            JuiceSwitch.Spawn(deathFx, transform.position + Vector3.up * 0.5f);
            CameraShake.Shake();
            for (int i = 0; i < _parts.Length; i++) _parts[i].enabled = false;
            yield return new WaitForSecondsRealtime(deathDelay);
        }
        if (deathScreen != null)
        {
            deathScreen.Show();
            yield break;
        }
        Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void Revive()
    {
        if (!_dead) return;
        _dead = false;
        hp = 1;
        Showhp();
        for (int i = 0; i < _parts.Length; i++) _parts[i].enabled = true;

        if (transform.position.y <= stats.fallDeathY)
        {
            RespawnAtCheckpoint();
        }
        StartCoroutine(Blink());
    }

    private IEnumerator Blink()
    {
        _safe = true;
        for(int i  = 0 ; i < stats.blinkCount ; i++)
        {
            for(int j = 0 ; j < _parts.Length ; j++)
            {
                _parts[j].enabled = !_parts[j].enabled;

            }
            yield return new WaitForSeconds(stats.blinkInterval);
        }
        for(int i = 0 ; i < _parts.Length ; i++)
        {
            _parts[i].enabled =true;

        }
        _safe = false;

    }

    public void Heal()
    {

        if(hp < stats.maxHp)
        {
            hp = Mathf.Min(hp + stats.healAmount, stats.maxHp);

            Showhp();

        }
    }

}
