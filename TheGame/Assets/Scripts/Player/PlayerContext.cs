using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerContext : MonoBehaviour
{
    [Header("References")]
    public Rigidbody rb;
    public PlayerStateMachine stateMachine;

    [Header("Movement Settings")]
    public float walkSpeed = 6f;
    public float sprintSpeed = 10f;
    public float crouchSpeed = 3f;
    public float slideSpeed = 14f;
    public float jumpForce = 7f;
    public float airMultiplier = 0.4f;
    public float groundDrag = 4f;

    [Header("Crouch Settings")]
    public float crouchHeight = 0.5f;
    private float originalHeight;

    [Header("Ground Check")]
    public float groundCheckDistance = 1.1f;
    public LayerMask groundMask;
    public bool IsGrounded { get; private set; }

    // INPUTS
    public Vector2 MoveInput { get; private set; }
    public Vector2 LookInput { get; private set; }
    public bool SprintHeld { get; private set; }
    public bool CrouchHeld { get; private set; }
    public bool JumpPressed { get; private set; }

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;

        stateMachine = new PlayerStateMachine(this);

        originalHeight = transform.localScale.y;
    }

    private void Start()
    {
        stateMachine.ChangeState(new PlayerIdleState(this));
    }

    private void Update()
    {
        CheckGround();
        ApplyDrag();

        stateMachine.UpdateState();

        // JumpPressed only lasts one frame
        JumpPressed = false;
    }

    // ---------------------------------
    // Input System (UnityEvents)
    // ---------------------------------

    public void OnMove(InputValue value)
    {
        MoveInput = value.Get<Vector2>();
    }

    public void OnLook(InputValue value)
    {
        LookInput = value.Get<Vector2>();
    }

    public void OnSprint(InputValue value)
    {
        SprintHeld = value.isPressed;
    }

    public void OnCrouch(InputValue value)
    {
        CrouchHeld = value.isPressed;
    }

    public void OnJump(InputValue value)
    {
        Debug.Log("I recieved jump command");
        JumpPressed = value.isPressed;
    }

    // ---------------------------------
    // MOVEMENT HELPERS
    // ---------------------------------

    public void Move(float speed)
    {
        Vector3 dir = transform.forward * MoveInput.y + transform.right * MoveInput.x;

        if (!IsGrounded)
            speed *= airMultiplier;

        rb.AddForce(dir.normalized * speed, ForceMode.Acceleration);
    }

    public void Jump()
    {
        //rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0, rb.linearVelocity.z);
        Debug.Log("I am jumping");
        rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
    }

    public void StartCrouch()
    {
        transform.localScale = new Vector3(1, crouchHeight, 1);
    }

    public void StopCrouch()
    {
        transform.localScale = new Vector3(1, originalHeight, 1);
    }

    public bool ShouldSlide()
    {
        return SprintHeld &&
               MoveInput.y > 0.5f &&
               rb.linearVelocity.magnitude > walkSpeed + 1f;
    }

    public void CheckGround()
    {
        
        IsGrounded = Physics.Raycast(transform.position, Vector3.down,
            groundCheckDistance, groundMask);
        //Debug.Log(IsGrounded);
    }

    public void ApplyDrag()
    {
        rb.linearDamping = IsGrounded ? groundDrag : 0f;
    }
}
