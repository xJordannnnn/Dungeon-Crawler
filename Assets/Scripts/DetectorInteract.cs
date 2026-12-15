using UnityEngine;
using UnityEngine.InputSystem;

public class DetectorInteract : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private Interactable interactableInRange = null;
    public GameObject InteractionIcon;

    private void Start()
    {
        InteractionIcon.SetActive(false);
    }

    public void OnInteract(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            interactableInRange?.Interact();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.TryGetComponent(out Interactable interactable) && interactable.CanInteract())
        {
            interactableInRange = interactable;
            InteractionIcon.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out Interactable interactable) && interactable == interactableInRange)
        {
            interactableInRange = null;
            InteractionIcon.SetActive(false);
        }
    }
}
