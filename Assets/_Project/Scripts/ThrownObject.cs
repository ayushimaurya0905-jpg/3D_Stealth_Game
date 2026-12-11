using UnityEngine;

/// <summary>On the throwable prefab. Each hard impact plays a 3D sound and tells guards where it was.</summary>
[RequireComponent(typeof(Rigidbody))]
public class ThrownObject : MonoBehaviour
{
    public AudioClip[] impactClips;
    public float maxNoiseRadius = 16f;
    public int maxNoisyBounces = 3;
    public float lifetime = 8f;

    int bounces;

    void Start() { Destroy(gameObject, lifetime); }

    void OnCollisionEnter(Collision collision)
    {
        if (bounces >= maxNoisyBounces) return;
        float impact = collision.relativeVelocity.magnitude;
        if (impact < 1.5f) return;

        bounces++;
        float loudness = Mathf.Clamp01(impact / 8f);   // harder hit = louder

        if (impactClips.Length > 0)
            AudioSource.PlayClipAtPoint(impactClips[Random.Range(0, impactClips.Length)], transform.position, loudness);

        NoiseSystem.Emit(transform.position, maxNoiseRadius * loudness);
    }
}
