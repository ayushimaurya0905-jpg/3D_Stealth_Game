using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// Guard brain: Patrol -> (hears/sees something) -> Investigate -> (sees player) -> Chase.
/// The player can't see, so every state is announced with sound:
///   * boot footsteps (faster + closer = more danger)
///   * a rising "suspicion" tone as the guard starts noticing you
///   * voice barks ("Huh?", "Hey!", "Must've been nothing")
/// </summary>
[RequireComponent(typeof(NavMeshAgent))]
public class GuardAI : MonoBehaviour
{
    public enum State { Patrol, Investigate, Chase }

    public static readonly List<GuardAI> All = new List<GuardAI>();
    public static bool AnyGuardChasing
    {
        get { foreach (var g in All) if (g.state == State.Chase) return true; return false; }
    }

    [Header("Patrol")]
    public Transform[] waypoints;
    public float patrolSpeed = 1.8f;
    public float investigateSpeed = 2.6f;
    public float chaseSpeed = 4.5f;
    public float waitAtWaypoint = 2.5f;

    [Header("Sight")]
    public float sightRange = 10f;
    public float sightHalfAngle = 60f;
    public Vector3 eyeOffset = new Vector3(0f, 0.6f, 0f);   // assumes capsule pivot is its centre
    public LayerMask obstacleMask;                           // walls & big props (NOT the floor)
    public float awarenessGainPerSecond = 0.7f;
    public float awarenessLossPerSecond = 0.35f;

    [Header("Hearing")]
    [Range(0f, 1f)] public float wallMuffle = 0.4f;          // noise radius is multiplied by this if a wall is in the way

    [Header("Catching")]
    public float catchDistance = 1.4f;
    public float loseSightAfter = 5f;
    public float investigateLookTime = 3.5f;

    [Header("Audio")]
    public AudioSource footstepSource;    // 3D
    public AudioSource suspicionSource;   // 3D-ish looping tone; volume/pitch driven by awareness
    public AudioSource voiceSource;       // 3D
    public AudioClip[] footstepClips;
    public AudioClip curiousClip;         // "Huh? What was that?"
    public AudioClip spottedClip;         // "Hey! Stop!"
    public AudioClip lostPlayerClip;      // "Must've been nothing..."
    public float strideLength = 1.2f;

    public State CurrentState { get { return state; } }

    NavMeshAgent agent;
    PlayerController player;
    State state = State.Patrol;

    int wpIndex;
    bool waiting;
    float waitTimer;

    Vector3 investigatePoint;
    Vector3 lastKnownPos;
    float lastSeenTime = -99f;
    bool arrived;
    float investigateTimer;

