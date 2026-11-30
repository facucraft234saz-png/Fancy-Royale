
using UnityEngine;
using UnityEngine.EventSystems;

public class MobileMovementButton : MonoBehaviour,
    IPointerDownHandler,
    IPointerUpHandler,
    IPointerExitHandler
{
    [Header("REFERENCIAS")]
    [SerializeField] private PlayerController2D player;
    [SerializeField] private PauseManager pauseManager;

    [Header("DIRECCIÓN")]
    [SerializeField] private float direction = 1f;

    public void OnPointerDown(PointerEventData eventData)
    {
        if (player == null)
            return;

        if (pauseManager != null && pauseManager.IsPaused)
            return;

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
