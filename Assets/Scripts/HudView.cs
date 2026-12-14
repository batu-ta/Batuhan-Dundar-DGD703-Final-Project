using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HudView : MonoBehaviour
{
    [SerializeField] TMP_Text movesValue;
    [SerializeField] RectTransform movesFill;
    [SerializeField] Image movesFillImage;
    [SerializeField] TMP_Text timeValue;
    [SerializeField] Color normalText = new Color(0.98f, 0.957f, 0.847f);
    [SerializeField] Color normalFill = new Color(0.851f, 0.933f, 0.616f);
    [SerializeField] Color warningColor = new Color(0.949f, 0.808f, 0.447f);
    [SerializeField] int warningMoves = 2;

    int shownSecond = -1;
    float targetTime;

    public static string FormatTime(float seconds)
    {
        int whole = (int)seconds;
        return (whole / 60) + ":" + (whole % 60).ToString("00");
    }

    public void Begin(LevelData level)
    {
        targetTime = level.TargetTime;
        shownSecond = -1;
        SetTime(0f);
        SetMoves(level.MoveLimit, level.MoveLimit, false);
    }

    public void SetTime(float elapsed)
    {
        int whole = (int)elapsed;

        if (whole == shownSecond)
        {
            return;
        }

        shownSecond = whole;
        timeValue.text = FormatTime(elapsed) + " / " + FormatTime(targetTime);
    }

    public void SetMoves(int left, int limit, bool animate)
    {
        movesValue.text = left + "/" + limit;

        float ratio = limit > 0 ? Mathf.Clamp01((float)left / limit) : 0f;
        bool warning = left <= warningMoves;
        Color textColor = warning ? warningColor : normalText;
        Color fillColor = warning ? warningColor : normalFill;

        KillTweens();
        movesValue.transform.localScale = Vector3.one;

        if (!animate)
        {
            movesFill.anchorMax = new Vector2(ratio, 1f);
            movesFillImage.enabled = ratio > 0f;
            movesFillImage.color = fillColor;
            movesValue.color = textColor;
            return;
        }

        movesFillImage.enabled = true;
        movesFill.DOAnchorMax(new Vector2(ratio, 1f), 0.25f).SetEase(Ease.OutCubic).OnComplete(() => movesFillImage.enabled = ratio > 0f);
        movesFillImage.DOColor(fillColor, 0.2f);
        movesValue.DOColor(textColor, 0.2f);
        movesValue.transform.DOPunchScale(Vector3.one * 0.3f, 0.3f, 6);
    }

    void KillTweens()
    {
        movesFill.DOKill();
        movesFillImage.DOKill();
        movesValue.DOKill();
        movesValue.transform.DOKill();
    }

    void OnDestroy()
    {
        KillTweens();
    }
}
