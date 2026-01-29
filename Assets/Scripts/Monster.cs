using System.Collections.Generic;
using UnityEngine;

public class Monster : MonoBehaviour
{
    public List<string> wordList = new List<string>();
    private SpriteRenderer sr;
    private Color originalColor;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        originalColor = sr.color;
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

        if (wordList.Count == 0)
        {
            Die();
        }
    }

    private void Die()
    {
        Debug.Log(name + " died!");

        FindObjectOfType<TargetSystem>()?.RemoveMonster(this);

        Destroy(gameObject);
    }

}
