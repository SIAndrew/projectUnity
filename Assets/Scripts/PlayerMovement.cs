using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpForce = 5f;
    public Transform groundCheck;
    public float groundDistance = 0.32f;
    public LayerMask groundMask;
    public AudioClip footStepSFX;

    private Rigidbody rb;
    private Vector2 moveInput;
    private float nextStep;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
    }

    bool IsGrounded()
    {
        Vector3 origin = groundCheck.position + Vector3.up * (groundDistance + 0.1f);
        return Physics.SphereCast(origin, groundDistance, Vector3.down, out RaycastHit hit,
            0.18f, groundMask, QueryTriggerInteraction.Ignore) && hit.normal.y > 0.6f;
    }

    void OnJump()
    {
        if (Time.timeScale == 0 || rb.linearVelocity.y > 0.1f || !IsGrounded()) return;
        rb.linearVelocity = new Vector3(rb.linearVelocity.x, jumpForce, rb.linearVelocity.z);
    }

    void OnMovement(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    void FixedUpdate()
    {
        Vector3 direction = transform.right * moveInput.x + transform.forward * moveInput.y;
        Vector3 velocity = rb.linearVelocity;
        Vector3 horizontal = direction.normalized * moveSpeed;
        if (direction.sqrMagnitude < 0.01f)
        {
            horizontal = Vector3.MoveTowards(new Vector3(velocity.x, 0, velocity.z),
                Vector3.zero, 10f * Time.fixedDeltaTime);
        }
        else if (Time.time >= nextStep && IsGrounded())
        {
            AudioManager.Instance.PlaySFX(footStepSFX);
            nextStep = Time.time + 0.5f;
        }
        rb.linearVelocity = new Vector3(horizontal.x, velocity.y, horizontal.z);
    }
}
