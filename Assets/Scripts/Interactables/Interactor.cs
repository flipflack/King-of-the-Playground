using UnityEngine;
using UnityEngine.InputSystem;

public interface IInteractable
{
    void Interact();
    void OnTouchingPlayer();
    void OnNotTouchingPlayer();
}

// On Lola: shows the E bubble while she touches someone, and talks to them when E is pressed.
public class Interactor : MonoBehaviour
{
    [SerializeField] private GameObject interactPrompt;
    private IInteractable currentInteractable;
    private PlayerMovement player;

    private void Start()
    {
        player = GetComponentInParent<PlayerMovement>();
    }

    private void Update()
    {
        // no talking while the map or intro is on (canMove off) or the game is paused
        bool canTalk = (player == null || player.canMove) && Time.timeScale > 0;
        if (interactPrompt != null) interactPrompt.SetActive(canTalk && currentInteractable != null);

        if (canTalk && currentInteractable != null && Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
            currentInteractable.Interact();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        IInteractable interactable = collision.GetComponent<IInteractable>();
        if (interactable == null) return;
        currentInteractable = interactable;
        currentInteractable.OnTouchingPlayer();
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        IInteractable interactable = collision.GetComponent<IInteractable>();
        if (interactable == null || interactable != currentInteractable) return;
        currentInteractable.OnNotTouchingPlayer();
        currentInteractable = null;
    }
}
