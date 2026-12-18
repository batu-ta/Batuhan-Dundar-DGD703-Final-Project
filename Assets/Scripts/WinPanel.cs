using DG.Tweening;
using TMPro;
using UnityEngine;

public class WinPanel : MonoBehaviour
{
    [SerializeField] PopPanel panel;
    [SerializeField] RectTransform[] starFronts;
    [SerializeField] TMP_Text movesValue;
    [SerializeField] TMP_Text timeValue;
    [SerializeField] TMP_Text rewardValue;
    [SerializeField] RectTransform rewardRow;
    [SerializeField] GameObject nextButton;
    [SerializeField] GameObject allCompleteMessage;

    Sequence sequence;
    int shownReward;

    public void Show(int stars, int reward, int moves, int limit, float time, bool lastLevel, TweenCallback rewardCounted)
    {
        KillSequence();

        for (int i = 0; i < starFronts.Length; i++)
        {
            starFronts[i].localScale = Vector3.zero;
        }

        rewardRow.localScale = Vector3.one;
        rewardRow.gameObject.SetActive(reward > 0);
        movesValue.text = moves + " / " + limit;
        timeValue.text = HudView.FormatTime(time);
        nextButton.SetActive(!lastLevel);
        allCompleteMessage.SetActive(lastLevel);
        SetReward(0);

        panel.Open();

        sequence = DOTween.Sequence().SetUpdate(true);
        sequence.AppendInterval(0.45f);

        for (int i = 0; i < stars && i < starFronts.Length; i++)
        {
            sequence.Append(starFronts[i].DOScale(1f, 0.35f).SetEase(Ease.OutBack));
            sequence.AppendInterval(0.08f);
        }

        sequence.Append(DOTween.To(GetReward, SetReward, reward, 0.6f).SetEase(Ease.OutQuad));
        sequence.Append(rewardRow.DOPunchScale(Vector3.one * 0.25f, 0.35f, 6));
        sequence.AppendCallback(rewardCounted);
    }

    public void HideNow()
    {
        KillSequence();
        panel.HideNow();
    }

    int GetReward()
    {
        return shownReward;
    }

    void SetReward(int value)
    {
        shownReward = value;
        rewardValue.text = "+" + value;
    }

    void KillSequence()
    {
        if (sequence != null)
        {
            sequence.Kill();
            sequence = null;
        }

        rewardRow.DOKill();
    }

    void OnDestroy()
    {
        KillSequence();
    }
}
