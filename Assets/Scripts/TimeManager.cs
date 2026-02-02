using UnityEngine;

public class TimeManager : MonoBehaviour
{
    public static TimeManager Instance;

    [SerializeField] private float qteTimeScale = 0.3f;
    [SerializeField] private float restoreSpeed = 5f;

    private float targetTimeScale = 1f;

    private void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;
    }

    private void Update()
    {
        Time.timeScale = Mathf.Lerp(
            Time.timeScale,
            targetTimeScale,
            restoreSpeed * Time.unscaledDeltaTime
        );
    }

    public void EnterQTE()
    {
        targetTimeScale = qteTimeScale;
    }

    public void ExitQTE()
    {
        targetTimeScale = 1f;
    }
}
