using System.Collections;
using UnityEngine;

public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance;

    [Header("Music")]
    [SerializeField] private AudioClip bgm;
    public AudioClip bossBGM;
    [Range(0f, 1f)]
    [SerializeField] private float volume = 0.4f;

    [Header("QTE Effects")]
    [SerializeField] private float qtePitch = 0.7f;
    [SerializeField] private float transitionSpeed = 2f;
    [SerializeField] private AudioLowPassFilter lowPass;
    [SerializeField] private float qteCutoff = 800f;
    [SerializeField] private float normalCutoff = 22000f;


    private AudioSource source;
    private Coroutine pitchRoutine;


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
        lowPass = gameObject.AddComponent<AudioLowPassFilter>();

        lowPass.cutoffFrequency = normalCutoff;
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

    public void EnterQTE()
    {
        StartPitchTransition(qtePitch);
    }

    public void ExitQTE()
    {
        StartPitchTransition(1f);
    }

    private void StartPitchTransition(float targetPitch)
    {
        if (pitchRoutine != null)
            StopCoroutine(pitchRoutine);

        pitchRoutine = StartCoroutine(PitchRoutine(targetPitch));
    }

    private IEnumerator PitchRoutine(float targetPitch)
    {
        float targetCutoff = targetPitch < 1f ? qteCutoff : normalCutoff;

        while (
            !Mathf.Approximately(source.pitch, targetPitch) ||
            !Mathf.Approximately(lowPass.cutoffFrequency, targetCutoff)
        )
        {
            source.pitch = Mathf.MoveTowards(
                source.pitch,
                targetPitch,
                Time.deltaTime * transitionSpeed
            );

            lowPass.cutoffFrequency = Mathf.MoveTowards(
                lowPass.cutoffFrequency,
                targetCutoff,
                Time.deltaTime * transitionSpeed * 5000f
            );

            yield return null;
        }
    }


}