    float awareness;      // 0..1
    float stepAccum;
    float repathTimer;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        AudioUtil.Make3D(footstepSource, 2f, 30f);
        AudioUtil.Make3D(voiceSource, 2f, 30f);
        AudioUtil.Make3D(suspicionSource, 2f, 30f, 0.7f);
    }

    void OnEnable()
    {
        All.Add(this);
        NoiseSystem.OnNoise += HearNoise;
    }

    void OnDisable()
    {
        All.Remove(this);
        NoiseSystem.OnNoise -= HearNoise;
    }

    void Start()
    {
        player = FindFirstObjectByType<PlayerController>();
        if (suspicionSource != null)
        {
            suspicionSource.loop = true;
            suspicionSource.volume = 0f;
            suspicionSource.Play();
        }
        EnterState(State.Patrol);
    }

    void Update()
    {
        if (player == null) return;

        if (GameManager.Instance != null && GameManager.Instance.GameOver)
        {
            agent.isStopped = true;
            if (suspicionSource) suspicionSource.volume = 0f;
            return;
        }

        UpdateAwareness();

        switch (state)
        {
            case State.Patrol:      DoPatrol();      break;
            case State.Investigate: DoInvestigate(); break;
            case State.Chase:       DoChase();       break;
        }

        UpdateFootsteps();
        UpdateSuspicionAudio();
    }

    // ---------------------------------------------------------------- senses

    bool CanSeePlayer()
    {
        if (player.IsHidden) return false;

        Vector3 eye = transform.position + eyeOffset;
        Vector3 target = player.transform.position;
        Vector3 to = target - eye;

        // crouching makes you harder to spot
        float range = sightRange * (player.CurrentStance == PlayerController.Stance.Crouch ? 0.6f : 1f);

        if (to.magnitude > range) return false;
        if (Vector3.Angle(transform.forward, to) > sightHalfAngle) return false;
        if (Physics.Linecast(eye, target, obstacleMask)) return false;
        return true;
    }

    void UpdateAwareness()
    {
        if (CanSeePlayer())
        {
            float dist = Vector3.Distance(transform.position, player.transform.position);
            float closeness = 1f - Mathf.Clamp01(dist / sightRange);
            awareness += awarenessGainPerSecond * Mathf.Lerp(0.6f, 2.5f, closeness) * Time.deltaTime;
            lastKnownPos = player.transform.position;
            lastSeenTime = Time.time;

            if (state == State.Chase)
            {
                awareness = 1f;
            }
            else if (awareness >= 1f)
            {
                awareness = 1f;
                EnterState(State.Chase);
            }
            else if (state == State.Patrol && awareness > 0.3f)
            {
                investigatePoint = lastKnownPos;
                PlayVoice(curiousClip);
                EnterState(State.Investigate);
            }
        }
        else
        {
            awareness = Mathf.Max(0f, awareness - awarenessLossPerSecond * Time.deltaTime);
        }
    }

    void HearNoise(Vector3 pos, float radius)
    {
        if (state == State.Chase || player == null) return;

        // very simple "sound propagation": walls between us and the noise muffle it
        if (Physics.Linecast(transform.position + eyeOffset, pos, obstacleMask))
            radius *= wallMuffle;

        if (Vector3.Distance(transform.position, pos) > radius) return;

        if (state == State.Patrol) PlayVoice(curiousClip);
        investigatePoint = pos;
        EnterState(State.Investigate);
    }

    // ---------------------------------------------------------------- states

    void EnterState(State next)
    {
        state = next;
        switch (next)
        {
            case State.Patrol:
                agent.isStopped = false;
                agent.speed = patrolSpeed;
                waiting = false;
                if (waypoints != null && waypoints.Length > 0) GoTo(waypoints[wpIndex].position);
                break;

            case State.Investigate:
                agent.isStopped = false;
                agent.speed = investigateSpeed;
                arrived = false;
                GoTo(investigatePoint);
                break;

            case State.Chase:
                agent.isStopped = false;
                agent.speed = chaseSpeed;
                repathTimer = 0f;
                PlayVoice(spottedClip);
                break;
        }
    }

    void DoPatrol()
    {
        if (waypoints == null || waypoints.Length == 0) return;

        if (waiting)
        {
            waitTimer -= Time.deltaTime;
            if (waitTimer <= 0f)
            {
                waiting = false;
                wpIndex = (wpIndex + 1) % waypoints.Length;
                GoTo(waypoints[wpIndex].position);
            }
            return;
        }

        if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance + 0.15f)
        {
            waiting = true;
            waitTimer = waitAtWaypoint;
        }
    }

    void DoInvestigate()
    {
        // if we can still see the player, keep following where they are
        if (Time.time - lastSeenTime < 0.25f) GoTo(lastKnownPos);

        if (!arrived)
        {
            if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance + 0.3f)
            {
                arrived = true;
                investigateTimer = investigateLookTime;
            }
            return;
        }

        // look left and right for a few seconds
        transform.Rotate(0f, Mathf.Sin(investigateTimer * 2f) * 70f * Time.deltaTime, 0f);
        investigateTimer -= Time.deltaTime;

        if (investigateTimer <= 0f)
        {
            awareness = 0f;
            PlayVoice(lostPlayerClip);
            EnterState(State.Patrol);
        }
    }

    void DoChase()
    {
        repathTimer -= Time.deltaTime;
        if (repathTimer <= 0f)
        {
            repathTimer = 0.2f;
            GoTo(lastKnownPos);
        }

        // measure the FLAT distance: the guard's pivot is at his feet, the player's is at the capsule centre
        Vector3 flat = player.transform.position - transform.position;
        flat.y = 0f;
        float dist = flat.magnitude;
        if (dist <= catchDistance && !player.IsHidden)
        {
            GameManager.Instance.PlayerCaught();
            return;
        }

        if (Time.time - lastSeenTime > loseSightAfter)
        {
            awareness = 0.4f;
            investigatePoint = lastKnownPos;
            PlayVoice(lostPlayerClip);
            EnterState(State.Investigate);
        }
    }

    // ---------------------------------------------------------------- helpers

    void GoTo(Vector3 point)
    {
        NavMeshHit hit;
        if (NavMesh.SamplePosition(point, out hit, 3f, NavMesh.AllAreas))
            agent.SetDestination(hit.position);
    }

    void PlayVoice(AudioClip clip)
    {
        if (clip != null && voiceSource != null) voiceSource.PlayOneShot(clip);
    }

    void UpdateFootsteps()
    {
        if (footstepSource == null || footstepClips.Length == 0) return;
        float speed = agent.velocity.magnitude;
        if (speed < 0.1f) return;

        stepAccum += speed * Time.deltaTime;
        if (stepAccum >= strideLength)
        {
            stepAccum = 0f;
            footstepSource.pitch = Random.Range(0.9f, 1.1f);
            footstepSource.PlayOneShot(footstepClips[Random.Range(0, footstepClips.Length)]);
        }
    }

    void UpdateSuspicionAudio()
    {
        if (suspicionSource == null) return;
        float targetVol = awareness > 0.05f ? Mathf.Lerp(0.25f, 1f, awareness) : 0f;
        suspicionSource.volume = Mathf.MoveTowards(suspicionSource.volume, targetVol, 3f * Time.deltaTime);
        suspicionSource.pitch = Mathf.Lerp(0.8f, 2.2f, awareness);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Vector3 o = transform.position + eyeOffset;
        Gizmos.DrawRay(o, Quaternion.Euler(0, -sightHalfAngle, 0) * transform.forward * sightRange);
        Gizmos.DrawRay(o, Quaternion.Euler(0,  sightHalfAngle, 0) * transform.forward * sightRange);
    }
}
