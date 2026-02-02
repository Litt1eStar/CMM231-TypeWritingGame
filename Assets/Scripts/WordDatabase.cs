using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "WordDatabase", menuName = "TypingGame/Word Database")]
public class WordDatabase : ScriptableObject
{
    [Header("Word Files")]
    [SerializeField] private TextAsset easyFile;
    [SerializeField] private TextAsset mediumFile;
    [SerializeField] private TextAsset hardFile;

    [Header("Runtime Lists")]
    public List<string> easyWords = new();
    public List<string> mediumWords = new();
    public List<string> hardWords = new();

    private void OnEnable()
    {
        LoadAllWords();
    }

    public void LoadAllWords()
    {
        easyWords = LoadFromFile(easyFile);
        mediumWords = LoadFromFile(mediumFile);
        hardWords = LoadFromFile(hardFile);
    }

    private List<string> LoadFromFile(TextAsset file)
    {
        List<string> words = new();

        if (file == null) return words;

        string[] lines = file.text.Split('\n');

        foreach (string line in lines)
        {
            string word = line.Trim().ToLower();
            if (!string.IsNullOrEmpty(word))
                words.Add(word);
        }

        return words;
    }

    public List<string> GetRandomWords(MonsterDifficulty difficulty, int count)
    {
        List<string> pool = new(GetPool(difficulty));

        if (pool.Count == 0)
            return new List<string>();

        Shuffle(pool);

        return pool.GetRange(0, Mathf.Min(count, pool.Count));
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
        return difficulty switch
        {
            MonsterDifficulty.Easy => easyWords,
            MonsterDifficulty.Medium => mediumWords,
            MonsterDifficulty.Hard => hardWords,
            _ => new List<string>()
        };
    }
}
