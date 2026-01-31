using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "WordDatabase", menuName = "TypingGame/Word Database")]
public class WordDatabase : ScriptableObject
{
    public List<string> easyWords;
    public List<string> mediumWords;
    public List<string> hardWords;

    public List<string> GetRandomWords(MonsterDifficulty difficulty, int count)
    {
        List<string> pool = new List<string>(GetPool(difficulty));

        if (pool == null || pool.Count == 0)
            return new List<string>();

        Shuffle(pool);

        if (count > pool.Count)
            count = pool.Count;

        return pool.GetRange(0, count);
    }

    private void Shuffle(List<string> list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            int rand = Random.Range(i, list.Count);
            (list[i], list[rand]) = (list[rand], list[i]);
        }
    }

    private List<string> GetPool(MonsterDifficulty difficulty)
    {
        switch (difficulty)
        {
            case MonsterDifficulty.Easy:
                return easyWords;
            case MonsterDifficulty.Medium:
                return mediumWords;
            case MonsterDifficulty.Hard:
                return hardWords;
        }
        return null;
    }
}
