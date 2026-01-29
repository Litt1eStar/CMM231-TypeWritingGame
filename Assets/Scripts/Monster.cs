using System;
using System.Collections.Generic;
using UnityEngine;

public class Monster : MonoBehaviour
{
    public event Action OnWordListChanged;

    public List<string> wordList = new List<string>();

    private SpriteRenderer sr;
    private Color originalColor;

    [SerializeField] private MonsterWorldUI wordUI;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        originalColor = sr.color;
    }

    private void OnEnable()
    {
        FindObjectOfType<TargetSystem>()?.RegisterMonster(this);
        TypingSystem.OnWordUpdate += HandleWordProgress;
    }

    private void OnDisable()
    {
        TypingSystem.OnWordUpdate -= HandleWordProgress;
    }

    private void Start()
    {
        if (wordUI != null)
        {
            wordUI.Init(this);
            OnWordListChanged += wordUI.UpdateUI;
        }
    }

    public string GetCurrentWord()
    {
        if (wordList.Count == 0) return null;
        return wordList[0];
    }

    public void SetHighlight(bool state)
    {
        sr.color = state ? Color.red : originalColor;
    }

    public void CompleteWord()
    {
        if (wordList.Count > 0)
            wordList.RemoveAt(0);

        OnWordListChanged?.Invoke();

        if (wordList.Count == 0)
            Die();
    }

    private void HandleWordProgress(string word, int index)
    {
        if (TargetSystem.CurrentTarget != this) return;
        wordUI.UpdateProgress(word, index);
    }

    private void Die()
    {
        Debug.Log(name + " died!");

        FindObjectOfType<TargetSystem>()?.UnregisterMonster(this);
        Destroy(gameObject);
    }

    public string GetWordAtIndex(int index)
    {
        if (index < 0 || index >= wordList.Count)
            return null;

        return wordList[index];
    }
}
