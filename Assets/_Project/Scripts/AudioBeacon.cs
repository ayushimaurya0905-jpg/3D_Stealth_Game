using UnityEngine;

/// <summary>
/// A looping 3D sound that marks a place (a doorway, the exit, an objective) so the player
/// can walk toward it by ear. Put it on an empty object. It adds its own AudioSource.
/// </summary>
[RequireComponent(typeof(AudioSource))]
public class AudioBeacon : MonoBehaviour
{
    public AudioClip clip;
    public float minDistance = 2f;     // full volume inside this many metres
    public float maxDistance = 25f;    // silent beyond this many metres
    [Range(0f, 1f)] public float volume = 0.6f;
    public bool playOnStart = true;

    AudioSource src;

    void Awake()
    {
        src = GetComponent<AudioSource>();
        src.clip = clip;
        src.loop = true;
        src.volume = volume;
        src.playOnAwake = false;
        AudioUtil.Make3D(src, minDistance, maxDistance);
    }

    void Start()
    {
        if (playOnStart && clip != null) src.Play();
    }

    public void StartBeacon() { if (!src.isPlaying) src.Play(); }
    public void StopBeacon()  { src.Stop(); }
}
