using UnityEngine;

public class MonsterSpawner : MonoBehaviour
{
    [Header("Monster Prefabs")]
    [SerializeField] private GameObject easyMonsterPrefab;
    [SerializeField] private GameObject mediumMonsterPrefab;
    [SerializeField] private GameObject hardMonsterPrefab;

    [Header("Spawn Settings")]
    [SerializeField] private float spawnInterval = 2f;
    [SerializeField] private Transform[] spawnPoints;

    [Header("Word Database")]
    [SerializeField] private WordDatabase wordDatabase;

    private int currentWave;
    private bool spawning;

    public void SetWave(int wave)
    {
        currentWave = wave;
    }

    public void StartSpawning()
    {
        spawning = true;
        InvokeRepeating(nameof(SpawnMonster), 0f, spawnInterval);
    }

    public void StopSpawning()
    {
        spawning = false;
        CancelInvoke(nameof(SpawnMonster));
    }

    private void SpawnMonster()
    {
        MonsterDifficulty difficulty = GetDifficultyForWave();

        GameObject prefab = GetPrefab(difficulty);
        Transform spawnPoint = spawnPoints[Random.Range(0, spawnPoints.Length)];

        GameObject monsterGO = Instantiate(prefab, spawnPoint.position, Quaternion.identity);

        Monster monster = monsterGO.GetComponent<Monster>();

        int wordCount = GetWordCountByDifficulty(difficulty);
        monster.wordList = wordDatabase.GetRandomWords(difficulty, wordCount);
    }

    private GameObject GetPrefab(MonsterDifficulty difficulty)
    {
        return difficulty switch
        {
            MonsterDifficulty.Easy => easyMonsterPrefab,
            MonsterDifficulty.Medium => mediumMonsterPrefab,
            MonsterDifficulty.Hard => hardMonsterPrefab,
            _ => easyMonsterPrefab
        };
    }

    private int GetWordCountByDifficulty(MonsterDifficulty difficulty)
    {
        return difficulty switch
        {
            MonsterDifficulty.Easy => 1,
            MonsterDifficulty.Medium => 2,
            MonsterDifficulty.Hard => 3,
            _ => 1
        };
    }

    private MonsterDifficulty GetDifficultyForWave()
    {
        int roll = Random.Range(0, 100);

        switch (currentWave)
        {
            case 1:
                return MonsterDifficulty.Easy;

            case 2:
                return roll < 70 ? MonsterDifficulty.Easy : MonsterDifficulty.Medium;

            case 3:
                return roll < 50 ? MonsterDifficulty.Easy : MonsterDifficulty.Medium;

            case 4:
                return roll < 50 ? MonsterDifficulty.Medium : MonsterDifficulty.Hard;
        }

        return MonsterDifficulty.Easy;
    }

}
