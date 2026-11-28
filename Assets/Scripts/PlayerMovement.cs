using UnityEngine;
using System.Collections;
using UnityEngine.InputSystem;
public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpForce = 5f;

    public Transform groundCheck;
    public float groundDistance = 0.4f;
    public LayerMask groundMask;

    public AudioClip footStepSFX;

    private Rigidbody rb;
    public Vector2 moveInput;
    private bool isGrounded;
    public bool isOnLadder = false;
    private  PlayerInput playerInput;

    private float ladderCooldown = 0f;

    private float jumpCooldown = 0f;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        playerInput = new PlayerInput();

        rb.freezeRotation = true;

        StartCoroutine(PlayFootStep());

        rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationY | RigidbodyConstraints.FreezeRotationZ;
    }


    void Update()
    {
        CheckGround();

        if(ladderCooldown > 0f)
        {
            ladderCooldown -= Time.deltaTime;
        }

        if(jumpCooldown > 0f) jumpCooldown -= Time.deltaTime;
    }

    private void FixedUpdate()
    {
        if ((isGrounded || isOnLadder) && rb.linearVelocity.y > 0f && jumpCooldown <= 0f)
        {
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
        }
        MovePlayer();
    }

    void OnJump()
    {
        if (jumpCooldown > 0f) return;
        if (isGrounded || isOnLadder)
        {
            jumpCooldown = 0.2f;

            if(isOnLadder) isOnLadder = false;
            
            transform.position += new Vector3(0f, 0.1f, 0f);

            rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
            rb.AddForce(new Vector3(0,jumpForce,0), ForceMode.Impulse);
        }
    }

    void CheckGround()
    {
        isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask);
    }

    void OnMovement(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    void MovePlayer()
    {
        Vector3 direction = transform.right * moveInput.x + transform.forward * moveInput.y;
        direction.Normalize();

        if (direction.magnitude > 0.1f)
        {
            Vector3 targetVelocity = direction * moveSpeed;

            Vector3 currentVelocity = new Vector3(rb.linearVelocity.x, 0, rb.linearVelocity.z);

            Vector3 velocityDifference = targetVelocity - currentVelocity;

            velocityDifference = Vector3.ClampMagnitude(velocityDifference, 50f);

            rb.AddForce(velocityDifference, ForceMode.VelocityChange);
        }
        else
        {
            Vector3 currentVelocity = new Vector3(rb.linearVelocity.x, 0, rb.linearVelocity.z);
            Vector3 newVelocity = Vector3.MoveTowards(currentVelocity, Vector3.zero, 10f * Time.fixedDeltaTime);

            rb.linearVelocity = new Vector3(newVelocity.x, rb.linearVelocity.y, newVelocity.z);
        }
    }

    IEnumerator PlayFootStep()
    {
        while (true)
        {
            if(rb.linearVelocity.magnitude > 0.1f && isGrounded)
            {
                AudioManager.Instance.PlaySFX(footStepSFX);
            }
            yield return new WaitForSeconds(0.5f);
        }
    }
}
