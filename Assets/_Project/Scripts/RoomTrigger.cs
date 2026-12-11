using UnityEngine;

/// <summary>
/// Put one big trigger box inside each room. When the player walks in, the game
/// remembers which room we're in and a voice announces it (vital for blind players).
/// Keep the trigger boxes from overlapping, and keep them off the doorways.
/// </summary>
[RequireComponent(typeof(Collider))]
public class RoomTrigger : MonoBehaviour
{
    public int roomNumber = 1;
    public AudioClip announcement;   // voice: "Room two. You hear cameras humming overhead."

    void Reset() { GetComponent<Collider>().isTrigger = true; }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        if (GameManager.Instance.CurrentRoom == roomNumber) return;
        GameManager.Instance.SetRoom(roomNumber);
        Narrator.Say(announcement, true);
    }
}
