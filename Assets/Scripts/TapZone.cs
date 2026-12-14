using UnityEngine;
using UnityEngine.EventSystems;

public class TapZone : MonoBehaviour, IPointerDownHandler
{
    [SerializeField] GameController controller;

    public void OnPointerDown(PointerEventData eventData)
    {
        if (eventData.position.x < Screen.width * 0.5f)
        {
            controller.TurnLeft();
        }
        else
        {
            controller.TurnRight();
        }
    }
}
