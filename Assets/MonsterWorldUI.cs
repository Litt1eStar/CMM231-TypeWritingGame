using TMPro;
using UnityEngine;

public class MonsterWorldUI : MonoBehaviour
{
    public TextMeshProUGUI word1Text;
    public TextMeshProUGUI word2Text;

    private Monster monster;
    public void Init(Monster m)
    {
        monster = m;
        UpdateUI();
    }
    public void UpdateUI()
    {
        if (monster == null) return;

        word1Text.text = monster.GetWordAtIndex(0) ?? "";
        word2Text.text = monster.GetWordAtIndex(1) ?? "";

        word1Text.fontSize = 5;
        word2Text.fontSize = 3;
    }
    public void UpdateProgress(string word, int index)
    {
        if (string.IsNullOrEmpty(word)) return;

        string typed = word.Substring(0, index);
        string remaining = word.Substring(index);

        word1Text.text = $"<color=green>{typed}</color>{remaining}";
    }


}
