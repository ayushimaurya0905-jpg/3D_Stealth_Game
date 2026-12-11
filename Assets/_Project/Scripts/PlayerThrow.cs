using UnityEngine;

/// <summary>Space or left-click throws a pebble/bottle forward. It makes noise where it lands.</summary>
public class PlayerThrow : MonoBehaviour
{
    public GameObject throwablePrefab;     // needs Rigidbody + Collider + ThrownObject script
    public Transform throwOrigin;          // the camera
    public int startingAmmo = 5;
    public float forwardSpeed = 9f;
    public float upwardSpeed = 4f;

    [Header("Audio (2D source)")]
    public AudioSource sfxSource;
    public AudioClip throwClip;
    public AudioClip emptyClip;            // "click" when out of items

    int ammo;
    PlayerController player;

    void Start()
    {
        ammo = startingAmmo;
        player = GetComponent<PlayerController>();
    }

    void Update()
    {
        if (!player.CanMove) return;
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0)) Throw();
    }

    void Throw()
    {
        if (ammo <= 0)
        {
            if (sfxSource && emptyClip) sfxSource.PlayOneShot(emptyClip);
            return;
        }
        ammo--;

        Vector3 flat = throwOrigin.forward;
        flat.y = 0f;
        flat.Normalize();

        GameObject go = Instantiate(throwablePrefab, throwOrigin.position + flat * 0.8f, Quaternion.identity);
        Rigidbody rb = go.GetComponent<Rigidbody>();
        rb.AddForce(flat * forwardSpeed + Vector3.up * upwardSpeed, ForceMode.VelocityChange);

        if (sfxSource && throwClip) sfxSource.PlayOneShot(throwClip);
    }
}
