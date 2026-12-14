using DG.Tweening;
using TMPro;
using UnityEngine;

public class CoinCounter : MonoBehaviour
{
    [SerializeField] TMP_Text amount;
    [SerializeField] float countDuration = 0.6f;

    int shown;

    void OnEnable()
    {
        Show(Progress.Coins);
    }

    public void Show(int value)
    {
        KillTweens();
        transform.localScale = Vector3.one;
        SetShown(value);
    }

    public void CountTo(int from, int to)
    {
        KillTweens();
        transform.localScale = Vector3.one;
        SetShown(from);

        Sequence sequence = DOTween.Sequence().SetTarget(this).SetUpdate(true);
        sequence.Append(DOTween.To(GetShown, SetShown, to, countDuration).SetEase(Ease.OutQuad));
        sequence.Append(transform.DOPunchScale(Vector3.one * 0.2f, 0.35f, 6));
    }

    int GetShown()
    {
        return shown;
    }

    void SetShown(int value)
    {
        shown = value;
        amount.text = value.ToString();
    }

    void KillTweens()
    {
        DOTween.Kill(this);
    }

    void OnDestroy()
    {
        KillTweens();
    }
}
