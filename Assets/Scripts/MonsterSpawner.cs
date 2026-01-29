using UnityEngine;

public class MonsterSpawner : MonoBehaviour
{
    [SerializeField] private GameObject monsterPrefab;
    [SerializeField] private float spawnInterval = 3f;
    [SerializeField] private int maxMonsters = 5;
    [SerializeField] private float spawnRadius = 5f;

    private float timer;

    private void Update()
    {
        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            TrySpawn();
            timer = 0f;
        }
    }

    private void TrySpawn()
    {
        Monster[] monsters = FindObjectsOfType<Monster>();

        if (monsters.Length >= maxMonsters)
            return;

        Vector3 spawnPos = GetRandomSpawnPosition();
        Instantiate(monsterPrefab, spawnPos, Quaternion.identity);
    }

    private Vector3 GetRandomSpawnPosition()
    {
        Vector2 randomCircle = Random.insideUnitCircle * spawnRadius;
        return transform.position + new Vector3(randomCircle.x, randomCircle.y, 0);
    }
}
