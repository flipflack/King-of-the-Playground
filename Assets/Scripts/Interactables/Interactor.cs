using UnityEngine;
using UnityEngine.InputSystem;

public interface IInteractable
{
    void Interact();
    void OnTouchingPlayer();
    void OnNotTouchingPlayer();

}

public class Interactor : MonoBehaviour
{

    [SerializeField] private GameObject interactPrompt;
    private IInteractable currentInteractable;
    private PlayerMovement player;

    // Update is called once per frame
    void Start()
    {
        player = GetComponentInParent<PlayerMovement>();
        if (interactPrompt != null)
            interactPrompt.SetActive(false);
    }
    void Update()
    {

        // no talking while the map is open (the map turns off canMove)
        if (player != null && !player.canMove) return;

        if(Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame && currentInteractable != null)
        {
            currentInteractable.Interact();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        IInteractable interactable = collision.GetComponent<IInteractable>();

        if(interactable != null)
        {
            currentInteractable = interactable;

            if (interactPrompt != null)
                interactPrompt.SetActive(true);

            currentInteractable.OnTouchingPlayer();

        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        IInteractable interactable = collision.GetComponent<IInteractable>();

        if (interactable != null && interactable == currentInteractable)
        {
            if (interactPrompt != null)
                interactPrompt.SetActive(false);

            currentInteractable.OnNotTouchingPlayer();
            currentInteractable = null;
        }
    }
}
