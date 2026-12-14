using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SplashScreen : MonoBehaviour
{
    [SerializeField] RectTransform logo;
    [SerializeField] CanvasGroup logoGroup;
    [SerializeField] RectTransform marble;
    [SerializeField] CanvasGroup marbleGroup;
    [SerializeField] RectTransform bar;
    [SerializeField] Image barFill;
    [SerializeField] CanvasGroup fader;
    [SerializeField] float marbleDropHeight = 620f;
    [SerializeField] float fillDuration = 2.5f;
    [SerializeField] string nextScene = "MainMenu";

    Sequence sequence;

    void Start()
    {
        logo.localScale = Vector3.one * 0.6f;
        logoGroup.alpha = 0f;
        marbleGroup.alpha = 0f;
        marble.anchoredPosition = new Vector2(0f, marbleDropHeight);
        barFill.fillAmount = 0f;
        fader.alpha = 0f;

        sequence = DOTween.Sequence();
        sequence.Append(logo.DOScale(1f, 0.6f).SetEase(Ease.OutBack));
        sequence.Join(logoGroup.DOFade(1f, 0.6f));
        sequence.Insert(0.4f, marbleGroup.DOFade(1f, 0.15f));
        sequence.Insert(0.4f, marble.DOAnchorPosY(0f, 0.9f).SetEase(Ease.OutBounce));
        sequence.Append(barFill.DOFillAmount(1f, fillDuration).SetEase(Ease.InOutSine));
        sequence.Append(bar.DOPunchScale(new Vector3(0.06f, 0.5f, 0f), 0.4f, 6));
        sequence.Join(logo.DOPunchScale(Vector3.one * 0.08f, 0.4f, 6));
        sequence.Append(fader.DOFade(1f, 0.4f));
        sequence.OnComplete(LoadNext);
    }

    void LoadNext()
    {
        SceneManager.LoadScene(nextScene);
    }

    void OnDestroy()
    {
        sequence.Kill();
    }
}
