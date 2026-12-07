using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ButtonPress : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    [SerializeField] RectTransform face;
    [SerializeField] CanvasGroup group;
    [SerializeField] float depth = 8f;
    [SerializeField] float disabledAlpha = 0.4f;

    Button button;
    Vector2 restPosition;
    bool pressed;

    void Awake()
    {
        button = GetComponent<Button>();
        restPosition = face.anchoredPosition;
    }

    void OnDisable()
    {
        Release();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (!button.interactable)
        {
            return;
        }

        pressed = true;
        face.anchoredPosition = restPosition + Vector2.down * depth;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        Release();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        Release();
    }

    public void SetInteractable(bool value)
    {
        button.interactable = value;
        group.alpha = value ? 1f : disabledAlpha;
        Release();
    }

    void Release()
    {
        if (!pressed)
        {
            return;
        }

        pressed = false;
        face.anchoredPosition = restPosition;
    }
}
