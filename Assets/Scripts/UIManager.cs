using System;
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
}
