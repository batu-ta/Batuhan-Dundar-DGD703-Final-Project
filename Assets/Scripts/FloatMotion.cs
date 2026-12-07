using DG.Tweening;
using UnityEngine;

public class FloatMotion : MonoBehaviour
{
    [SerializeField] float amplitude = 22f;
    [SerializeField] float period = 5.5f;

    RectTransform rect;

    void Awake()
    {
        rect = (RectTransform)transform;
    }

    void Start()
    {
        float y = rect.anchoredPosition.y;
        rect.anchoredPosition = new Vector2(rect.anchoredPosition.x, y - amplitude);
        rect.DOAnchorPosY(y + amplitude, period / 2f).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.InOutSine);
    }

    void OnDestroy()
    {
        rect.DOKill();
    }
}
