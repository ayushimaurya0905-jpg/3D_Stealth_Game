using UnityEngine;

/// <summary>
/// A locker/crate/curtain the player can hide in.
///   * soft looping hum so you can FIND it by ear
///   * a chime the moment you reach it
///   * press F to hide / un-hide. While hidden, guards can't see you and the world sounds muffled.
///   * can't hide while a guard is chasing you
/// Setup: a Collider (Is Trigger) slightly bigger than the locker, plus two child
/// empties: HidePoint (inside) and ExitPoint (in front).
/// </summary>
[RequireComponent(typeof(Collider))]
public class HidingSpot : MonoBehaviour
{
    public Transform hidePoint;
    public Transform exitPoint;

    [Header("Audio (3D)")]
    public AudioSource beaconSource;   // quiet looping hum
    public AudioSource sfxSource;
    public AudioClip arriveChime;
    public AudioClip enterClip;
    public AudioClip exitClip;
    public AudioClip blockedClip;      // "bonk" - can't hide now
    public AudioClip promptVoiceClip;  // voice: "Hiding spot. Press F to hide."

    static bool promptSpoken;

    PlayerController player;
    bool playerNearby;
    bool occupied;

    void Reset() { GetComponent<Collider>().isTrigger = true; }

    void Start()
    {
        player = FindFirstObjectByType<PlayerController>();
        AudioUtil.Make3D(beaconSource, 1f, 8f);
        AudioUtil.Make3D(sfxSource, 1f, 15f);
        if (beaconSource)
        {
            beaconSource.loop = true;
            beaconSource.Play();
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player") || occupied) return;
        playerNearby = true;
        if (sfxSource && arriveChime) sfxSource.PlayOneShot(arriveChime);
        if (!promptSpoken)
        {
            promptSpoken = true;                 // only explain the first time
            Narrator.Say(promptVoiceClip);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player")) playerNearby = false;
    }

    void Update()
    {
        if (!playerNearby && !occupied) return;
        if (!Input.GetKeyDown(KeyCode.F)) return;

        if (occupied) Unhide();
        else TryHide();
    }

    void TryHide()
    {
        if (GuardAI.AnyGuardChasing)
        {
            if (sfxSource && blockedClip) sfxSource.PlayOneShot(blockedClip);
            return;
        }
        occupied = true;
        player.Teleport(hidePoint.position, hidePoint.rotation);
        player.SetHidden(true);
        if (sfxSource && enterClip) sfxSource.PlayOneShot(enterClip);
    }

    void Unhide()
    {
        occupied = false;
        player.Teleport(exitPoint.position, exitPoint.rotation);
        player.SetHidden(false);
        if (sfxSource && exitClip) sfxSource.PlayOneShot(exitClip);
    }
}
