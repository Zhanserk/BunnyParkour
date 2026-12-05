using UnityEngine;

[DefaultExecutionOrder(100)]
public class CameraShake : MonoBehaviour
{
    static CameraShake _instance;

    [SerializeField] float duration = 0.2f;   // с
    [SerializeField] float strength = 0.15f;  // м

    float _left;          
    Vector3 _offset;      

    void Awake() { _instance = this; }

    public static void Shake()
    {
        if (!JuiceSwitch.On || _instance == null) return;
        _instance._left = _instance.duration;
    }

    void Update()
    {
        transform.position -= _offset;   
        _offset = Vector3.zero;
    }

    void LateUpdate()
    {
        if (!JuiceSwitch.On) _left = 0f;
        if (_left <= 0f) return;

        _left -= Time.deltaTime;
        float fade = Mathf.Clamp01(_left / duration);   // 1 -> 0
        Vector3 random = Random.insideUnitSphere * strength * fade;
        _offset = new Vector3(random.x, random.y, 0f);
        transform.position += _offset;
    }
}
