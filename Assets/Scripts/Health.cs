using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class Health : MonoBehaviour
{

    [SerializeField] PlayerStats stats;

    public int hp;

    public TMP_Text hptext;

    [SerializeField] RandomSound hurtSounds;   // Assignment 12: урон (2-3 варианта)

    private bool _dead;   // Assignment 12: смерть засчитывается только один раз

    [SerializeField] ParticleSystem hurtFx;       // Assignment 13: искры при уроне
    [SerializeField] ParticleSystem deathFx;      // Assignment 13: вспышка при смерти
    [SerializeField] float deathDelay = 0.4f;     // Assignment 13: с, сколько видна вспышка до рестарта
    private HitFlash _flash;                      // Assignment 13


    [SerializeField] DeathScreen deathScreen;    // Assignment 14-15: экран смерти с "+1 life (ad)"
    private Vector3 _startPos;                   // Assignment 14-15: куда вернуть, если упал

    private AudioSource _audio;

    private bool _safe;

    private Renderer[] _parts;





    void Awake()
    {
        _parts = GetComponentsInChildren<Renderer>();
        _audio = GetComponent<AudioSource>();
        _flash = GetComponent<HitFlash>();   // Assignment 13
        hp = stats.maxHp;
    }



    void Start()
    {
        _startPos = transform.position;   // Assignment 14-15: LevelManager уже поставил спавн в Awake
        Showhp();

 
    }

    private void Showhp()
    {
        hptext.text = Loc.T("HP") + ": " + hp;   // Assignment 14-15: kk/ru/en

    }

    public void Hurt()
    {

        if (_safe || _dead)   // Assignment 13: после смерти урон уже не считаем
        {
            return;

        }

        hp -= stats.hurtDamage;
        if (hp > 0) hurtSounds.Play(_audio);   // Assignment 12: урон; при смерти звучит death
        Showhp();

        // Assignment 13: искры, вспышка, тряска и hit stop при каждом уроне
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

    public void Die()
    {
        if (_dead) return;                       // Assignment 12
        _dead = true;
        SoundManager.Instance.PlayDeath();       // Assignment 12: смерть и проигрыш, звук не обрывается при перезагрузке
        StopAllCoroutines();                     // Assignment 13: Blink больше не нужен
        StartCoroutine(Restart());
    }

    // Assignment 13: вспышка частиц, короткая пауза, потом рестарт как раньше
    private IEnumerator Restart()
    {
        if (JuiceSwitch.On)
        {
            JuiceSwitch.Spawn(deathFx, transform.position + Vector3.up * 0.5f);
            CameraShake.Shake();
            for (int i = 0; i < _parts.Length; i++) _parts[i].enabled = false;   // заяц "лопнул", остаётся вспышка
            yield return new WaitForSecondsRealtime(deathDelay);                 // Realtime: не зависит от hit stop
        }
        if (deathScreen != null)   // Assignment 14-15: игрок сам выбирает: реклама за жизнь или заново
        {
            deathScreen.Show();
            yield break;
        }
        Time.timeScale = 1;   // если нажали паузу за эти 0.4 с, новая сцена не должна стоять
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // Assignment 14-15: +1 жизнь после досмотренной рекламы (вызывает DeathScreen)
    public void Revive()
    {
        if (!_dead) return;
        _dead = false;
        hp = 1;
        Showhp();
        for (int i = 0; i < _parts.Length; i++) _parts[i].enabled = true;

        if (transform.position.y <= stats.fallDeathY)   // упал вниз -> назад на старт уровня
        {
            transform.position = _startPos;
            Rigidbody rb = GetComponent<Rigidbody>();
            if (rb != null) rb.linearVelocity = Vector3.zero;
        }
        StartCoroutine(Blink());   // пара секунд неуязвимости, как после удара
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
