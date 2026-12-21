using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// Put this on the guard's MODEL (the child with the Animator).
/// It copies the NavMeshAgent's real speed into the Animator parameter "Speed",
/// so a blend tree (Idle 0 / Walk ~1.8 / Run ~4.5) plays the right animation
/// for patrol, investigate and chase automatically.
/// </summary>
public class GuardAnimator : MonoBehaviour
{
    public NavMeshAgent agent;
    public Animator animator;
    public float damping = 0.15f;     // smooths the blend between idle/walk/run

    static readonly int SpeedHash = Animator.StringToHash("Speed");

    // Reset runs when you first add the component, so these fill themselves in.
    void Reset()
    {
        agent = GetComponentInParent<NavMeshAgent>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        if (agent == null || animator == null) return;
        animator.SetFloat(SpeedHash, agent.velocity.magnitude, damping, Time.deltaTime);
    }
}