using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class QTEUI : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private GameObject panel;
    [SerializeField] private TextMeshProUGUI wordText;
    [SerializeField] private Slider timerSlider;

    private float timeLimit;
    private float timer;
    private bool isActive;

    public static QTEUI Instance;
    private void OnEnable()
    {
        TypingSystem.OnWordUpdate += UpdateWord;
    }

    private void OnDisable()
    {
        TypingSystem.OnWordUpdate -= UpdateWord;
    }

    private void Awake()
    {
        Instance = this;
        panel.SetActive(false);
    }

    private void Update()
    {
        if (!isActive) return;

        timer -= Time.unscaledDeltaTime;
        timerSlider.value = timer / timeLimit;

        if (timer <= 0f)
        {
            TypingSystem.Instance?.EndQTE();
            EndQTE();
        }
    }

    public void StartQTE(string word, float duration)
    {
        timeLimit = duration;
        timer = duration;
        isActive = true;

        timerSlider.value = 1f;
        panel.SetActive(true);

        UpdateWord(word, 0);
    }

    private void UpdateWord(string word, int currentIndex)
    {
        if (!isActive) return;
        if (string.IsNullOrEmpty(word)) return;

        string result = "";

        for (int i = 0; i < word.Length; i++)
        {
            if (i < currentIndex)
            {
                result += $"<color=#4CAF50>{word[i]}</color>"; // typed
            }
            else
            {
                result += $"<color=#9E9E9E>{word[i]}</color>"; // remaining
            }
        }

        wordText.text = result;
    }


    public void EndQTE()
    {
        if (!isActive) return;

        isActive = false;
        panel.SetActive(false);        
    }
}
