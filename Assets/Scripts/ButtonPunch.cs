using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class ButtonPunch : MonoBehaviour
{
    [SerializeField] Vector3 punch = Vector3.one * 0.12f;
    [SerializeField] float duration = 0.3f;
    [SerializeField] int vibrato = 8;

    void Awake()
    {
        GetComponent<Button>().onClick.AddListener(Punch);
    }

    void Punch()
    {
        transform.DOKill(true);
        transform.localScale = Vector3.one;
        transform.DOPunchScale(punch, duration, vibrato).SetUpdate(true);
    }

    void OnDestroy()
    {
        transform.DOKill();
    }
}
