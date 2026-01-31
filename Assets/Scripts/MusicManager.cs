using UnityEngine;

public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance;

    [Header("Music")]
    [SerializeField] private AudioClip bgm;
    [Range(0f, 1f)]
    [SerializeField] private float volume = 0.4f;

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
        source.clip = bgm;
        source.loop = true;
        source.volume = volume;
        source.playOnAwake = false;
    }

    private void Start()
    {
        Play();
    }

    public void Play()
    {
        if (!source.isPlaying)
            source.Play();
    }

    public void Stop()
    {
        source.Stop();
    }

    public void SetVolume(float v)
    {
        source.volume = v;
    }

    public void ChangeMusic(AudioClip newClip)
    {
        source.Stop();
        source.clip = newClip;
        source.Play();
    }
}
