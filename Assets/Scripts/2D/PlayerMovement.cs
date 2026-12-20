using Game.Scripts.PlayerControl;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Shooter), typeof(AnimatorController))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement vars")]
    [SerializeField] private float jumpForce;
    [SerializeField] private bool isGrounded = false;
    
    [Header("Settings")]
    [SerializeField] private float speed;
    [SerializeField] private Transform groundColliderTransform;
    [SerializeField] private AnimationCurve curve;
    [SerializeField] private float jumpOffset;
    [SerializeField] private LayerMask groundMask;

    private Rigidbody2D rb;
    private AnimatorController animatorController;
    private bool isAttacking;

    public bool IsGrounded => isGrounded;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animatorController = GetComponent<AnimatorController>();
    }

    private void FixedUpdate()
    {
        Vector3 overlapCirclePosition = groundColliderTransform.position;
        isGrounded = Physics2D.OverlapCircle(overlapCirclePosition, jumpOffset, groundMask);
        
        animatorController.UpdateAirState(isGrounded, rb.velocity.y);
    }

    public void Move(float direction, bool isJumpButtonPressed)
    {
        if (isAttacking)
        {
            rb.velocity = new Vector2(0f, rb.velocity.y);
            animatorController.Move(0f);
            return;
        }

        if (isJumpButtonPressed && isGrounded)
        {
            Jump();
        }

        if (Mathf.Abs(direction) > 0.01f)
        {
            HorizontalMovement(direction);
        }
        else
        {
            rb.velocity = new Vector2(0f, rb.velocity.y);
        }

        animatorController.Move(direction);
    }

    private void Jump()
    {
        rb.velocity = new Vector2(rb.velocity.x, jumpForce);
        animatorController.Jump();
    }

    public void HorizontalMovement(float direction)
    {
        rb.velocity = new Vector2(curve.Evaluate(direction), rb.velocity.y);
    }

    public void SetAttackState(bool attacking)
    {
        isAttacking = attacking;
        if (isAttacking)
        {
            rb.velocity = new Vector2(0f, rb.velocity.y);
            animatorController.Move(0f);
        }
    }
}
