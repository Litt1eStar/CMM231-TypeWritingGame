using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossMonster : Monster
{
    [Header("Boss Stats")]
    [SerializeField] private int maxHP = 50;
    [SerializeField] private int damagePerWord = 10;

    [Header("Special Attack")]
    [SerializeField] private float specialCooldown = 8f;
    [SerializeField] private float qteTimeLimit = 10f;

    public PlayerStats playerStat;
    private int currentHP;
    private bool isUsingSpecial;

    private Queue<string> qteWords = new Queue<string>();

    protected override void Awake()
    {
        base.Awake();
        currentHP = maxHP;
    }

    protected override void Start()
    {
        base.Start();
        BossUI.Instance.Show(currentHP, maxHP);
        playerStat = PlayerStats.Instance;
        StartCoroutine(SpecialAttackLoop());
    }

    // ===============================
    // DAMAGE SYSTEM
    // ===============================
    public override void OnWordCompleted()
    {
        TakeDamage(damagePerWord);
    }

    private void TakeDamage(int damage)
    {
        currentHP -= damage;
        UpdateBossHPUI();

        if (currentHP <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        BossUI.Instance.Hide();
        StopAllCoroutines();
        WaveManager.Instance?.OnBossDefeated();
        SceneLoader.Instance?.LoadScene("WinningScene");
        Destroy(gameObject);
        // Trigger win / next wave
    }

    // ===============================
    // SPECIAL ATTACK (QTE)
    // ===============================
    private IEnumerator SpecialAttackLoop()
    {
        while (true)
        {
            yield return new WaitForSeconds(specialCooldown);
            TriggerSpecialAttack();
        }
    }

    private void TriggerSpecialAttack()
    {
        if (isUsingSpecial || qteWords.Count == 0)
            return;

        isUsingSpecial = true;

        string qteWord = qteWords.Dequeue();

        TypingSystem.Instance.StartQTE(
            qteWord,
            qteTimeLimit,
            OnQTESuccess,
            OnQTEFail
        );
    }

    private void OnQTESuccess()
    {
        TakeDamage(damagePerWord);
        isUsingSpecial = false;
    }

    private void OnQTEFail()
    {
        PlayerStats.Instance.TakeDamage(10);
        Debug.LogWarning("QTE Fail");
        isUsingSpecial = false;
    }

    // ===============================
    // UI
    // ===============================
    private void UpdateBossHPUI()
    {
        BossUI.Instance.UpdateHP(currentHP, maxHP);
    }

    public void SetQTEWords(List<string> words)
    {
        qteWords.Clear();

        foreach (var w in words)
            qteWords.Enqueue(w);
    }

}
