using DG.Tweening;
using UnityEngine;

public class PopPanel : MonoBehaviour
{
    [SerializeField] CanvasGroup dim;
    [SerializeField] RectTransform window;
    [SerializeField] CanvasGroup windowGroup;

    public bool IsOpen { get { return gameObject.activeSelf; } }

    public void Open()
    {
        KillTweens();
        gameObject.SetActive(true);

        dim.alpha = 0f;
        dim.blocksRaycasts = true;
        windowGroup.alpha = 0f;
        windowGroup.blocksRaycasts = true;
        window.localScale = Vector3.one * 0.85f;

        dim.DOFade(1f, 0.25f).SetUpdate(true);
        windowGroup.DOFade(1f, 0.3f).SetUpdate(true);
        window.DOScale(1f, 0.3f).SetEase(Ease.OutBack).SetUpdate(true);
    }

    public void Close(TweenCallback onClosed = null)
    {
        if (!gameObject.activeSelf)
        {
            if (onClosed != null)
            {
                onClosed();
            }

            return;
        }

        KillTweens();
        dim.blocksRaycasts = false;
        windowGroup.blocksRaycasts = false;

        dim.DOFade(0f, 0.15f).SetUpdate(true);
        windowGroup.DOFade(0f, 0.15f).SetUpdate(true);
        window.DOScale(0.9f, 0.15f).SetEase(Ease.InQuad).SetUpdate(true).OnComplete(() =>
        {
            gameObject.SetActive(false);

            if (onClosed != null)
            {
                onClosed();
            }
        });
    }

    public void HideNow()
    {
        KillTweens();
        gameObject.SetActive(false);
    }

    void KillTweens()
    {
        dim.DOKill();
        windowGroup.DOKill();
        window.DOKill();
    }

    void OnDestroy()
    {
        KillTweens();
    }
}
