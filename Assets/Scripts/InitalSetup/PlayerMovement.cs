using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public Rigidbody2D rb;
    public float moveSpeed = 5f;
    public SpriteRenderer spriteRenderer;
    public Animator animator;

    public bool canMove = true;

    public AudioClip walkingSound;
    [Range(0f, 1f)] public float walkingVolume = 0.8f;
    private AudioSource footsteps;

    private Vector2 movementInput;

    void Start()
    {
        footsteps = gameObject.AddComponent<AudioSource>();
        footsteps.clip = walkingSound;
        footsteps.volume = walkingVolume;
        footsteps.loop = true;
        footsteps.Play();
    }

    void Update()
    {
        rb.linearVelocity = canMove ? movementInput.normalized * moveSpeed : Vector2.zero;
        bool walking = rb.linearVelocity.sqrMagnitude > 0.01f;

        if (animator == null) animator = GetComponent<Animator>();
        if (animator != null) animator.SetBool("isWalking", walking);

        footsteps.mute = !walking || Time.timeScale == 0;   // no footsteps while paused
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
