using UnityEngine;

public class BossUI : MonoBehaviour
{
    public static BossUI Instance;

    [SerializeField] private UnityEngine.UI.Slider hpSlider;

    private void Awake()
    {
        Instance = this;
    }

    public void UpdateHP(int current, int max)
    {
        hpSlider.value = (float)current / max;
    }
}
