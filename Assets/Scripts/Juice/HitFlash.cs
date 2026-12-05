using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HitFlash : MonoBehaviour
{
    [SerializeField] float flashTime = 0.13f;   // с, за сколько вспышка гаснет

    static readonly int FlashId = Shader.PropertyToID("_FlashAmount");

    Renderer[] _parts;
    MaterialPropertyBlock _block;
    Coroutine _run;

    void Awake()
    {
        _block = new MaterialPropertyBlock();

        // Берём только те Renderer, у которых в материале есть _FlashAmount
        List<Renderer> list = new List<Renderer>();
        foreach (Renderer r in GetComponentsInChildren<Renderer>(true))
        {
            if (r.sharedMaterial != null && r.sharedMaterial.HasProperty(FlashId)) list.Add(r);
        }
        _parts = list.ToArray();
    }

    public void Flash()
    {
        if (!JuiceSwitch.On || _parts.Length == 0) return;
        if (_run != null) StopCoroutine(_run);
        _run = StartCoroutine(Fade());
    }

    IEnumerator Fade()
    {
        // Time.deltaTime: на hit stop вспышка стоит белой, потом гаснет
        for (float t = 0f; t < flashTime; t += Time.deltaTime)
        {
            SetFlash(1f - t / flashTime);
            yield return null;
        }
        Clear();
    }

    void SetFlash(float value)
    {
        foreach (Renderer r in _parts)
        {
            r.GetPropertyBlock(_block);
            _block.SetFloat(FlashId, value);
            r.SetPropertyBlock(_block);
        }
    }

    // Убираем блок совсем: материал снова обычный
    void Clear()
    {
        foreach (Renderer r in _parts) r.SetPropertyBlock(null);
        _run = null;
    }

    void OnDisable()
    {
        if (_run != null) Clear();
    }
}
