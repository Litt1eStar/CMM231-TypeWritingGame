using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    [Header("Wave")]
    [SerializeField] private TMP_Text waveText;

    [Header("Timer")]
    [SerializeField] private TMP_Text timerText;

    [Header("Player HP")]
    [SerializeField] private Image hpFill;
    [SerializeField] private TMP_Text hpText;

    [Header("Player Hearts")]
    [SerializeField] private Transform heartContainer;
    [SerializeField] private GameObject heartPrefab;
    [SerializeField] private Sprite fullHeart;
    [SerializeField] private Sprite emptyHeart;
    [SerializeField] private int hpPerHeart = 10;

    private List<Image> hearts = new List<Image>();

    private void Awake()
    {
        Instance = this;
    }

    public void SetWave(int waveIndex)
    {
        waveText.text = $"Wave {waveIndex}";
    }

    public void UpdateTimer(float time)
    {
        time = Mathf.Max(time, 0f);

        int min = Mathf.FloorToInt(time / 60f);
        int sec = Mathf.FloorToInt(time % 60f);

        timerText.text = $"{min:00}:{sec:00}";

        if (time <= 10f)
            timerText.color = Color.red;
        else
            timerText.color = Color.white;
    }


    public void UpdateHP(int current, int max)
    {
        hpText.text = $"{current} / {max}";
    }

    public void HideTimer()
    {
        timerText.gameObject.SetActive(false);
    }

    public void ShowWinningPanel()
    {
        Debug.Log("Winning THE GAME");
    }

    public void InitHearts(int maxHP)
    {
        ClearHearts();

        int heartCount = Mathf.CeilToInt((float)maxHP / hpPerHeart);

        for (int i = 0; i < heartCount; i++)
        {
            GameObject heartGO = Instantiate(heartPrefab, heartContainer);
            Image img = heartGO.GetComponent<Image>();
            hearts.Add(img);
        }
    }

    public void UpdateHearts(int currentHP)
    {
        for (int i = 0; i < hearts.Count; i++)
        {
            int heartHP = currentHP - (i * hpPerHeart);

            if (heartHP > 0)
                hearts[i].sprite = fullHeart;
            else
                hearts[i].sprite = emptyHeart;
        }
    }

    private void ClearHearts()
    {
        foreach (Transform child in heartContainer)
            Destroy(child.gameObject);

        hearts.Clear();
    }


}
