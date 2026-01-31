using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Typing SFX")]
    public AudioClip charHit;
    public AudioClip wordComplete;
    public AudioClip error;

    [Range(0f, 1f)] public float volume = 0.7f;

    private AudioSource source;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        source = gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
    }

    public void PlayCharHit(float pitch = 1f)
    {
        source.pitch = pitch;
        source.PlayOneShot(charHit, volume);
    }

    public void PlayWordComplete()
    {
        source.pitch = 1f;
        source.PlayOneShot(wordComplete, volume);
    }

    public void PlayError()
    {
        source.pitch = 0.8f;
        source.PlayOneShot(error, volume);
    }
}
