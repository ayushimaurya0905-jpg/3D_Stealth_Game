using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

/// <summary>
/// Developer tool (not part of the game). Put it on an empty object called NoiseDebug.
/// While the game runs, open the SCENE view with Gizmos switched on:
///   * every noise is drawn as an orange ring whose size is the noise radius (fades over 1.5 s)
///   * every guard shows its current state above his head (green Patrol, yellow Investigate, red Chase)
/// This is how you SEE what the guards can hear, which is otherwise invisible.
/// </summary>
public class NoiseDebug : MonoBehaviour
{
    struct Ping { public Vector3 pos; public float radius; public float time; }

    public float showSeconds = 1.5f;
    public bool showGuardStates = true;

    readonly List<Ping> pings = new List<Ping>();

    void OnEnable()  { NoiseSystem.OnNoise += Record; }
    void OnDisable() { NoiseSystem.OnNoise -= Record; }

    void Record(Vector3 pos, float radius)
    {
        pings.Add(new Ping { pos = pos, radius = radius, time = Time.time });
    }

    void Update()
    {
        pings.RemoveAll(p => Time.time - p.time > showSeconds);
    }

    void OnDrawGizmos()
    {
        foreach (var p in pings)
        {
            float alpha = 1f - (Time.time - p.time) / showSeconds;
            Gizmos.color = new Color(1f, 0.6f, 0f, Mathf.Clamp01(alpha));
            Gizmos.DrawWireSphere(p.pos, p.radius);
        }

#if UNITY_EDITOR
        if (!showGuardStates) return;
        foreach (var g in GuardAI.All)
        {
            Color c = Color.green;
            if (g.CurrentState == GuardAI.State.Investigate) c = Color.yellow;
            if (g.CurrentState == GuardAI.State.Chase) c = Color.red;

            var style = new GUIStyle();
            style.normal.textColor = c;
            style.fontSize = 14;
            style.fontStyle = FontStyle.Bold;
            Handles.Label(g.transform.position + Vector3.up * 2.3f, g.CurrentState.ToString(), style);
        }
#endif
    }
}
