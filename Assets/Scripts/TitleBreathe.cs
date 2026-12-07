using DG.Tweening;
using UnityEngine;

public class TitleBreathe : MonoBehaviour
{
    [SerializeField] float scale = 1.04f;
    [SerializeField] float duration = 1.6f;

    void Start()
    {
        transform.DOScale(scale, duration).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.InOutSine);
    }

    void OnDestroy()
    {
        transform.DOKill();
    }
}
