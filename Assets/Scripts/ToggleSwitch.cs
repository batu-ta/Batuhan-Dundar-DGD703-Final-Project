using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Toggle))]
public class ToggleSwitch : MonoBehaviour
{
    [SerializeField] Image track;
    [SerializeField] Image knobImage;
    [SerializeField] RectTransform knob;
    [SerializeField] Color onTrack = new Color(0.192f, 0.357f, 0.267f);
    [SerializeField] Color offTrack = new Color(0.8f, 0.835f, 0.714f);
    [SerializeField] Color onKnob = new Color(0.851f, 0.933f, 0.616f);
    [SerializeField] Color offKnob = Color.white;
    [SerializeField] float knobOffset = 34f;
    [SerializeField] float duration = 0.2f;

    Toggle toggle;

    void Awake()
    {
        toggle = GetComponent<Toggle>();
        toggle.onValueChanged.AddListener(Animate);
        Snap();
    }

    public void Snap()
    {
        KillTweens();
        bool on = toggle.isOn;
        track.color = on ? onTrack : offTrack;
        knobImage.color = on ? onKnob : offKnob;
        knob.anchoredPosition = new Vector2(on ? knobOffset : -knobOffset, knob.anchoredPosition.y);
    }

    void Animate(bool on)
    {
        KillTweens();
        track.DOColor(on ? onTrack : offTrack, duration).SetUpdate(true);
        knobImage.DOColor(on ? onKnob : offKnob, duration).SetUpdate(true);
        knob.DOAnchorPosX(on ? knobOffset : -knobOffset, duration).SetEase(Ease.OutBack).SetUpdate(true);
    }

    void KillTweens()
    {
        track.DOKill();
        knobImage.DOKill();
        knob.DOKill();
    }

    void OnDestroy()
    {
        KillTweens();
    }
}
