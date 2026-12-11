using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Plays spoken voice lines one after another (never overlapping).
/// Anything that wants to "speak" calls Narrator.Say(clip).
/// Pass interrupt:true for urgent lines (room changes, game over).
/// </summary>
[RequireComponent(typeof(AudioSource))]
public class Narrator : MonoBehaviour
{
    static Narrator instance;
    AudioSource src;
    readonly Queue<AudioClip> queue = new Queue<AudioClip>();

    void Awake()
    {
        instance = this;
        src = GetComponent<AudioSource>();
        src.spatialBlend = 0f;      // 2D: voice always comes from "inside the head"
        src.playOnAwake = false;
    }

    public static void Say(AudioClip clip, bool interrupt = false)
    {
        if (clip == null || instance == null) return;
        if (interrupt)
        {
            instance.queue.Clear();
            instance.src.Stop();
        }
        instance.queue.Enqueue(clip);
    }

    void Update()
    {
        if (!src.isPlaying && queue.Count > 0)
        {
            src.clip = queue.Dequeue();
            src.Play();
        }
    }
}
