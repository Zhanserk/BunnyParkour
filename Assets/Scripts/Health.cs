using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using JetBrains.Annotations;
using Unity.VisualScripting;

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
        Showhp();

 
    }

    private void Showhp()
    {
        hptext.text = "HP: " + hp;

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
        Time.timeScale = 1;   // если нажали паузу за эти 0.4 с, новая сцена не должна стоять
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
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
