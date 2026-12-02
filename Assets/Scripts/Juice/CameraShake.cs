using UnityEngine;

// Assignment 13: тряска камеры. Висит на Main Camera рядом с CameraFollow.
// CameraFollow каждый кадр тянет камеру к зайцу от ТЕКУЩЕЙ позиции, поэтому тряска не должна в ней оставаться:
//  1) Update (до CameraFollow) убирает вчерашнее смещение,
//  2) LateUpdate (после CameraFollow, порядок 100) добавляет новое.
// Так CameraFollow всегда видит чистую позицию и не борется с тряской.
[DefaultExecutionOrder(100)]
public class CameraShake : MonoBehaviour
{
    static CameraShake _instance;

    [SerializeField] float duration = 0.2f;   // с
    [SerializeField] float strength = 0.15f;  // м, сила в начале, дальше затухает

    float _left;          // сколько ещё трясти
    Vector3 _offset;      // смещение, которое сейчас прибавлено к камере

    void Awake() { _instance = this; }

    // Вызывать только на сильных событиях: урон, удар козла, смерть
    public static void Shake()
    {
        if (!JuiceSwitch.On || _instance == null) return;
        _instance._left = _instance.duration;
    }

    void Update()
    {
        transform.position -= _offset;   // вернули камеру на место, где её оставил CameraFollow
        _offset = Vector3.zero;
    }

    void LateUpdate()
    {
        if (!JuiceSwitch.On) _left = 0f;
        if (_left <= 0f) return;

        // Обычный Time.deltaTime: на паузе (timeScale 0) тряска стоит
        _left -= Time.deltaTime;
        float fade = Mathf.Clamp01(_left / duration);   // 1 -> 0
        Vector3 random = Random.insideUnitSphere * strength * fade;
        _offset = new Vector3(random.x, random.y, 0f);
        transform.position += _offset;
    }
}
