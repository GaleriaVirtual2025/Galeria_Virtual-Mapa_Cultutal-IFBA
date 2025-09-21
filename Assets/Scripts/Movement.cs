using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Movement : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed;

    public float groundDrag;

    public float jumpForce;
    public float jumpCooldown;
    public float airMultiplier;
    bool readyToJump;

    public float jumpGravity = 6f;

    [Header("KeyBinds")]
    public KeyCode jumpKey = KeyCode.Space;

    [Header("Ground")]
    public float playerHeight;
    public LayerMask ground;
    public GameObject frontGrounded;
    public GameObject backGrounded;
    bool grounded;
    [SerializeField] private PhysicMaterial normalMaterial;
    [SerializeField] private PhysicMaterial frictionMaterial;

    public Transform orientation;

    private float horizontalInput, verticalInput;
    Vector3 moveDirection;
    Rigidbody rb;
    Collider playerCollider;
    RaycastHit slopeHit;
    bool onSlope;
    bool walkableSlope;
    bool rayCast;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        playerCollider = GetComponentInChildren<Collider>();
        playerCollider.material = normalMaterial;
        rb.freezeRotation = true;
        readyToJump = true;
    }

    void Update()
    {
        // Check if the player is grounded or on a slope 
        //grounded = Physics.Raycast(transform.position, Vector3.down, out slopeHit, playerHeight * 0.5f + 0.2f, ground) ||
        //Physics.Raycast(frontGrounded.transform.position, Vector3.down, out slopeHit, 0.4f, ground) ||
        //Physics.Raycast(backGrounded.transform.position, Vector3.down, out slopeHit, 0.4f, ground);

        //Check Slopes
        Physics.Raycast(transform.position, Vector3.down, out slopeHit, 4, ground);

        // Change Variable names this just checks id its a slope
        onSlope = grounded && Vector3.Angle(Vector3.up, slopeHit.normal) > 0.1f;

        if(onSlope && Vector3.Angle(Vector3.up, slopeHit.normal) < 75f && (horizontalInput == 0 && verticalInput ==0 ))
        {
            playerCollider.material = frictionMaterial;
        }
        else
        {
            playerCollider.material = normalMaterial;
        }

        MyInput();
        SpeedControl();
        
        // Decided not to use It
        //SurfaceAlignment();

        // Adjust drag based on grounded state
        rb.drag = grounded ? groundDrag : 0f;
    }

    private void FixedUpdate()
    {
        MovePlayer();
    }

    private void MyInput()
    {
        horizontalInput = Input.GetAxisRaw("Horizontal");
        verticalInput = Input.GetAxisRaw("Vertical");

        // if (Input.GetKey(jumpKey) && readyToJump && grounded)
        // {
        //     readyToJump = false;
        //     Jump();
        //     Invoke(nameof(ResetJump), jumpCooldown);
        // }
    }

    private void MovePlayer()
    {
        moveDirection = orientation.forward * verticalInput + orientation.right * horizontalInput;

        if (grounded && !onSlope)
        {
            rb.AddForce(moveDirection.normalized * moveSpeed * 10f, ForceMode.Force);
        }
        else if (grounded && onSlope)
        {
            Vector3 slopeDirection = Vector3.ProjectOnPlane(moveDirection, slopeHit.normal);
            rb.AddForce(slopeDirection.normalized * moveSpeed * 10f, ForceMode.Force);
        }
        else if (!grounded)
        {
            rb.AddForce(moveDirection.normalized * moveSpeed * 10f * airMultiplier, ForceMode.Force);
            ApplyGravity();
        }
    }

    private void SpeedControl()
    {
        Vector3 flatVelocity = new Vector3(rb.velocity.x, 0f, rb.velocity.z);

        if (flatVelocity.magnitude > moveSpeed)
        {
            Vector3 limitedVelocity = flatVelocity.normalized * moveSpeed;
            rb.velocity = new Vector3(limitedVelocity.x, rb.velocity.y, limitedVelocity.z);
        }
    }

    private void ApplyGravity()
    {
        rb.AddForce(Vector3.down * jumpGravity, ForceMode.Force);
    }

    private void Jump()
    {
        rb.velocity = new Vector3(rb.velocity.x, 0f, rb.velocity.z);
        rb.AddForce(transform.up * jumpForce, ForceMode.Impulse);
    }

    private void ResetJump()
    {
        readyToJump = true;
    }

    private void SurfaceAlignment()
    {
        if (grounded && onSlope)
        {
            Quaternion targetRotation = Quaternion.FromToRotation(transform.up, slopeHit.normal) * transform.rotation;
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * 10f);
        }
    }

    private void OnCollisionStay(Collision collision)
    {
        if (collision.gameObject.layer == 6)
        {
            grounded = true;
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.layer == 6)
        {
            grounded = false;
        }
    }
}
