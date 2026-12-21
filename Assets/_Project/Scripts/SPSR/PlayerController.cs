using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    public float walkSpeed = 4f;
    public float crouchSpeed = 2f;
    public float sprintSpeed = 7f;
    public float turnSpeed = 120f;

    public AudioSource footstepSource;
    public AudioClip footstepClip;
    public float stepInterval = 0.45f;

    public bool IsCrouching { get; private set; }
    public bool IsSprinting { get; private set; }
    public bool IsHidden { get; set; }

    private CharacterController controller;
    private float stepTimer;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        if (IsHidden) return;

        IsCrouching = Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.C);
        IsSprinting = !IsCrouching && (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift));

        float speed = IsCrouching ? crouchSpeed : (IsSprinting ? sprintSpeed : walkSpeed);

        float moveZ = Input.GetAxisRaw("Vertical");
        float moveX = Input.GetAxisRaw("Horizontal");

        float turn = 0f;
        if (Input.GetKey(KeyCode.Q) || Input.GetKey(KeyCode.LeftArrow)) turn -= 1f;
        if (Input.GetKey(KeyCode.E) || Input.GetKey(KeyCode.RightArrow)) turn += 1f;

        transform.Rotate(Vector3.up * turn * turnSpeed * Time.deltaTime);

        Vector3 move = (transform.forward * moveZ + transform.right * moveX).normalized * speed;
        move.y = -9.81f;
        controller.Move(move * Time.deltaTime);

        if (move.sqrMagnitude > 0.01f && (Mathf.Abs(moveZ) > 0.1f || Mathf.Abs(moveX) > 0.1f))
        {
            stepTimer -= Time.deltaTime * (IsSprinting ? 1.5f : (IsCrouching ? 0.65f : 1f));
            if (stepTimer <= 0f && footstepSource != null && footstepClip != null)
            {
                footstepSource.pitch = IsSprinting ? 1.2f : (IsCrouching ? 0.8f : 1f);
                footstepSource.PlayOneShot(footstepClip);
                stepTimer = stepInterval;
            }
        }
    }

    public float GetNoiseRadius()
    {
        if (IsHidden) return 0f;
        if (IsCrouching) return 2.5f;
        if (IsSprinting) return 14f;
        return 7f;
    }
}