
using UnityEngine;
using UnityEngine.EventSystems;

public class MobileMovementButton : MonoBehaviour,
    IPointerDownHandler,
    IPointerUpHandler,
    IPointerExitHandler
{
    [Header("References")]
    [SerializeField] private PlayerController2D player;

    [Header("Direction")]
    [SerializeField] private float direction = 1f;

    public void OnPointerDown(PointerEventData eventData)
    {
        if (player != null)
            player.SetHorizontalInput(direction);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        StopMovement();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        StopMovement();
    }

    private void OnDisable()
    {
        StopMovement();
    }

    private void StopMovement()
    {
        if (player != null)
            player.StopHorizontalMovement();
    }
}
