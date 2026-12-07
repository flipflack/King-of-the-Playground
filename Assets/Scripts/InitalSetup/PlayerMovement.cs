using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public Rigidbody2D rb;
    public float moveSpeed = 5f;
    public SpriteRenderer spriteRenderer;
    public Animator animator;

    public bool canMove = true;   // turned off while the map is open

    private Vector2 movementInput;

    // Update is called once per frame
    void Update()
    {
        rb.linearVelocity = canMove ? movementInput.normalized * moveSpeed : Vector2.zero;

        if (animator == null) animator = GetComponent<Animator>();
        if (animator != null) animator.SetBool("isWalking", rb.linearVelocity.sqrMagnitude > 0.01f);
    }
    public void Move(InputAction.CallbackContext context)
    {
        movementInput = context.ReadValue<Vector2>();
        if (!canMove) return;

        if (movementInput.x <0)
        {
            spriteRenderer.flipX = true;
        }
        if (movementInput.x > 0)
        {
            spriteRenderer.flipX = false;
        }
    }
}
