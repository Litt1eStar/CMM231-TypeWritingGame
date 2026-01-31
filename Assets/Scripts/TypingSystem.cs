using System;
using UnityEngine;

public class TypingSystem : MonoBehaviour 
{
    public static event Action<string, int> OnWordUpdate;
    public static event Action OnWordCompleted;
    public static event Action OnFirstCharMiss;
    public static event Action OnMidCharMiss;

    private string currentWord;
    private int currentIndex;
    private string currentWordProgression;

    private Monster CurrentMonster => TargetSystem.CurrentTarget;
    private Monster lastTarget;

    [SerializeField] private TypingBullet bulletPrefab;
    [SerializeField] private Transform firePoint;

    private void Start() {
        currentWord = "hello";
        currentWordProgression = "";
        currentIndex = 0;   
        Debug.Log(currentWord);
        UpdateWordFromTarget();
    }

    private void Update()
    {
        if (CurrentMonster != lastTarget)
        {
            OnTargetChanged();
            lastTarget = CurrentMonster;
        }

    }
    private void OnEnable() {
        KeyboardInputManager.OnCharInput += HandleChar;
    }   

    private void OnDisable() {
        KeyboardInputManager.OnCharInput -= HandleChar;
    }

    private void OnTargetChanged()
    {
        if (CurrentMonster == null)
        {
            currentWord = "";
            ResetWord();
            return;
        }

        currentWord = CurrentMonster.GetCurrentWord();
        ResetWord();
        OnWordUpdate?.Invoke(currentWord, currentIndex);
    }

    private void HandleChar(char input)
    {
        if (PlayerMovement.IsMoving) return;
        if (CurrentMonster == null) return;
        if (currentIndex >= currentWord.Length) return;

        if (input == currentWord[currentIndex])
        {
            HandleTypeCorrect(input);
        }
        else
        {
            HandleTypeIncorrect();
        }
    }

    private void HandleTypeCorrect(char c)
    {

        currentIndex++;
        currentWordProgression += c;

        SpawnTypingBullet(c);
        AudioManager.Instance?.PlayCharHit(UnityEngine.Random.Range(0.95f, 1.05f));


        OnWordUpdate?.Invoke(currentWord, currentIndex);

        if (currentIndex == currentWord.Length)
        {
            OnWordCompleted?.Invoke();
            CurrentMonster.CompleteWord();
            UpdateWordFromTarget();
            AudioManager.Instance?.PlayWordComplete();
        }

    }

    private void SpawnTypingBullet(char c)
    {
        if (TargetSystem.CurrentTarget == null)
            return;

        TypingBullet bullet = Instantiate(
            bulletPrefab,
            firePoint.position,
            Quaternion.identity
        );

        // Color logic (future crit-ready)
        Color bulletColor = Color.cyan;

        bullet.Init(
            c,
            TargetSystem.CurrentTarget.transform,
            bulletColor
        );
    }


    public void UpdateWordFromTarget()
    {
        if (CurrentMonster == null) return;

        string newWord = CurrentMonster.GetCurrentWord();

        if (string.IsNullOrEmpty(newWord)) return;

        if (currentWord == newWord) return; // prevent reset spam

        currentWord = newWord;
        ResetWord();
        OnWordUpdate?.Invoke(currentWord, currentIndex);

    }



    private void HandleTypeIncorrect()
    {
        if (currentIndex == 0)
        {
            OnFirstCharMiss?.Invoke();
        }
        else
        {
            OnMidCharMiss?.Invoke();
        }

        ResetWord();
        OnWordUpdate?.Invoke(currentWord, currentIndex);
        AudioManager.Instance?.PlayError();

    }

    private void ResetWord()
    {
        currentIndex = 0;
        currentWordProgression = "";
    }
}