using UnityEngine;

/// <summary>
/// A trigger box that speaks one hint the first time the player walks into it.
/// Used for short tutorial lines ("Press N to hear your goal."). Keep hints rare and short.
/// </summary>
[RequireComponent(typeof(Collider))]
public class HintTrigger : MonoBehaviour
{
    public AudioClip clip;
    public bool onlyOnce = true;

    bool done;

    void Reset() { GetComponent<Collider>().isTrigger = true; }

    void OnTriggerEnter(Collider other)
    {
        if (done || !other.CompareTag("Player")) return;
        Narrator.Say(clip);
        if (onlyOnce) done = true;
    }
}
