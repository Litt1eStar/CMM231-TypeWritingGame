using System.Collections;
using UnityEngine;

public class WaveManager : MonoBehaviour
{
    public static WaveManager Instance;

    [Header("Wave Settings")]
    public float waveDuration = 60f;
    public int maxWaves = 4;
    private int currentWave = 0;
    private float timer;
    private bool waveActive = false;

    [Header("Spawning")]
    [SerializeField] private MonsterSpawner spawner;

    [Header("UI")]
    [SerializeField] private GameObject nextWavePanel;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        StartNextWave();
    }

    private void Update()
    {
        if (!waveActive) return;

        timer -= Time.deltaTime;
        UIManager.Instance?.UpdateTimer(timer);

        if (timer <= 0f)
        {
            EndWave();
        }
    }


    private void StartNextWave()
    {
        currentWave++;

        if (currentWave > maxWaves)
        {
            Debug.Log("All waves completed!");
            return;
        }

        Debug.Log("Wave " + currentWave + " Started");

        timer = waveDuration;
        waveActive = true;

        UIManager.Instance?.SetWave(currentWave);
        UIManager.Instance?.UpdateTimer(timer);

        spawner.SetWave(currentWave);
        spawner.StartSpawning();
    }


    private void EndWave()
    {
        waveActive = false;
        spawner.StopSpawning();
        ClearAllMonsters();

        Debug.Log("Wave " + currentWave + " Completed");

        if (currentWave < maxWaves)
            nextWavePanel.SetActive(true);
    }


    public void OnPlayerReady()
    {
        nextWavePanel.SetActive(false);
        StartNextWave();
    }

    private void ClearAllMonsters()
    {
        Monster[] remainingMonsters = FindObjectsOfType<Monster>();

        foreach (Monster m in remainingMonsters)
        {
            Destroy(m.gameObject);
        }

        TargetSystem.CurrentTarget = null;
    }

}
