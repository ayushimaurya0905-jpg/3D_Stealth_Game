using UnityEngine;

/// <summary>Trigger at the end of room 3. Wins the game if you carry the object.</summary>
[RequireComponent(typeof(Collider))]
public class ExitZone : MonoBehaviour
{
    public AudioSource beaconSource;      // 3D looping tone so you can find the exit
    public AudioClip needObjectVoiceClip; // voice: "You can't leave without the object."

    void Reset() { GetComponent<Collider>().isTrigger = true; }

    void Start()
    {
        AudioUtil.Make3D(beaconSource, 2f, 40f);
        if (beaconSource)
        {
            beaconSource.loop = true;
            beaconSource.Play();
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        if (GameManager.Instance.HasObject) GameManager.Instance.PlayerEscaped();
        else Narrator.Say(needObjectVoiceClip, true);
    }
}
