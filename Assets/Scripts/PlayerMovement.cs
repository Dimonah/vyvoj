using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    public float walkSpeed = 6f;
    public float sprintMultiplier = 1.6f;
    public float gravity = -20f;
    public float jumpHeight = 2.2f;
    public int maxJumps = 2; // 1 = single jump, 2 = double jump

    [Header("Camera")]
    public Transform cameraTransform;
    public float turnSmoothTime = 0.08f;

    [Header("Respawn")]
    public float fallThresholdY = -20f;

    CharacterController controller;
    Vector3 velocity;
    int jumpsLeft;
    float turnSmoothVelocity;
    Vector3 respawnPoint;

    GameManager gm;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        jumpsLeft = maxJumps;
        respawnPoint = transform.position;
        gm = FindObjectOfType<GameManager>();
        if (gm != null) respawnPoint = gm.GetCurrentCheckpoint();
        if (cameraTransform == null && Camera.main != null) cameraTransform = Camera.main.transform;
    }

    void Update()
    {
        HandleMovement();
        HandleFallRespawn();
    }

    void HandleMovement()
    {
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");
        Vector3 dir = new Vector3(horizontal, 0, vertical).normalized;

        bool isSprinting = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
        float speed = walkSpeed * (isSprinting ? sprintMultiplier : 1f);

        if (dir.magnitude >= 0.1f)
        {
            float targetAngle = Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg + cameraTransform.eulerAngles.y;
            float angle = Mathf.SmoothDampAngle(transform.eulerAngles.y, targetAngle, ref turnSmoothVelocity, turnSmoothTime);
            transform.rotation = Quaternion.Euler(0f, angle, 0f);

            Vector3 moveDir = Quaternion.Euler(0f, targetAngle, 0f) * Vector3.forward;
            controller.Move(moveDir.normalized * speed * Time.deltaTime);
        }

        // Ground check using CharacterController.isGrounded
        if (controller.isGrounded)
        {
            velocity.y = -1f; // small downward to keep grounded
            jumpsLeft = maxJumps;
        }
        else
        {
            velocity.y += gravity * Time.deltaTime;
        }

        // Jump input
        if (Input.GetButtonDown("Jump") && jumpsLeft > 0)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
            jumpsLeft--;
        }

        controller.Move(velocity * Time.deltaTime);
    }

    void HandleFallRespawn()
    {
        if (transform.position.y < fallThresholdY)
        {
            Respawn();
        }
    }

    public void Respawn()
    {
        Vector3 cp = respawnPoint;
        controller.enabled = false;
        transform.position = cp + Vector3.up * 1f;
        controller.enabled = true;
        velocity = Vector3.zero;
        jumpsLeft = maxJumps;
        // notify game manager
        if (gm != null) gm.OnPlayerRespawn();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Checkpoint"))
        {
            gm?.SetCheckpoint(other.transform.position);
            respawnPoint = other.transform.position;
        }
        else if (other.CompareTag("LevelGoal"))
        {
            gm?.OnLevelComplete();
        }
    }
}
