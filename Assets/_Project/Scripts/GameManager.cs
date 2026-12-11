using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Keeps track of the overall game state: which room, do we have the object, win/lose.</summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public bool HasObject { get; private set; }
    public int CurrentRoom { get; private set; } = 1;
    public bool GameOver { get; private set; }

    [Header("Audio (assign a 2D AudioSource)")]
    public AudioSource sfxSource;
    public AudioClip introClip;          // voice: "Room one. Find the door to the vault..."
    public AudioClip alarmClip;          // siren
    public AudioClip caughtClip;         // sting
    public AudioClip caughtVoiceClip;    // voice: "You were caught. Press R to try again."
    public AudioClip winClip;            // jingle
    public AudioClip winVoiceClip;       // voice: "You escaped! Press R to play again."

    PlayerController player;

    void Awake() { Instance = this; }

    void Start()
    {
        player = FindFirstObjectByType<PlayerController>();
        Narrator.Say(introClip);
    }

    void Update()
    {
        if (GameOver && Input.GetKeyDown(KeyCode.R))
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void PlaySfx(AudioClip clip)
    {
        if (clip != null && sfxSource != null) sfxSource.PlayOneShot(clip);
    }

    public void SetRoom(int room) { CurrentRoom = room; }
    public void ObjectCollected() { HasObject = true; }

    /// <summary>Called by cameras. Plays a siren and makes a huge noise so every guard heads to 'where'.</summary>
    public void RaiseAlarm(Vector3 where)
    {
        if (GameOver) return;
        PlaySfx(alarmClip);
        NoiseSystem.Emit(where, 60f);
    }

    public void PlayerCaught()
    {
        if (GameOver) return;
        GameOver = true;
        if (player) player.CanMove = false;
        PlaySfx(caughtClip);
        Narrator.Say(caughtVoiceClip, true);
    }

    public void PlayerEscaped()
    {
        if (GameOver) return;
        GameOver = true;
        if (player) player.CanMove = false;
        PlaySfx(winClip);
        Narrator.Say(winVoiceClip, true);
    }
}
