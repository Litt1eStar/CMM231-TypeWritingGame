using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MonsterSpawner : MonoBehaviour
{
    [Header("Monster Prefabs")]
    [SerializeField] private GameObject easyMonsterPrefab;
    [SerializeField] private GameObject mediumMonsterPrefab;
    [SerializeField] private GameObject hardMonsterPrefab;
    [SerializeField] private GameObject miniBossPrefab;
    [SerializeField] private GameObject bossPrefab;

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
        StopAllCoroutines();
        CancelInvoke();

        switch (currentWave)
        {
            case 1:
            case 2:
                SpawnBoss();
                //InvokeRepeating(nameof(SpawnNormalMonster), 0f, spawnInterval);
                break;

            case 3:
                SpawnWave3();
                break;

            case 4:
                SpawnBoss();
                break;
        }
    }

    public void StopSpawning()
    {
        spawning = false;
        StopAllCoroutines();
        CancelInvoke();
    }
    private void SpawnNormalMonster()
    {
        MonsterDifficulty difficulty = GetDifficultyForWave();

        GameObject prefab = GetPrefab(difficulty);
        Transform spawnPoint = GetRandomSpawnPoint();

        GameObject monsterGO = Instantiate(prefab, spawnPoint.position, Quaternion.identity);
        Monster monster = monsterGO.GetComponent<Monster>();

        monster.SetDifficulty(difficulty);
    }

    private void SpawnWave3()
    {
        StartCoroutine(SpawnWave3Routine());
    }
    private IEnumerator SpawnWave3Routine()
    {
        SpawnMiniBoss();

        yield return new WaitForSeconds(3f);

        for (int i = 0; i < 3; i++)
        {
            SpawnHardMonster();
            yield return new WaitForSeconds(5f);
        }
    }


    private void SpawnMiniBoss()
    {
        Transform spawnPoint = GetRandomSpawnPoint();
        GameObject monsterGO = Instantiate(miniBossPrefab, spawnPoint.position, Quaternion.identity);

        Monster monster = monsterGO.GetComponent<Monster>();
        monster.monsterType = MonsterType.MiniBoss;
        monster.Init(MonsterDifficulty.Hard, 7);
    }

    private void SpawnHardMonster()
    {
        Transform spawnPoint = GetRandomSpawnPoint();
        GameObject monsterGO = Instantiate(hardMonsterPrefab, spawnPoint.position, Quaternion.identity);

        Monster monster = monsterGO.GetComponent<Monster>();
        monster.SetDifficulty(MonsterDifficulty.Hard);
    }
    private void SpawnBoss()
    {
        Transform spawnPoint = GetRandomSpawnPoint();
        GameObject bossGO = Instantiate(bossPrefab, spawnPoint.position, Quaternion.identity);

        BossMonster boss = bossGO.GetComponent<BossMonster>();

        boss.monsterType = MonsterType.Boss;
        boss.Init(MonsterDifficulty.Hard, 15);

        List<string> qteWords = wordDatabase.GetRandomWords(MonsterDifficulty.Hard, 5);
        boss.SetQTEWords(qteWords);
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
        }

        return MonsterDifficulty.Easy;
    }

    private Transform GetRandomSpawnPoint()
    {
        return spawnPoints[Random.Range(0, spawnPoints.Length)];
    }

}
