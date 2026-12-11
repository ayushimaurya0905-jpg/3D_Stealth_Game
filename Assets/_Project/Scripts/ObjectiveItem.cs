using UnityEngine;

/// <summary>
/// The valuable object. It pulses a looping tone so you can walk toward it by ear.
/// Press E when you are next to it to pick it up.
/// </summary>
[RequireComponent(typeof(Collider))]
public class ObjectiveItem : MonoBehaviour
{
    [Header("Audio")]
    public AudioSource beaconSource;     // 3D looping pulse
    public AudioClip arriveChime;
    public AudioClip pickupClip;         // 2D sparkle
    public AudioClip pickupVoiceClip;    // voice: "Got it! Now get out through the far door."

    [Header("Things to switch on after pickup (e.g. exit beacon, extra guards)")]
    public GameObject[] enableOnPickup;

    bool playerNearby;

    void Reset() { GetComponent<Collider>().isTrigger = true; }

    void Start()
    {
        AudioUtil.Make3D(beaconSource, 1.5f, 35f);
        if (beaconSource)
        {
            beaconSource.loop = true;
            beaconSource.Play();
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        playerNearby = true;
        if (arriveChime) AudioSource.PlayClipAtPoint(arriveChime, transform.position);
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player")) playerNearby = false;
    }

    void Update()
    {
        if (!playerNearby || !Input.GetKeyDown(KeyCode.E)) return;

        GameManager.Instance.ObjectCollected();
        GameManager.Instance.PlaySfx(pickupClip);
        Narrator.Say(pickupVoiceClip, true);
        foreach (var go in enableOnPickup) if (go) go.SetActive(true);
        gameObject.SetActive(false);
    }
}
