using System;
using UnityEngine;

/// <summary>
/// Global "noise bus". Anything that makes a sound guards should be able to hear
/// (footsteps, a thrown bottle, an alarm) calls NoiseSystem.Emit(position, radius).
/// Guards subscribe to OnNoise and decide for themselves whether they heard it.
/// </summary>
public static class NoiseSystem
{
    public static event Action<Vector3, float> OnNoise;

    public static void Emit(Vector3 position, float radius)
    {
        OnNoise?.Invoke(position, radius);
    }
}
