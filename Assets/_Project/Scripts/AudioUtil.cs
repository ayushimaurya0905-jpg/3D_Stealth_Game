using UnityEngine;

/// <summary>Small helper so every 3D sound in the game is configured the same way.</summary>
public static class AudioUtil
{
    // Linear rolloff = volume falls steadily to silence at maxDistance.
    // That gives players a clean, predictable "how far away is it?" cue.
    public static void Make3D(AudioSource s, float minDistance = 1f, float maxDistance = 25f, float blend = 1f)
    {
        if (s == null) return;
        s.spatialBlend = blend;
        s.rolloffMode = AudioRolloffMode.Linear;
        s.minDistance = minDistance;
        s.maxDistance = maxDistance;
        s.dopplerLevel = 0f;
        s.spread = 0f;

        // Uses the project's spatializer plugin (Steam Audio, set up in Week 3) for head-related
        // filtering: front/back and height cues. If no spatializer plugin is selected this does nothing.
        s.spatialize = true;
    }
}
