using UnityEngine;

/// <summary>
/// Press N for an audio "compass": a ping plays FROM the direction of your current goal.
/// Turn until the ping is in front of you, then walk. (No noise is made, guards can't hear it.)
/// Goal order: door 1->2, the object, door 2->3, the exit.
/// </summary>
public class NavigationAssist : MonoBehaviour
{
    public Transform doorRoom1To2;
    public Transform itemLocation;
    public Transform doorRoom2To3;
    public Transform exitLocation;

    public AudioSource pingSource;    // a 3D source on its own empty object; we move it to the goal
    public AudioClip pingClip;
    public float cooldown = 1.5f;

    float nextPing;

    void Start() { AudioUtil.Make3D(pingSource, 3f, 80f); }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.N) && Time.time >= nextPing)
        {
            nextPing = Time.time + cooldown;
            Transform t = CurrentTarget();
            if (t == null || pingSource == null) return;
            pingSource.transform.position = t.position;
            pingSource.PlayOneShot(pingClip);
        }
    }

    Transform CurrentTarget()
    {
        var gm = GameManager.Instance;
        if (!gm.HasObject)
        {
            if (gm.CurrentRoom == 1) return doorRoom1To2;
            if (gm.CurrentRoom == 2) return itemLocation;
            return doorRoom2To3;
        }
        if (gm.CurrentRoom == 3) return exitLocation;
        if (gm.CurrentRoom == 2) return doorRoom2To3;
        return doorRoom1To2;
    }
}
