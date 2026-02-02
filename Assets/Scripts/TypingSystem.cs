using System;
using System.Collections;
using UnityEngine;

public class TypingSystem : MonoBehaviour 
{
    public static TypingSystem Instance;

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


    private bool isQTEActive;
    private Coroutine qteRoutine;
    private Action qteSuccessCallback;
    private Action qteFailCallback;

    public bool IsQTEActive => isQTEActive;


    private void Awake()
    {
        Instance = this;
    }
    private void Start() {
        currentWord = "hello";
        currentWordProgression = "";
        currentIndex = 0;   
        Debug.Log(currentWord);
        UpdateWordFromTarget();
    }

    private void Update()
    {
        if (isQTEActive) return;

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
            HandleWordComplete();
        }

    }

    private void HandleWordComplete()
    {
        OnWordCompleted?.Invoke();

        if (isQTEActive)
        {
            qteSuccessCallback?.Invoke();
            QTEUI.Instance?.EndQTE();
            EndQTE();
            return;
        }

        CurrentMonster?.CompleteWord();
        UpdateWordFromTarget();
        AudioManager.Instance?.PlayWordComplete();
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
        Transform target =
            isQTEActive ? firePoint : TargetSystem.CurrentTarget.transform;

        bullet.Init(c,target,bulletColor);
    }


    public void UpdateWordFromTarget()
    {
        if (isQTEActive) return;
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

    public void StartQTE(
        string word,
        float timeLimit,
        Action onSuccess,
        Action onFail
    )
    {
        if (qteRoutine != null)
            StopCoroutine(qteRoutine);

        isQTEActive = true;

        TimeManager.Instance?.EnterQTE();

        qteSuccessCallback = onSuccess;
        qteFailCallback = onFail;

        currentWord = word;
        ResetWord();
        OnWordUpdate?.Invoke(currentWord, currentIndex);

        QTEUI.Instance.StartQTE(word, timeLimit);
        MusicManager.Instance?.EnterQTE();

        qteRoutine = StartCoroutine(QTERoutine(timeLimit));
    }
    private IEnumerator QTERoutine(float timeLimit)
    {
        float timer = timeLimit;

        while (timer > 0)
        {
            timer -= Time.deltaTime;
            yield return null;
        }

        qteFailCallback?.Invoke();

        QTEUI.Instance.EndQTE();
        EndQTE();
    }

    public void EndQTE()
    {
        isQTEActive = false;

        TimeManager.Instance?.ExitQTE();
        MusicManager.Instance?.ExitQTE();

        qteSuccessCallback = null;
        qteFailCallback = null;

        UpdateWordFromTarget();
    }
}