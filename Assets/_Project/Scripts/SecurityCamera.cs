using UnityEngine;

/// <summary>
/// A camera that sweeps left-right. Blind-friendly design:
///   * constant electrical hum  -> tells you a camera is nearby and where
///   * servo whirr that gets louder while it is turning and goes quiet at the ends,
///     ending with a "clunk" -> you can time your run across its view
///   * rapid beeping that rises in pitch while it is locking onto you
///   * if it finishes locking on: siren + every guard is sent to your position
/// </summary>
public class SecurityCamera : MonoBehaviour
{
    [Header("Sweep")]
    public Transform head;              // the rotating part (child object)
    public float sweepAngle = 50f;      // degrees either side of the starting direction
    public float sweepSpeed = 0.6f;     // higher = faster sweep
    public float tilt = 20f;            // look down a bit
    public float phaseOffset = 0f;      // give each camera a different value so they aren't in sync

    [Header("Vision")]
    public float viewRange = 14f;
    public float viewHalfAngle = 22f;
    public LayerMask obstacleMask;
    public float detectTime = 1.5f;     // seconds in view before alarm
    public float alarmCooldown = 8f;

    [Header("Audio (all 3D)")]
    public AudioSource humSource;       // looping hum
    public AudioSource servoSource;     // looping whirr
    public AudioSource oneShotSource;   // clunk
    public AudioSource lockOnSource;    // looping beep, volume 0 until it sees you
    public AudioClip clunkClip;

    PlayerController player;
    float detection;
    float nextAlarmTime;
    int lastSign;

    void Start()
    {
        player = FindFirstObjectByType<PlayerController>();

        AudioUtil.Make3D(humSource, 2f, 20f);
        AudioUtil.Make3D(servoSource, 2f, 20f);
        AudioUtil.Make3D(oneShotSource, 2f, 25f);
        AudioUtil.Make3D(lockOnSource, 2f, 30f, 0.8f);

        foreach (var s in new[] { humSource, servoSource, lockOnSource })
        {
            if (s == null) continue;
            s.loop = true;
            s.Play();
        }
        if (lockOnSource) lockOnSource.volume = 0f;

        lastSign = Mathf.Cos(phaseOffset) >= 0f ? 1 : -1;
    }

    void Update()
    {
        if (head == null || player == null) return;
        if (GameManager.Instance != null && GameManager.Instance.GameOver) return;

        // ---- sweep
        float phase = Time.time * sweepSpeed + phaseOffset;
        float yaw = Mathf.Sin(phase) * sweepAngle;
        head.localRotation = Quaternion.Euler(tilt, yaw, 0f);

        // ---- servo sound follows angular velocity (cos of phase)
        float vel = Mathf.Cos(phase);
        if (servoSource)
        {
            servoSource.volume = Mathf.Abs(vel);
            servoSource.pitch = 0.8f + Mathf.Abs(vel) * 0.4f;
        }
        int sign = vel >= 0f ? 1 : -1;
        if (sign != lastSign)
        {
            lastSign = sign;
            if (oneShotSource && clunkClip) oneShotSource.PlayOneShot(clunkClip);
        }

        // ---- detection
        bool sees = CanSeePlayer();
        detection += (sees ? 1f / detectTime : -0.5f / detectTime) * Time.deltaTime;
        detection = Mathf.Clamp01(detection);

        if (lockOnSource)
        {
            lockOnSource.volume = detection > 0.02f ? 1f : 0f;
            lockOnSource.pitch = Mathf.Lerp(1f, 2.5f, detection);
        }

        if (detection >= 1f && Time.time >= nextAlarmTime)
        {
            nextAlarmTime = Time.time + alarmCooldown;
            detection = 0f;
            GameManager.Instance.RaiseAlarm(player.transform.position);
        }
    }

    bool CanSeePlayer()
    {
        if (player.IsHidden) return false;

        Vector3 origin = head.position;
        Vector3 target = player.transform.position;
        Vector3 to = target - origin;

        if (to.magnitude > viewRange) return false;
        if (Vector3.Angle(head.forward, to) > viewHalfAngle) return false;
        if (Physics.Linecast(origin, target, obstacleMask)) return false;
        return true;
    }

    void OnDrawGizmosSelected()
    {
        if (head == null) return;
        Gizmos.color = Color.red;
        Vector3 o = head.position;
        Gizmos.DrawRay(o, Quaternion.AngleAxis(-viewHalfAngle, head.up) * head.forward * viewRange);
        Gizmos.DrawRay(o, Quaternion.AngleAxis( viewHalfAngle, head.up) * head.forward * viewRange);
    }
}
