using System.Collections;
using UnityEngine;

public class MonsterSpawner : MonoBehaviour
{
    [SerializeField] private GameObject monsterPrefab;
    [SerializeField] private Transform[] spawnPoints;
    [SerializeField] private float spawnInterval = 3f;

    private int currentWave;
    private bool spawning = false;

    public void SetWave(int wave)
    {
        currentWave = wave;
    }

    public void StartSpawning()
    {
        spawning = true;
        StartCoroutine(SpawnLoop());
    }

    public void StopSpawning()
    {
        spawning = false;
        StopAllCoroutines();
    }

    private IEnumerator SpawnLoop()
    {
        while (spawning)
        {
            SpawnMonster();
            yield return new WaitForSeconds(spawnInterval);
        }
    }

    private void SpawnMonster()
    {
        Transform spawnPoint = spawnPoints[Random.Range(0, spawnPoints.Length)];

        GameObject obj = Instantiate(monsterPrefab, spawnPoint.position, Quaternion.identity);
        Monster monster = obj.GetComponent<Monster>();

        monster.SetDifficulty(GetDifficultyForWave());
    }

    private MonsterDifficulty GetDifficultyForWave()
    {
        float roll = Random.value;

        switch (currentWave)
        {
            case 1:
                return MonsterDifficulty.Easy;

            case 2:
                return roll < 0.7f ? MonsterDifficulty.Easy : MonsterDifficulty.Medium;

            case 3:
                return roll < 0.5f ? MonsterDifficulty.Easy : MonsterDifficulty.Medium;

            case 4:
                return roll < 0.5f ? MonsterDifficulty.Medium : MonsterDifficulty.Hard;

            default:
                return MonsterDifficulty.Easy;
        }
    }
}
