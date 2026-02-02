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
    private void OnEnable()
    {
        TypingSystem.OnWordUpdate += OnWordUpdate;
    }

    private void OnDisable()
    {
        TypingSystem.OnWordUpdate -= OnWordUpdate;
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

    private void OnWordUpdate(string word, int index)
    {
        if (monster == null) return;

        // 🔥 Hide monster UI during QTE
        if (TypingSystem.Instance.IsQTEActive)
        {
            word1Text.gameObject.SetActive(false);
            word2Text.gameObject.SetActive(false);
            return;
        }

        word1Text.gameObject.SetActive(true);
        word2Text.gameObject.SetActive(true);

        // Only update if this monster is the current target
        if (TargetSystem.CurrentTarget != monster)
            return;

        UpdateProgress(word, index);
    }

}
