using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public enum MonsterDifficulty
{
    Easy, //3-5 char
    Medium, //5-8 char
    Hard //8+ char
}

public enum MonsterType
{
    Normal,
    MiniBoss,
    Boss
}


public class Monster : MonoBehaviour
{
    public event Action OnWordListChanged;

    public List<string> wordList = new List<string>();
    public MonsterDifficulty difficulty;
    public MonsterType monsterType = MonsterType.Normal;

    private SpriteRenderer sr;
    private Color originalColor;

    [SerializeField] private MonsterWorldUI wordUI;

    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private float stopDistance = 1.5f;

    private Transform player;

    [SerializeField] private int contactDamage = 10;
    [SerializeField] private float damageCooldown = 1f;
    [SerializeField] private float separationRadius = 1.2f;
    [SerializeField] private float separationForce = 2f;

    [SerializeField] private GameObject selector;
    [SerializeField] private WordDatabase wordDatabase;
    [SerializeField] private int wordCount = 3;



    private float lastDamageTime;

    public void Init(MonsterDifficulty diff, int customWordCount)
    {
        difficulty = diff;
        wordCount = customWordCount;
        GenerateWords();
    }

    protected virtual void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        originalColor = sr.color;

        if (selector != null)
            selector.SetActive(false);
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

    private void OnTriggerStay2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        if (Time.time - lastDamageTime < damageCooldown) return;

        if (PlayerStats.Instance != null)
        {
            PlayerStats.Instance.TakeDamage(contactDamage);
            lastDamageTime = Time.time;
        }
    }


    protected virtual void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player")?.transform;

        if (wordUI != null)
        {
            wordUI.Init(this);
            OnWordListChanged += wordUI.UpdateUI;
        }
    }

    private void Update()
    {
        MoveTowardPlayer();
    }
    public void SetDifficulty(MonsterDifficulty diff)
    {
        difficulty = diff;
        GenerateWords();
    }

    private void GenerateWords()
    {
        if (wordDatabase == null) return;

        wordList = wordDatabase.GetRandomWords(difficulty, wordCount);
        OnWordListChanged?.Invoke();

    }


    private void MoveTowardPlayer()
    {
        if (player == null) return;

        Vector2 directionToPlayer = (player.position - transform.position).normalized;
        Vector2 separation = GetSeparationVector();

        Vector2 finalDirection = (directionToPlayer + separation).normalized;

        float distance = Vector2.Distance(transform.position, player.position);

        if (distance > stopDistance)
        {
            transform.position += (Vector3)(finalDirection * moveSpeed * Time.deltaTime);
        }
    }

    private Vector2 GetSeparationVector()
    {
        Collider2D[] nearby = Physics2D.OverlapCircleAll(transform.position, separationRadius);

        Vector2 separationMove = Vector2.zero;

        foreach (Collider2D col in nearby)
        {
            if (col.gameObject == gameObject) continue;
            if (!col.CompareTag("Monster")) continue;

            Vector2 diff = transform.position - col.transform.position;
            separationMove += diff.normalized / diff.magnitude;
        }

        return separationMove * separationForce;
    }

    public string GetCurrentWord()
    {
        if (wordList.Count == 0) return null;
        return wordList[0];
    }

    public void SetHighlight(bool state)
    {
        if (selector != null)
            selector.SetActive(state);
    }

    public void CompleteWord()
    {
        if (wordList.Count > 0)
            wordList.RemoveAt(0);

        OnWordCompleted();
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

    public virtual void OnWordCompleted()
    {
        StartCoroutine(HitFlash());
    }

    public string GetWordAtIndex(int index)
    {
        if (index < 0 || index >= wordList.Count)
            return null;

        return wordList[index];
    }

    private IEnumerator HitFlash()
    {
        sr.color = Color.white;
        yield return new WaitForSeconds(0.1f);
        sr.color = originalColor;
    }

}
