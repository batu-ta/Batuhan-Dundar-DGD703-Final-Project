using UnityEngine;

public class FloatMotion : MonoBehaviour
{
    [SerializeField] float amplitude = 22f;
    [SerializeField] float period = 5.5f;

    RectTransform rect;
    Vector2 origin;

    void Awake()
    {
        rect = (RectTransform)transform;
        origin = rect.anchoredPosition;
    }

    void Update()
    {
        float offset = Mathf.Sin(Time.time * Mathf.PI * 2f / period) * amplitude;
        rect.anchoredPosition = origin + Vector2.up * offset;
    }
}
