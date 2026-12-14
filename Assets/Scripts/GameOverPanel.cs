using DG.Tweening;
using UnityEngine;

public class GameOverPanel : MonoBehaviour
{
    [SerializeField] PopPanel panel;
    [SerializeField] RectTransform window;
    [SerializeField] GameObject outOfMovesTitle;
    [SerializeField] GameObject spikeTitle;

    public void Show(bool hitSpike)
    {
        outOfMovesTitle.SetActive(!hitSpike);
        spikeTitle.SetActive(hitSpike);

        panel.Open();
        window.DOShakeAnchorPos(0.45f, new Vector2(26f, 0f), 24, 90f, false, true).SetDelay(0.2f).SetUpdate(true);
    }

    public void HideNow()
    {
        window.DOKill();
        panel.HideNow();
    }

    void OnDestroy()
    {
        window.DOKill();
    }
}
