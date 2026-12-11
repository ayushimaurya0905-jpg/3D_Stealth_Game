using UnityEngine;

/// <summary>
/// Keyboard-first movement (blind players can't aim a mouse reliably).
///   W/S or Up/Down  = forward/back     A/D = strafe
///   Q/E or Left/Right arrows = turn    (mouse X also turns, optional)
///   Left Ctrl or C = crouch (slow + quiet)    Left Shift = sprint (fast + LOUD)
/// Every footstep tells the player their own noise level AND tells the guards.
/// </summary>
[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    public enum Stance { Crouch, Walk, Sprint }

    [Header("Speed (m/s)")]
    public float crouchSpeed = 1.4f;
    public float walkSpeed = 3.0f;
    public float sprintSpeed = 5.5f;

    [Header("Turning")]
    public float keyTurnSpeed = 110f;
    public float mouseSensitivity = 2f;

    [Header("Noise radius guards can hear (metres)")]
    public float crouchNoise = 2f;
    public float walkNoise = 7f;
    public float sprintNoise = 15f;

    [Header("Distance between footsteps (metres)")]
    public float crouchStride = 1.0f;
    public float walkStride = 1.5f;
    public float sprintStride = 2.0f;

    [Header("Audio")]
    public AudioSource footstepSource;          // 2D source on the player
    public AudioClip[] footstepClips;
    public AudioClip wallBumpClip;
    public AudioLowPassFilter hiddenMuffle;     // on the Camera/AudioListener object, disabled by default

    public Stance CurrentStance { get; private set; } = Stance.Walk;
    public bool CanMove { get; set; } = true;
    public bool IsHidden { get; private set; }

    CharacterController cc;
    float verticalVelocity;
    float stepAccumulator;
    float lastBumpTime;

    void Awake() { cc = GetComponent<CharacterController>(); }

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        if (hiddenMuffle) hiddenMuffle.enabled = false;
    }

    void Update()
    {
        if (!CanMove) return;
        Turn();
        Move();
    }

    void Turn()
    {
        float turn = Input.GetAxis("Mouse X") * mouseSensitivity;
        if (Input.GetKey(KeyCode.Q) || Input.GetKey(KeyCode.LeftArrow)) turn -= keyTurnSpeed * Time.deltaTime;
        if (Input.GetKey(KeyCode.E) || Input.GetKey(KeyCode.RightArrow)) turn += keyTurnSpeed * Time.deltaTime;
        transform.Rotate(0f, turn, 0f);
    }

    void Move()
    {
        float forward = 0f, strafe = 0f;
        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow)) forward += 1f;
        if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow)) forward -= 1f;
        if (Input.GetKey(KeyCode.D)) strafe += 1f;
        if (Input.GetKey(KeyCode.A)) strafe -= 1f;

        if (Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.C)) CurrentStance = Stance.Crouch;
        else if (Input.GetKey(KeyCode.LeftShift)) CurrentStance = Stance.Sprint;
        else CurrentStance = Stance.Walk;

        float speed, stride;
        switch (CurrentStance)
        {
            case Stance.Crouch: speed = crouchSpeed; stride = crouchStride; break;
            case Stance.Sprint: speed = sprintSpeed; stride = sprintStride; break;
            default:            speed = walkSpeed;   stride = walkStride;   break;
        }

        Vector3 wish = transform.forward * forward + transform.right * strafe;
        if (wish.sqrMagnitude > 1f) wish.Normalize();
        Vector3 horizontal = wish * speed;

        // simple gravity so we stay on the floor
        if (cc.isGrounded && verticalVelocity < 0f) verticalVelocity = -2f;
        verticalVelocity += Physics.gravity.y * Time.deltaTime;

        cc.Move((horizontal + Vector3.up * verticalVelocity) * Time.deltaTime);

        // footsteps are triggered by DISTANCE walked, so faster = more frequent steps
        if (horizontal.sqrMagnitude > 0.01f && cc.isGrounded)
        {
            stepAccumulator += horizontal.magnitude * Time.deltaTime;
            if (stepAccumulator >= stride) Step();
        }
    }

    void Step()
    {
        stepAccumulator = 0f;
        float noise, volume;
        switch (CurrentStance)
        {
            case Stance.Crouch: noise = crouchNoise; volume = 0.25f; break;
            case Stance.Sprint: noise = sprintNoise; volume = 1.0f;  break;
            default:            noise = walkNoise;   volume = 0.55f; break;
        }

        if (footstepSource != null && footstepClips.Length > 0)
        {
            footstepSource.pitch = Random.Range(0.92f, 1.08f);
            footstepSource.PlayOneShot(footstepClips[Random.Range(0, footstepClips.Length)], volume);
        }
        NoiseSystem.Emit(transform.position, noise);
    }

    // Walls are invisible to a blind player, so we make them audible.
    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (hit.normal.y > 0.5f) return;                  // that's the floor, ignore
        if (Time.time - lastBumpTime < 0.7f) return;      // don't spam
        lastBumpTime = Time.time;
        if (wallBumpClip != null && footstepSource != null) footstepSource.PlayOneShot(wallBumpClip);
        NoiseSystem.Emit(transform.position, 3f);
    }

    public void Teleport(Vector3 position, Quaternion rotation)
    {
        cc.enabled = false;                  // CharacterController must be off to teleport
        transform.SetPositionAndRotation(position, rotation);
        cc.enabled = true;
    }

    public void SetHidden(bool hidden)
    {
        IsHidden = hidden;
        CanMove = !hidden;
        if (hiddenMuffle) hiddenMuffle.enabled = hidden;   // world sounds go "muffled" while hiding
    }
}
