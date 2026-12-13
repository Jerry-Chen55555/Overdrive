using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 10f;
    public float jumpPower = 10f;
    public float recoilForce = 10f;
    public int recoilThreshold = 5;

    public InputActionReference moveAction;
    public InputActionReference jumpAction;
    public Transform groundCheck;
    public LayerMask groundLayer;
    private Vector2 groundCheckSize = new Vector2(0.5f, 0.1f);
    private Rigidbody2D rb;
    private Vector2 moveInput;
    private bool jumpRequested;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        moveAction.action.Enable();
        jumpAction.action.Enable();
    }

    // Update is called once per frame
    void Update()
    {
        moveInput = moveAction.action.ReadValue<Vector2>();

        jumpRequested = jumpAction.action.IsPressed();
    }

    void FixedUpdate()
    {
        if (Mathf.Abs(moveInput.x) > 0.01f)
        {
            if (Mathf.Abs(moveInput.x) <= moveSpeed || Mathf.Sign(moveInput.x) != Math.Sign(rb.linearVelocityX))
            rb.linearVelocity = new Vector2(moveInput.x * moveSpeed, rb.linearVelocityY);
        }

        if (jumpRequested)
        {
            if (Physics2D.OverlapBox(
                groundCheck.position,
                groundCheckSize,
                0f,
                groundLayer))
            {
                rb.linearVelocity = new Vector2(rb.linearVelocityX, jumpPower);
                jumpRequested = false;
            }
        }
    }
}
